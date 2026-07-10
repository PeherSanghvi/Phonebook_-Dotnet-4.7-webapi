(ns phonebook.middleware
  "Ring middleware stack:
     - Request/response logging
     - Global exception handler  (outermost on response path)
     - CORS                      (mirrors .NET CorsHandler exactly)
     - JWT authentication guard  (applied per-route on protected routes)"
  (:require [phonebook.auth.jwt    :as jwt]
            [phonebook.config      :as cfg]
            [phonebook.models      :as models]
            [phonebook.json        :as json]
            [clojure.string        :as str]
            [clojure.tools.logging :as log]))

;; ── JSON response helper ──────────────────────────────────────────────────────

(defn- json-response
  [status body]
  {:status  status
   :headers {"Content-Type" "application/json; charset=utf-8"}
   :body    (json/encode body)})

;; ── CORS ──────────────────────────────────────────────────────────────────────

(defn- parse-allowed-origins []
  (-> (get (cfg/cors-config) :allowed-origins "http://localhost:5173")
      (str/split #",")
      (->> (mapv str/trim))))

(defn- origin-allowed? [origin allowed]
  (or (some #{"*"} allowed)
      (some #{origin} allowed)
      (nil? origin)
      (str/blank? origin)))

(defn- cors-headers [origin]
  {"Access-Control-Allow-Origin"      (if (str/blank? origin) "*" origin)
   "Access-Control-Allow-Credentials" "true"
   "Access-Control-Allow-Headers"     "Content-Type, Authorization, Accept"
   "Access-Control-Allow-Methods"     "GET, POST, PUT, DELETE, OPTIONS"})

(defn wrap-cors
  "Adds CORS headers to every response; handles OPTIONS pre-flight immediately."
  [handler]
  (fn [request]
    (let [origin  (get-in request [:headers "origin"])
          allowed (parse-allowed-origins)]
      (if-not (origin-allowed? origin allowed)
        (handler request)
        (if (= :options (:request-method request))
          {:status  200
           :headers (cors-headers origin)
           :body    ""}
          (let [response (handler request)]
            (update response :headers merge (cors-headers origin))))))))

;; ── JWT authentication ────────────────────────────────────────────────────────

(defn wrap-jwt-auth
  "Extracts and validates the Bearer token.
   On success, assocs :identity (username string) into the request and
   calls the next handler.
   On failure, returns 401 immediately — no further handlers are called."
  [handler]
  (fn [request]
    (let [token    (jwt/extract-bearer-token request)
          username (jwt/validate-token token)]
      (if username
        (handler (assoc request :identity username))
        (json-response 401 (models/error-response
                            "Authentication token is missing or malformed."))))))

;; ── Global exception handler ──────────────────────────────────────────────────

(defn wrap-exception
  "Catches exceptions thrown by any handler or middleware below it.
   ex-info with :status is treated as a known business error.
   :errors key produces a validation-error envelope.
   All other throwables become 500."
  [handler]
  (fn [request]
    (try
      (handler request)
      (catch clojure.lang.ExceptionInfo e
        (let [{:keys [status errors]} (ex-data e)
              message                 (ex-message e)
              http-status             (or status 500)]
          (if errors
            (json-response http-status (models/validation-error-response errors))
            (json-response http-status (models/error-response message)))))
      (catch Exception e
        (log/error e "Unhandled exception")
        (json-response 500 (models/error-response
                            "An unexpected error occurred. Please try again later."))))))

;; ── Request logging ───────────────────────────────────────────────────────────

(defn wrap-logging
  "Logs method, URI, status, and elapsed time for every request."
  [handler]
  (fn [request]
    (let [method (-> request :request-method name str/upper-case)
          uri    (:uri request)
          start  (System/currentTimeMillis)
          resp   (handler request)
          ms     (- (System/currentTimeMillis) start)]
      (log/info (format "%s %s -> %d (%dms)" method uri (:status resp) ms))
      resp)))

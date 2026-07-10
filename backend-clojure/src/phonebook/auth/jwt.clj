(ns phonebook.auth.jwt
  "JWT creation and validation using buddy-sign (HMAC-SHA256).

   Token claims mirror the .NET JwtHelper exactly:
     sub  = username
     jti  = random UUID
     iat  = Unix epoch seconds
     exp  = iat + expire-minutes * 60
     iss  = Jwt:Issuer   (\"PhonebookAPI\")
     aud  = Jwt:Audience (\"PhonebookClient\")"
  (:require [buddy.sign.jwt   :as jwt]
            [phonebook.config :as cfg]
            [clojure.string   :as str])
  (:import [java.util UUID]))

;; ── Key material ──────────────────────────────────────────────────────────────

(defn- secret-bytes
  "Returns the raw byte array of the configured secret key."
  []
  (.getBytes ^String (:secret-key (cfg/jwt-config)) "UTF-8"))

;; ── Token creation ────────────────────────────────────────────────────────────

(defn create-access-token
  "Signs and returns a JWT string for the given username."
  [username]
  (let [{:keys [issuer audience expire-mins]} (cfg/jwt-config)
        now-secs (quot (System/currentTimeMillis) 1000)
        claims   {:sub username
                  :jti (str (UUID/randomUUID))
                  :iat now-secs
                  :iss issuer
                  :aud audience
                  :exp (+ now-secs (* expire-mins 60))}]
    (jwt/sign claims (secret-bytes) {:alg :hs256})))

;; ── Token validation ──────────────────────────────────────────────────────────

(defn validate-token
  "Validates `token` and returns the `sub` claim (username) on success.
   Returns nil if the token is missing, malformed, expired, or has wrong iss/aud.

   buddy-sign validates :exp automatically on unsign.
   We verify :iss and :aud manually because buddy only checks them if you pass
   them in the options map — and even then, only in newer versions."
  [token]
  (when-not (str/blank? token)
    (try
      (let [{:keys [issuer audience]} (cfg/jwt-config)
            claims (jwt/unsign token (secret-bytes) {:alg :hs256})]
        (when (and (= (:iss claims) issuer)
                   (= (:aud claims) audience))
          (:sub claims)))
      (catch Exception _
        nil))))

;; ── Request helper ────────────────────────────────────────────────────────────

(defn extract-bearer-token
  "Extracts the raw token string from an 'Authorization: Bearer <token>' header.
   Returns nil when the header is absent or malformed."
  [request]
  (when-let [auth-header (get-in request [:headers "authorization"])]
    (when (str/starts-with? (str/lower-case auth-header) "bearer ")
      (str/trim (subs auth-header 7)))))

(ns phonebook.config
  "Loads configuration from resources/config.edn via Aero.
   All values from the file are strings (from env vars); this namespace
   provides typed accessors that coerce to the required types."
  (:require [aero.core    :as aero]
            [clojure.java.io :as io]))

(defonce ^:private raw-config
  (aero/read-config (io/resource "config.edn")))

(defn- parse-int [v] (Integer/parseInt (str v)))

;; ── Server ────────────────────────────────────────────────────────────────────

(defn server-config []
  (let [s (:server raw-config)]
    {:port (parse-int (:port s))
     :host (:host s)}))

;; ── Database ──────────────────────────────────────────────────────────────────

(defn db-config []
  (let [d (:database raw-config)]
    {:host            (:host d)
     :port            (parse-int (:port d))
     :name            (:name d)
     :user            (:user d)
     :password        (:password d)
     :pool-size       (parse-int (:pool-size d))
     :connection-timeout (parse-int (:conn-timeout-ms d))}))

;; ── JWT ───────────────────────────────────────────────────────────────────────

(defn jwt-config []
  (let [j (:jwt raw-config)]
    {:secret-key  (:secret-key j)
     :issuer      (:issuer j)
     :audience    (:audience j)
     :expire-mins (parse-int (:expire-mins j))}))

;; ── CORS ──────────────────────────────────────────────────────────────────────

(defn cors-config []
  (:cors raw-config))

;; ── App ───────────────────────────────────────────────────────────────────────

(defn app-config []
  (:app raw-config))

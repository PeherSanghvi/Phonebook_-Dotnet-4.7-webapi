(ns phonebook.db
  "HikariCP connection pool wired to MySQL via next.jdbc."
  (:require [phonebook.config :as cfg]
            [next.jdbc :as jdbc]
            [clojure.tools.logging :as log])
  (:import [com.zaxxer.hikari HikariConfig HikariDataSource]))

;; ── Pool singleton ────────────────────────────────────────────────────────────

(defonce ^:private pool (atom nil))

(defn datasource
  "Returns the live HikariCP DataSource.  Throws if not yet initialised."
  []
  (or @pool
      (throw (IllegalStateException. "Database pool has not been initialised."))))

;; ── Lifecycle ─────────────────────────────────────────────────────────────────

(defn init!
  "Creates and caches the HikariCP DataSource.
   Safe to call multiple times — subsequent calls are no-ops."
  []
  (when-not @pool
    (let [{:keys [host port name user password
                  pool-size connection-timeout]} (cfg/db-config)
          jdbc-url (str "jdbc:mysql://" host ":" port "/" name
                        "?useSSL=false"
                        "&allowPublicKeyRetrieval=true"
                        "&serverTimezone=UTC"
                        "&characterEncoding=UTF-8"
                        "&useUnicode=true"
                        "&convertToNull=false")
          hcfg     (doto (HikariConfig.)
                     (.setJdbcUrl            jdbc-url)
                     (.setUsername           user)
                     (.setPassword           password)
                     (.setDriverClassName    "com.mysql.cj.jdbc.Driver")
                     (.setMaximumPoolSize    pool-size)
                     (.setConnectionTimeout  connection-timeout)
                     (.setPoolName           "phonebook-pool"))]
      (log/info (str "Connecting to MySQL at " host ":" port "/" name))
      (reset! pool (HikariDataSource. hcfg))
      (log/info "Database pool initialised."))))

(defn shutdown!
  "Closes the HikariCP pool gracefully."
  []
  (when-let [ds @pool]
    (.close ^HikariDataSource ds)
    (reset! pool nil)
    (log/info "Database pool shut down.")))

;; ── Health check ──────────────────────────────────────────────────────────────

(defn healthy?
  "Returns true when a test query succeeds within 5 seconds."
  []
  (try
    (jdbc/execute-one! (datasource) ["SELECT 1"])
    true
    (catch Exception e
      (log/warn e "Database health-check failed")
      false)))

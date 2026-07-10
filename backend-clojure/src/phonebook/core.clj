(ns phonebook.core
  "Application entry point.
   Initialises the database pool, starts the Jetty server,
   and registers a JVM shutdown hook for graceful teardown."
  (:require [ring.adapter.jetty :as jetty]
            [phonebook.db       :as db]
            [phonebook.routes   :as routes]
            [phonebook.config   :as cfg]
            [clojure.tools.logging :as log])
  (:gen-class))

;; ── Server singleton ──────────────────────────────────────────────────────────

(defonce ^:private server (atom nil))

;; ── Lifecycle ─────────────────────────────────────────────────────────────────

(defn start!
  "Initialises the DB pool and starts the embedded Jetty server."
  []
  (let [{:keys [port host]} (cfg/server-config)]
    (db/init!)
    (log/info (str "Starting Phonebook API on " host ":" port))
    (let [s (jetty/run-jetty
             (routes/make-app)
             {:port  port
              :host  host
              :join? false})]
      (reset! server s)
      (log/info (str "Server listening on http://" host ":" port))
      s)))

(defn stop!
  "Stops the Jetty server and closes the DB pool."
  []
  (when-let [s @server]
    (.stop s)
    (reset! server nil)
    (log/info "Server stopped."))
  (db/shutdown!))

;; ── Shutdown hook ─────────────────────────────────────────────────────────────

(defn- register-shutdown-hook! []
  (.addShutdownHook
   (Runtime/getRuntime)
   (Thread. ^Runnable
            (fn []
              (log/info "Shutdown signal received — stopping gracefully...")
              (stop!))
            "phonebook-shutdown")))

;; ── Main ──────────────────────────────────────────────────────────────────────

(defn -main
  "Entry point invoked by `clj -M:run` or the uberjar."
  [& _args]
  (register-shutdown-hook!)
  (try
    (start!)
    ;; Block the main thread so the process stays alive
    (.join ^org.eclipse.jetty.server.Server @server)
    (catch Exception e
      (log/error e "Fatal error during startup")
      (System/exit 1))))

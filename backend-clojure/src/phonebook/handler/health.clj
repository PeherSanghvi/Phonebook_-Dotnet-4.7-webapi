(ns phonebook.handler.health
  "GET /api/health — liveness probe."
  (:require [phonebook.config :as cfg]
            [phonebook.json   :as json])
  (:import [java.time Instant]))

(defn health [_request]
  (let [{:keys [name version]} (cfg/app-config)]
    {:status  200
     :headers {"Content-Type" "application/json; charset=utf-8"}
     :body    (json/encode {:status    "healthy"
                            :app       name
                            :version   version
                            :timestamp (.toString (Instant/now))})}))

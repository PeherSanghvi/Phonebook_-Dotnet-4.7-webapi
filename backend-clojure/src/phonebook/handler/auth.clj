(ns phonebook.handler.auth
  "Ring handler functions for /api/auth/* routes."
  (:require [phonebook.service.auth :as svc]
            [phonebook.json         :as json]))

(defn- ok [body]
  {:status 200 :headers {"Content-Type" "application/json; charset=utf-8"} :body (json/encode body)})

(defn- created [body]
  {:status 201 :headers {"Content-Type" "application/json; charset=utf-8"} :body (json/encode body)})

;; ── POST /api/auth/register ───────────────────────────────────────────────────

(defn register
  "201 Created + TokenResponse on success."
  [request]
  (created (svc/register! (:body-params request))))

;; ── POST /api/auth/login ──────────────────────────────────────────────────────

(defn login
  "200 OK + TokenResponse on success."
  [request]
  (ok (svc/login! (:body-params request))))

;; ── GET /api/auth/me ──────────────────────────────────────────────────────────

(defn me
  "Returns the current user's UserDto.
   :identity is stamped by wrap-jwt-auth."
  [request]
  (ok (svc/get-me (:identity request))))

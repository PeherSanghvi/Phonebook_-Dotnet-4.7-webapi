(ns phonebook.routes
  "Reitit route table and Ring app assembly.

   Public routes  (no JWT guard):
     GET  /api/health
     POST /api/auth/register
     POST /api/auth/login

   JWT-protected routes (wrap-jwt-auth applied per-route):
     GET  /api/auth/me
     GET  /api/contacts
     GET  /api/contacts/suggestions
     GET  /api/contacts/:id
     POST /api/contacts
     PUT  /api/contacts/:id
     DELETE /api/contacts/:id

   Middleware stack (outermost = first on request, last on response):
     wrap-logging   — log every request + status + ms
     wrap-cors      — CORS headers + OPTIONS pre-flight
     wrap-exception — catch any Throwable → JSON error body
     wrap-format    — decode JSON request body → :body-params
     wrap-jwt-auth  — JWT guard (per-route)"
  (:require [reitit.ring         :as reitit]
            [muuntaja.core       :as m]
            [muuntaja.middleware :as muuntaja-mw]
            [phonebook.middleware       :as mw]
            [phonebook.handler.auth     :as auth-h]
            [phonebook.handler.contacts :as contacts-h]
            [phonebook.handler.health   :as health-h]))

;; ── Muuntaja instance ─────────────────────────────────────────────────────────

(def ^:private muuntaja-instance
  (m/create
   (-> m/default-options
       (assoc :formats {"application/json"
                        (get-in m/default-options [:formats "application/json"])}))))

;; ── Routes ────────────────────────────────────────────────────────────────────
;; Routes are FLAT — no nested groups under /contacts.
;; This avoids the Reitit conflict between the literal segment /suggestions
;; and the path-parameter segment /:id.
;; Reitit matches literal segments before wildcard segments at the same level,
;; so /contacts/suggestions will always be preferred over /contacts/:id when
;; the incoming path is /api/contacts/suggestions.

(def ^:private app-routes
  [["/api/health"
    {:get {:handler health-h/health}}]

   ["/api/auth/register"
    {:post {:handler auth-h/register}}]

   ["/api/auth/login"
    {:post {:handler auth-h/login}}]

   ["/api/auth/me"
    {:middleware [mw/wrap-jwt-auth]
     :get {:handler auth-h/me}}]

   ["/api/contacts"
    {:middleware [mw/wrap-jwt-auth]
     :get  {:handler contacts-h/get-all}
     :post {:handler contacts-h/create}}]

   ;; Literal segment — must be defined before /:id in the vector so Reitit
   ;; registers it first; Reitit also gives literal segments routing priority.
   ["/api/contacts/suggestions"
    {:middleware [mw/wrap-jwt-auth]
     :get {:handler contacts-h/get-suggestions}}]

   ["/api/contacts/:id"
    {:middleware [mw/wrap-jwt-auth]
     :get    {:handler contacts-h/get-by-id}
     :put    {:handler contacts-h/update-contact}
     :delete {:handler contacts-h/delete-contact}}]])

;; ── Fallback handlers ─────────────────────────────────────────────────────────

(defn- not-found-handler [_]
  {:status  404
   :headers {"Content-Type" "application/json; charset=utf-8"}
   :body    "{\"success\":false,\"message\":\"Route not found.\"}"})

(defn- method-not-allowed-handler [_]
  {:status  405
   :headers {"Content-Type" "application/json; charset=utf-8"}
   :body    "{\"success\":false,\"message\":\"Method not allowed.\"}"})

;; ── App factory ───────────────────────────────────────────────────────────────

(defn make-app
  "Builds and returns the complete Ring application."
  []
  (-> (reitit/ring-handler
       ;; :conflicts nil suppresses the compile-time ambiguity error between
       ;; the literal segment /suggestions and the wildcard segment /:id.
       ;; Reitit's trie router still resolves literal segments before wildcards
       ;; at runtime, so /api/contacts/suggestions is always matched correctly.
       (reitit/router app-routes {:conflicts nil})
       (reitit/create-default-handler
        {:not-found          not-found-handler
         :method-not-allowed method-not-allowed-handler}))
      ;; Decode JSON request bodies into :body-params
      (muuntaja-mw/wrap-format muuntaja-instance)
      ;; Catch all unhandled exceptions → structured JSON error
      mw/wrap-exception
      ;; CORS headers on every response; answer OPTIONS pre-flight
      mw/wrap-cors
      ;; Access log (outermost)
      mw/wrap-logging))

(ns phonebook.handler.contacts
  "Ring handler functions for /api/contacts/* routes."
  (:require [phonebook.service.contacts :as svc]
            [phonebook.models           :as models]
            [phonebook.json             :as json]
            [clojure.string             :as str]))

;; ── Response helpers ──────────────────────────────────────────────────────────

(defn- ok      [body] {:status 200 :headers {"Content-Type" "application/json; charset=utf-8"} :body (json/encode body)})
(defn- created [body] {:status 201 :headers {"Content-Type" "application/json; charset=utf-8"} :body (json/encode body)})

(defn- parse-int [s default]
  (if (str/blank? (str s))
    default
    (try (Integer/parseInt (str s)) (catch Exception _ default))))

;; ── GET /api/contacts?search=&letter=&page=1&per_page=10 ─────────────────────

(defn get-all [request]
  (let [qp       (:query-params request)
        search   (let [s (get qp "search")] (when-not (str/blank? s) s))
        letter   (let [l (get qp "letter")] (when-not (str/blank? l) l))
        page     (parse-int (get qp "page")     1)
        per-page (parse-int (get qp "per_page") 10)]
    (ok (svc/list-contacts {:search   search
                             :letter   letter
                             :page     page
                             :per-page per-page}))))

;; ── GET /api/contacts/suggestions?q= ─────────────────────────────────────────

(defn get-suggestions [request]
  (let [q (get-in request [:query-params "q"])]
    (ok (svc/get-suggestions q))))

;; ── GET /api/contacts/:id ─────────────────────────────────────────────────────

(defn get-by-id [request]
  (let [id (parse-int (get-in request [:path-params :id]) nil)]
    (when-not id
      (throw (ex-info "Invalid contact ID." {:status 400})))
    (let [contact (svc/get-contact id)]
      (ok {:success true
           :message "Contact retrieved successfully"
           :data    (models/row->contact-dto contact)}))))

;; ── POST /api/contacts ────────────────────────────────────────────────────────

(defn create [request]
  (created (svc/create-contact! (:body-params request))))

;; ── PUT /api/contacts/:id ─────────────────────────────────────────────────────

(defn update-contact [request]
  (let [id (parse-int (get-in request [:path-params :id]) nil)]
    (when-not id
      (throw (ex-info "Invalid contact ID." {:status 400})))
    (ok (svc/update-contact! id (:body-params request)))))

;; ── DELETE /api/contacts/:id ──────────────────────────────────────────────────

(defn delete-contact [request]
  (let [id (parse-int (get-in request [:path-params :id]) nil)]
    (when-not id
      (throw (ex-info "Invalid contact ID." {:status 400})))
    (ok (svc/delete-contact! id))))

(ns phonebook.service.contacts
  "Contacts business logic: CRUD, search, pagination, suggestions.
   Throws ex-info with :status and :message on expected errors."
  (:require [phonebook.repository.contacts :as repo]
            [phonebook.models              :as models]
            [phonebook.validation          :as v]
            [clojure.string                :as str]))

;; ── List / search ─────────────────────────────────────────────────────────────

(defn list-contacts
  "Returns a ContactListResponse map.
   Params: search, letter, page, per-page (all optional)."
  [{:keys [search letter page per-page]
    :or   {page 1 per-page 10}}]
  (let [page     (max 1 (or page 1))
        per-page (-> (or per-page 10) (max 1) (min 100))
        result   (repo/find-all {:search   search
                                 :letter   letter
                                 :page     page
                                 :per-page per-page})]
    (models/contact-list-response result)))

;; ── Get single ────────────────────────────────────────────────────────────────

(defn get-contact
  "Returns a ContactDto map or throws 404."
  [id]
  (let [contact (repo/find-by-id id)]
    (when-not contact
      (throw (ex-info (str "Contact with ID " id " not found.")
                      {:status 404})))
    contact))

;; ── Create ────────────────────────────────────────────────────────────────────

(defn create-contact!
  "Validates and creates a new contact.
   Returns ContactResponse on success.
   Throws 400 on validation failure, 409 on duplicate phone/email."
  [body]
  (when-let [errors (v/validate-contact-create body)]
    (throw (ex-info "Validation failed." {:status 400 :errors errors})))

  (let [{:keys [phone_number email]} body]
    (when (repo/phone-exists? (str/trim phone_number))
      (throw (ex-info (str "A contact with phone number '" phone_number "' already exists.")
                      {:status 409})))
    (when (and (not (str/blank? email))
               (repo/email-exists? (str/trim email)))
      (throw (ex-info (str "A contact with email '" email "' already exists.")
                      {:status 409}))))

  (let [contact (repo/create! body)]
    {:success true
     :message "Contact created successfully"
     :data    (models/row->contact-dto contact)}))

;; ── Update ────────────────────────────────────────────────────────────────────

(defn update-contact!
  "Validates and updates an existing contact.
   Returns ContactResponse on success.
   Throws 400 validation, 404 not-found, 409 duplicate phone/email."
  [id body]
  (when-let [errors (v/validate-contact-update body)]
    (throw (ex-info "Validation failed." {:status 400 :errors errors})))

  ;; Confirm the contact exists (throws 404 if not)
  (let [current (get-contact id)
        {:keys [phone_number email]} body]

    (when (and (some? phone_number)
               (not= (str/trim phone_number) (:phone_number current))
               (repo/phone-exists? (str/trim phone_number) id))
      (throw (ex-info (str "A contact with phone number '" phone_number "' already exists.")
                      {:status 409})))

    (when (and (some? email)
               (not (str/blank? email))
               (not= (str/lower-case (str/trim email))
                     (str/lower-case (or (:email current) "")))
               (repo/email-exists? (str/trim email) id))
      (throw (ex-info (str "A contact with email '" email "' already exists.")
                      {:status 409}))))

  (let [updated (repo/update! id body)]
    {:success true
     :message "Contact updated successfully"
     :data    (models/row->contact-dto updated)}))

;; ── Delete ────────────────────────────────────────────────────────────────────

(defn delete-contact!
  "Deletes a contact by id.
   Throws 404 when contact does not exist."
  [id]
  ;; Will throw 404 if not found
  (get-contact id)
  (repo/delete! id)
  {:success true
   :message "Contact deleted successfully"
   :data    nil})

;; ── Suggestions ───────────────────────────────────────────────────────────────

(defn get-suggestions
  "Returns ContactSuggestionsResponse for autocomplete."
  [q]
  (let [names (if (str/blank? q)
                []
                (repo/name-suggestions q :limit 10))]
    (models/suggestions-response (or names []))))

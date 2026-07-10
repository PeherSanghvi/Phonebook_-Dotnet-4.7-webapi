(ns phonebook.models
  "Pure data transformation between DB rows and API response shapes.

   DB rows arrive from next.jdbc as namespaced-keyword maps, e.g.:
     {:contacts/id 1 :contacts/name \"Alice\" ...}

   We unqualify and rename to the exact JSON key names the Vue frontend expects."
  (:import [java.time Instant]
           [java.time.format DateTimeFormatter]))

;; ── Timestamp helpers ─────────────────────────────────────────────────────────

(defn- instant->iso
  "Converts database timestamps into UTC ISO-8601 strings."
  [ts]
  (when ts
    (cond
      (instance? java.sql.Timestamp ts)
      (.format DateTimeFormatter/ISO_INSTANT
               (.toInstant ^java.sql.Timestamp ts))

      (instance? Instant ts)
      (.format DateTimeFormatter/ISO_INSTANT ts)

      :else
      (str ts))))

;; ── Contact ───────────────────────────────────────────────────────────────────

(defn row->contact-dto
  "Maps a contacts DB row to the ContactDto shape expected by Vue frontend.

   Output:
   {
    id,
    name,
    phone_number,
    email,
    address,
    created_at
   }"
  [row]
  (when row
    {:id           (or (:contacts/id row)
                       (:id row))

     :name         (or (:contacts/name row)
                       (:name row))

     :phone_number (or (:contacts/phone_number row)
                       (:phone_number row))

     :email        (or (:contacts/email row)
                       (:email row))

     :address      (or (:contacts/address row)
                       (:address row))

     :created_at   (instant->iso
                    (or (:contacts/created_at row)
                        (:created_at row)))}))


;; ── User ──────────────────────────────────────────────────────────────────────

(defn row->user-dto
  "Maps users DB row to frontend UserDto.
   Password is intentionally excluded.

   Output:
   {
    id,
    fullName,
    email,
    username,
    createdAt
   }"
  [row]
  (when row
    {:id        (or (:users/id row)
                    (:id row))

     :fullName  (or (:users/full_name row)
                    (:full_name row))

     :email     (or (:users/email row)
                    (:email row))

     :username  (or (:users/username row)
                    (:username row))

     :createdAt (instant->iso
                 (or (:users/created_at row)
                     (:created_at row)))}))


;; ── Response envelope constructors ───────────────────────────────────────────

(defn contact-response
  "Single contact response."
  ([msg dto]
   {:success true
    :message msg
    :data dto})

  ([msg dto _]
   {:success true
    :message msg
    :data dto}))


(defn contact-list-response
  "Paginated contact response."
  [{:keys [contacts total page per-page]}]

  (let [total-pages
        (if (pos? per-page)
          (int (Math/ceil
                (/ (double total)
                   per-page)))
          0)]

    {:success true

     :message
     "Contacts retrieved successfully"

     :data
     (mapv row->contact-dto contacts)

     :total total

     :page page

     :per_page per-page

     :total_pages total-pages}))


(defn suggestions-response
  "Google-style search autocomplete response."
  [names]

  {:success true
   :message "Suggestions retrieved successfully"
   :data names})


;; ── Authentication responses ──────────────────────────────────────────────────

(defn token-response
  "JWT login response."
  [access-token user-row]

  {:success true

   :accessToken access-token

   :tokenType "bearer"

   :user (row->user-dto user-row)})


;; ── Error responses ───────────────────────────────────────────────────────────

(defn error-response
  [message]

  {:success false
   :message message})


(defn validation-error-response
  [errors]

  {:success false

   :message "Validation failed."

   :errors errors})
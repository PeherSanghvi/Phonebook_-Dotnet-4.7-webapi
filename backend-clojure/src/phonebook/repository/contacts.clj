(ns phonebook.repository.contacts
  "Data-access layer for the `contacts` table.
   All queries use parameterised SQL (no string interpolation of user input)."
  (:require [phonebook.db :as db]
            [next.jdbc :as jdbc]
            [next.jdbc.result-set :as rs]
            [clojure.string :as str]))

;; ── Query options ─────────────────────────────────────────────────────────────

(def ^:private row-opts
  "Return rows as namespaced qualified-keyword maps."
  {:builder-fn rs/as-unqualified-lower-maps})

;; ── Read ──────────────────────────────────────────────────────────────────────

(defn find-by-id
  "Returns a single contacts row map or nil."
  [id]
  (jdbc/execute-one!
   (db/datasource)
   ["SELECT id, name, phone_number, email, address, created_at
       FROM contacts
      WHERE id = ?"
    id]
   row-opts))

(defn find-all
  "Returns {:contacts [...] :total N} respecting search, letter, pagination."
  [{:keys [search letter page per-page]
    :or   {page 1 per-page 10}}]
  (let [page     (max 1 page)
        per-page (max 1 (min 100 per-page))
        offset   (* (dec page) per-page)

        ;; Build WHERE clauses dynamically — never interpolate user strings
        conditions  (cond-> []
                      (not (str/blank? search))
                      (conj "(LOWER(name) LIKE ? OR LOWER(phone_number) LIKE ?)")
                      (and (not (str/blank? letter))
                           (= 1 (count letter)))
                      (conj "LOWER(name) LIKE ?"))

        where-sql   (if (seq conditions)
                      (str "WHERE " (str/join " AND " conditions))
                      "")

        ;; Params for the WHERE placeholders
        search-pct  (when (not (str/blank? search))
                      (str "%" (str/lower-case search) "%"))
        letter-pct  (when (and (not (str/blank? letter))
                               (= 1 (count letter)))
                      (str (str/lower-case letter) "%"))

        params      (cond-> []
                      search-pct (conj search-pct search-pct)
                      letter-pct (conj letter-pct))

        count-sql   (str "SELECT COUNT(*) AS cnt FROM contacts " where-sql)
        data-sql    (str "SELECT id, name, phone_number, email, address, created_at
                          FROM contacts "
                         where-sql
                         " ORDER BY created_at DESC
                          LIMIT ? OFFSET ?")

        ds          (db/datasource)
        total-row   (jdbc/execute-one! ds (into [count-sql] params) row-opts)
        total       (or (:cnt total-row) 0)
        contacts    (jdbc/execute!    ds (into [data-sql] (conj params per-page offset)) row-opts)]

    {:contacts contacts
     :total    total
     :page     page
     :per-page per-page}))

;; ── Existence checks ──────────────────────────────────────────────────────────

(defn phone-exists?
  "True if phone_number is already used by a different contact."
  ([phone]          (phone-exists? phone nil))
  ([phone exclude-id]
   (let [row (if exclude-id
               (jdbc/execute-one!
                (db/datasource)
                ["SELECT COUNT(*) AS cnt FROM contacts
                   WHERE phone_number = ? AND id <> ?" phone exclude-id]
                row-opts)
               (jdbc/execute-one!
                (db/datasource)
                ["SELECT COUNT(*) AS cnt FROM contacts
                   WHERE phone_number = ?" phone]
                row-opts))]
     (pos? (or (:cnt row) 0)))))

(defn email-exists?
  "True if a non-blank email is already used by a different contact."
  ([email]           (email-exists? email nil))
  ([email exclude-id]
   (when-not (str/blank? email)
     (let [row (if exclude-id
                 (jdbc/execute-one!
                  (db/datasource)
                  ["SELECT COUNT(*) AS cnt FROM contacts
                     WHERE email = ? AND id <> ?" email exclude-id]
                  row-opts)
                 (jdbc/execute-one!
                  (db/datasource)
                  ["SELECT COUNT(*) AS cnt FROM contacts
                     WHERE email = ?" email]
                  row-opts))]
       (pos? (or (:cnt row) 0))))))

;; ── Write ─────────────────────────────────────────────────────────────────────

(defn create!
  "Inserts a new contact. Returns the inserted row (fetched by generated key)."
  [{:keys [name phone_number email address]}]
  (let [ds    (db/datasource)
        now   (java.sql.Timestamp. (System/currentTimeMillis))
        email (when-not (str/blank? email) (str/lower-case (str/trim email)))
        result (jdbc/execute-one!
                ds
                ["INSERT INTO contacts (name, phone_number, email, address, created_at)
                  VALUES (?, ?, ?, ?, ?)"
                 (str/trim name)
                 (str/trim phone_number)
                 email
                 address
                 now]
                {:return-keys true})]
    ;; Fetch back the full row using the generated id
    (find-by-id (or (:GENERATED_KEY result)
                    (:generated_key result)
                    (:id result)))))

(defn update!
  "Updates an existing contact's fields (only non-nil values are changed).
   Returns the updated row."
  [id {:keys [name phone_number email address]}]
  (let [ds     (db/datasource)
        ;; Fetch current values so we can merge
        current (find-by-id id)
        new-name  (if (some? name)
                    (str/trim name)
                    (:name current))
        new-phone (if (some? phone_number)
                    (str/trim phone_number)
                    (:phone_number current))
        new-email (if (some? email)
                    (if (str/blank? email)
                      nil
                      (str/lower-case (str/trim email)))
                    (:email current))
        new-addr  (if (some? address)
                    address
                    (:address current))]
    (jdbc/execute-one!
     ds
     ["UPDATE contacts
          SET name = ?, phone_number = ?, email = ?, address = ?
        WHERE id = ?"
      new-name new-phone new-email new-addr id])
    (find-by-id id)))

(defn delete!
  "Deletes a contact by id. Returns the number of affected rows."
  [id]
  (let [result (jdbc/execute-one!
                (db/datasource)
                ["DELETE FROM contacts WHERE id = ?" id])]
    (:next.jdbc/update-count result)))

;; ── Suggestions ───────────────────────────────────────────────────────────────

(defn name-suggestions
  "Returns up to `limit` distinct contact names that contain `q` (case-insensitive)."
  [q & {:keys [limit] :or {limit 10}}]
  (when-not (str/blank? q)
    (->> (jdbc/execute!
          (db/datasource)
          ["SELECT DISTINCT name
              FROM contacts
             WHERE LOWER(name) LIKE ?
             ORDER BY name ASC
             LIMIT ?"
           (str "%" (str/lower-case (str/trim q)) "%")
           limit]
          row-opts)
         (mapv :name))))

(ns phonebook.repository.users
  "Data-access layer for the `users` table."
  (:require [phonebook.db :as db]
            [next.jdbc :as jdbc]
            [next.jdbc.result-set :as rs]
            [clojure.string :as str]))

(def ^:private row-opts
  {:builder-fn rs/as-unqualified-lower-maps})

;; ── Read ──────────────────────────────────────────────────────────────────────

(defn find-by-id
  [id]
  (jdbc/execute-one!
   (db/datasource)
   ["SELECT id, full_name, email, username, hashed_password, created_at
       FROM users WHERE id = ?" id]
   row-opts))

(defn find-by-username
  [username]
  (jdbc/execute-one!
   (db/datasource)
   ["SELECT id, full_name, email, username, hashed_password, created_at
       FROM users WHERE username = ?" (str/lower-case username)]
   row-opts))

(defn find-by-email
  [email]
  (jdbc/execute-one!
   (db/datasource)
   ["SELECT id, full_name, email, username, hashed_password, created_at
       FROM users WHERE email = ?" (str/lower-case email)]
   row-opts))

(defn find-by-username-or-email
  "Used for login — matches either the username or email field."
  [identifier]
  (let [lower (str/lower-case (str/trim identifier))]
    (jdbc/execute-one!
     (db/datasource)
     ["SELECT id, full_name, email, username, hashed_password, created_at
         FROM users
        WHERE username = ? OR email = ?"
      lower lower]
     row-opts)))

;; ── Existence checks ──────────────────────────────────────────────────────────

(defn email-taken?
  [email]
  (let [row (jdbc/execute-one!
             (db/datasource)
             ["SELECT COUNT(*) AS cnt FROM users WHERE email = ?"
              (str/lower-case (str/trim email))]
             row-opts)]
    (pos? (or (:cnt row) 0))))

(defn username-taken?
  [username]
  (let [row (jdbc/execute-one!
             (db/datasource)
             ["SELECT COUNT(*) AS cnt FROM users WHERE username = ?"
              (str/lower-case (str/trim username))]
             row-opts)]
    (pos? (or (:cnt row) 0))))

;; ── Write ─────────────────────────────────────────────────────────────────────

(defn create!
  "Inserts a new user. Returns the inserted row."
  [{:keys [full_name email username hashed_password]}]
  (let [ds     (db/datasource)
        now    (java.sql.Timestamp. (System/currentTimeMillis))
        result (jdbc/execute-one!
                ds
                ["INSERT INTO users (full_name, email, username, hashed_password, created_at)
                  VALUES (?, ?, ?, ?, ?)"
                 (str/trim full_name)
                 (str/lower-case (str/trim email))
                 (str/lower-case (str/trim username))
                 hashed_password
                 now]
                {:return-keys true})]
    (find-by-id (or (:GENERATED_KEY result)
                    (:generated_key result)
                    (:id result)))))

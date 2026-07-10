(ns phonebook.auth.password
  "BCrypt password hashing via jBCrypt.
   Work factor 12 matches the .NET BCrypt.Net-Next default."
  (:import [org.mindrot.jbcrypt BCrypt]))

(def ^:private work-factor 12)

(defn hash-password
  "Returns a bcrypt hash of `plain-text` at work factor 12."
  [plain-text]
  (BCrypt/hashpw plain-text (BCrypt/gensalt work-factor)))

(defn verify-password
  "Returns true when `plain-text` matches the stored `hash`."
  [plain-text hash]
  (try
    (BCrypt/checkpw plain-text hash)
    (catch Exception _
      false)))

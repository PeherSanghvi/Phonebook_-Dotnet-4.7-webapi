(ns phonebook.service.auth
  "Auth business logic: register, login, get-me.
   Throws ex-info with :status and :message on expected errors
   so the exception middleware can produce the correct HTTP response."
  (:require [phonebook.repository.users :as user-repo]
            [phonebook.auth.jwt          :as jwt]
            [phonebook.auth.password     :as pwd]
            [phonebook.models            :as models]
            [phonebook.validation        :as v]
            [clojure.string              :as str]))

;; ── Register ──────────────────────────────────────────────────────────────────

(defn register!
  "Creates a new user account.
   Returns a token-response map on success.
   Throws 400 on validation failure, 409 on duplicate email/username."
  [body]
  (when-let [errors (v/validate-register body)]
    (throw (ex-info "Validation failed." {:status 400 :errors errors})))

  (let [{:keys [fullName email username password]} body]
    (when (user-repo/email-taken? email)
      (throw (ex-info "An account with this email already exists."
                      {:status 409})))
    (when (user-repo/username-taken? username)
      (throw (ex-info "This username is already taken."
                      {:status 409})))

    (let [hashed (pwd/hash-password password)
          user   (user-repo/create!
                  {:full_name       (str/trim fullName)
                   :email           email
                   :username        username
                   :hashed_password hashed})]
      (models/token-response
       (jwt/create-access-token (:username user))
       user))))

;; ── Login ─────────────────────────────────────────────────────────────────────

(defn login!
  "Authenticates by username-or-email + password.
   Returns a token-response map on success.
   Throws 400 on validation failure, 401 on bad credentials."
  [body]
  (when-let [errors (v/validate-login body)]
    (throw (ex-info "Validation failed." {:status 400 :errors errors})))

  (let [{:keys [usernameOrEmail password]} body
        user (user-repo/find-by-username-or-email usernameOrEmail)]
    (when-not (and user (pwd/verify-password password (:hashed_password user)))
      (throw (ex-info "Invalid credentials. Please check your username/email and password."
                      {:status 401})))
    (models/token-response
     (jwt/create-access-token (:username user))
     user)))

;; ── Get current user ──────────────────────────────────────────────────────────

(defn get-me
  "Returns the UserDto for `username`, or throws 401 if not found."
  [username]
  (let [user (user-repo/find-by-username username)]
    (when-not user
      (throw (ex-info "User not found." {:status 401})))
    (models/row->user-dto user)))

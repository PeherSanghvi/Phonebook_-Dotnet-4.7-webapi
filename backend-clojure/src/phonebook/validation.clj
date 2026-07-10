(ns phonebook.validation
  "Input validation helpers — mirrors the .NET attribute annotations exactly."
  (:require [clojure.string :as str]))

;; ── Phone ─────────────────────────────────────────────────────────────────────
;; Pattern: optional leading +, then digits / spaces / hyphens / parens, 5-20 chars total.
(def ^:private phone-pattern #"^\+?[\d\s\-\(\)]{5,20}$")

(defn valid-phone? [s]
  (and (string? s)
       (re-matches phone-pattern (str/trim s))))

;; ── Email ─────────────────────────────────────────────────────────────────────
;; Simple RFC-5321-ish pattern — matches .NET's EmailAddressAttribute behaviour.
(def ^:private email-pattern #"^[^\s@]+@[^\s@]+\.[^\s@]+$")

(defn valid-email? [s]
  (or (str/blank? s)                          ; optional field
      (re-matches email-pattern (str/trim s))))

;; ── Username ──────────────────────────────────────────────────────────────────
;; Letters, digits, underscores only; 3-50 characters.
(def ^:private username-pattern #"^[a-zA-Z0-9_]+$")

(defn valid-username? [s]
  (and (string? s)
       (let [t (str/trim s)]
         (and (>= (count t) 3)
              (<= (count t) 50)
              (re-matches username-pattern t)))))

;; ── Generic helpers ───────────────────────────────────────────────────────────

(defn required-string?
  "True when s is a non-blank string within [min-len, max-len]."
  [s min-len max-len]
  (and (string? s)
       (let [t (str/trim s)]
         (and (>= (count t) min-len)
              (<= (count t) max-len)))))

;; ── Contact validators ────────────────────────────────────────────────────────

(defn validate-contact-create
  "Returns a map of {field [error-messages]} or nil if valid."
  [{:keys [name phone_number email address]}]
  (let [errors (cond-> {}
                 (not (required-string? name 1 255))
                 (update :name (fnil conj []) "Name is required and must be 1-255 characters.")

                 (str/blank? phone_number)
                 (update :phone_number (fnil conj []) "Phone number is required.")

                 (and (not (str/blank? phone_number))
                      (not (valid-phone? phone_number)))
                 (update :phone_number (fnil conj [])
                         (str "'" phone_number "' is not a valid phone number. "
                              "Use E.164 format (e.g. +1234567890) or a local number."))

                 (and (not (str/blank? phone_number))
                      (> (count (str/trim phone_number)) 20))
                 (update :phone_number (fnil conj []) "Phone number must be at most 20 characters.")

                 (and (not (str/blank? email))
                      (not (valid-email? email)))
                 (update :email (fnil conj []) (str "'" email "' is not a valid e-mail address."))

                 (and (not (str/blank? address))
                      (> (count address) 1000))
                 (update :address (fnil conj []) "Address must be at most 1000 characters."))]
    (when (seq errors) errors)))

(defn validate-contact-update
  "Same rules as create but name is optional; phone_number is required."
  [{:keys [name phone_number email address]}]
  (let [errors (cond-> {}
                 (and (some? name)
                      (not (required-string? name 1 255)))
                 (update :name (fnil conj []) "Name must be 1-255 characters.")

                 (str/blank? phone_number)
                 (update :phone_number (fnil conj []) "Phone number is required.")

                 (and (not (str/blank? phone_number))
                      (not (valid-phone? phone_number)))
                 (update :phone_number (fnil conj [])
                         (str "'" phone_number "' is not a valid phone number. "
                              "Use E.164 format (e.g. +1234567890) or a local number."))

                 (and (not (str/blank? email))
                      (not (valid-email? email)))
                 (update :email (fnil conj []) (str "'" email "' is not a valid e-mail address."))

                 (and (not (str/blank? address))
                      (> (count address) 1000))
                 (update :address (fnil conj []) "Address must be at most 1000 characters."))]
    (when (seq errors) errors)))

;; ── Auth validators ───────────────────────────────────────────────────────────

(defn validate-register
  [{:keys [fullName email username password confirmPassword]}]
  (let [errors (cond-> {}
                 (not (required-string? fullName 2 255))
                 (update :fullName (fnil conj []) "Full name is required and must be 2-255 characters.")

                 (str/blank? email)
                 (update :email (fnil conj []) "Email is required.")

                 (and (not (str/blank? email))
                      (not (valid-email? email)))
                 (update :email (fnil conj []) "Please enter a valid email address.")

                 (not (valid-username? username))
                 (update :username (fnil conj [])
                         "Username must be 3-50 characters and contain only letters, digits, and underscores.")

                 (not (required-string? password 8 72))
                 (update :password (fnil conj []) "Password must be 8-72 characters.")

                 (not= password confirmPassword)
                 (update :confirmPassword (fnil conj []) "Passwords do not match."))]
    (when (seq errors) errors)))

(defn validate-login
  [{:keys [usernameOrEmail password]}]
  (let [errors (cond-> {}
                 (str/blank? usernameOrEmail)
                 (update :usernameOrEmail (fnil conj []) "Username or email is required.")

                 (str/blank? password)
                 (update :password (fnil conj []) "Password is required."))]
    (when (seq errors) errors)))

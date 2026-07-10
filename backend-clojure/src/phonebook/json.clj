(ns phonebook.json
  "Thin wrapper around muuntaja for JSON encoding.
   Returns UTF-8 byte arrays suitable as Ring response bodies."
  (:require [muuntaja.core :as m]))

(def ^:private instance
  (m/create
   (-> m/default-options
       (assoc :formats {"application/json"
                        (get-in m/default-options
                                [:formats "application/json"])}))))

(defn encode
  "Encodes `data` to a UTF-8 JSON byte array."
  ^bytes [data]
  (m/encode instance "application/json" data))

(defn decode
  "Decodes a JSON byte array / string / InputStream to a Clojure map
   with string keys."
  [input]
  (m/decode instance "application/json" input))

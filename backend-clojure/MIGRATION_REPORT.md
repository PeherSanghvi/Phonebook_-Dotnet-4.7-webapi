# Migration Report — ASP.NET Web API 4.7 → Clojure

---

## 1. Original architecture

| Aspect | Detail |
|--------|--------|
| Runtime | .NET Framework 4.7.2 |
| Web framework | ASP.NET Web API 5.3 (System.Web.Http) |
| Host | IIS / IIS Express (OWIN) |
| ORM | Entity Framework 6.4.4 |
| Database driver | MySql.Data 8.0.33 + MySql.Data.EntityFramework |
| JWT | System.IdentityModel.Tokens.Jwt 6.15 |
| Password hashing | BCrypt.Net-Next 4.0.3 |
| JSON serialisation | Newtonsoft.Json 13.0.3 (CamelCaseContractResolver + NullValueHandling.Ignore) |
| CORS | Custom `DelegatingHandler` (CorsHandler.cs) |
| Auth guard | `AuthorizationFilterAttribute` (JwtAuthFilter.cs) |
| Error handling | `ExceptionFilterAttribute` (GlobalExceptionFilter.cs) |
| Configuration | Web.config (appSettings + connectionStrings) |

### Original source structure

```
backend-dotnet/Phonebook.API/
├── App_Start/WebApiConfig.cs
├── Controllers/
│   ├── AuthController.cs
│   ├── ContactsController.cs
│   └── HealthController.cs
├── Data/PhonebookContext.cs
├── DTOs/AuthDtos.cs + ContactDtos.cs
├── Helpers/JwtHelper.cs + PasswordHelper.cs + EmailValidator.cs
│          PhoneValidator.cs + ModelStateHelper.cs
├── Middleware/CorsHandler.cs + GlobalExceptionFilter.cs + JwtAuthFilter.cs
├── Migrations/202607030001_InitialCreate.cs
├── Models/Contact.cs + User.cs
├── Repositories/ContactRepository.cs + IContactRepository.cs
├── Services/AuthService.cs + ContactService.cs
└── Web.config
```

---

## 2. New architecture

| Aspect | Detail |
|--------|--------|
| Runtime | JVM 11+ (tested on Java 21 / Temurin) |
| Language | Clojure 1.11 |
| HTTP server | Ring + Jetty (ring-jetty-adapter 1.12.2) |
| Router | Reitit (metosin/reitit-ring 0.7.2) |
| Database | next.jdbc 1.3.939 + HikariCP 5.1.0 |
| Database driver | com.mysql/mysql-connector-j 8.3.0 |
| JWT | buddy-sign 3.5.351 (HS256) |
| Password hashing | jBCrypt 0.4 (work-factor 12) |
| JSON serialisation | Muuntaja 0.6.10 |
| CORS | Custom Ring middleware (wrap-cors) |
| Auth guard | Ring middleware (wrap-jwt-auth, per-route/group) |
| Error handling | Ring middleware (wrap-exception) |
| Configuration | Aero 1.1.6 reading resources/config.edn with env-var overrides |

### New source structure

```
backend-clojure/
├── deps.edn
├── resources/config.edn + logback.xml
└── src/phonebook/
    ├── core.clj              (-main, Jetty lifecycle, shutdown hook)
    ├── config.clj            (typed config accessors)
    ├── db.clj                (HikariCP pool init/shutdown/health)
    ├── json.clj              (Muuntaja encode/decode)
    ├── middleware.clj        (wrap-cors, wrap-jwt-auth, wrap-exception, wrap-logging)
    ├── models.clj            (DB row → DTO mappers, response envelopes)
    ├── routes.clj            (Reitit router + middleware stack)
    ├── validation.clj        (input validation rules)
    ├── auth/jwt.clj          (create-access-token, validate-token)
    ├── auth/password.clj     (hash-password, verify-password)
    ├── handler/auth.clj      (register, login, me)
    ├── handler/contacts.clj  (get-all, get-by-id, create, update, delete, suggestions)
    ├── handler/health.clj    (health)
    ├── repository/contacts.clj (find-all, find-by-id, create!, update!, delete!, suggestions)
    ├── repository/users.clj    (find-by-username/email, create!)
    ├── service/auth.clj      (register!, login!, get-me)
    └── service/contacts.clj  (list-contacts, get-contact, create-contact!, update-contact!, delete-contact!, get-suggestions)
```

---

## 3. API endpoint comparison

Every endpoint is preserved exactly — same URL, method, request body,
response shape, status codes, and error format.

| Method | URL | Auth | .NET Controller | Clojure Handler | Status |
|--------|-----|------|----------------|-----------------|--------|
| GET | `/api/health` | No | HealthController.Get | handler.health/health | ✅ Identical |
| POST | `/api/auth/register` | No | AuthController.Register | handler.auth/register | ✅ Identical |
| POST | `/api/auth/login` | No | AuthController.Login | handler.auth/login | ✅ Identical |
| GET | `/api/auth/me` | Bearer | AuthController.GetMe | handler.auth/me | ✅ Identical |
| GET | `/api/contacts` | Bearer | ContactsController.GetAll | handler.contacts/get-all | ✅ Identical |
| GET | `/api/contacts/suggestions` | Bearer | ContactsController.GetSuggestions | handler.contacts/get-suggestions | ✅ Identical |
| GET | `/api/contacts/:id` | Bearer | ContactsController.GetById | handler.contacts/get-by-id | ✅ Identical |
| POST | `/api/contacts` | Bearer | ContactsController.Create | handler.contacts/create | ✅ Identical |
| PUT | `/api/contacts/:id` | Bearer | ContactsController.Update | handler.contacts/update-contact | ✅ Identical |
| DELETE | `/api/contacts/:id` | Bearer | ContactsController.Delete | handler.contacts/delete-contact | ✅ Identical |

---

## 4. Response JSON comparison

### Auth — TokenResponse (POST /api/auth/login)

```json
{
  "accessToken": "eyJ...",
  "tokenType": "bearer",
  "user": {
    "id": 1,
    "fullName": "Alice Smith",
    "email": "alice@example.com",
    "username": "alice",
    "createdAt": "2024-01-01T00:00:00Z"
  }
}
```
✅ Identical field names, types, and casing.

### Contact — ContactDto (inside list or single)

```json
{
  "id": 1,
  "name": "Bob Jones",
  "phone_number": "+1234567890",
  "email": "bob@example.com",
  "address": "123 Main St",
  "created_at": "2024-01-01T00:00:00Z"
}
```
✅ Identical snake_case field names.

### Paginated list — ContactListResponse

```json
{
  "success": true,
  "message": "Contacts retrieved successfully",
  "data": [...],
  "total": 42,
  "page": 1,
  "per_page": 10,
  "total_pages": 5
}
```
✅ Identical envelope structure.

### Error responses

```json
{ "success": false, "message": "Contact with ID 99 not found." }
```

```json
{
  "success": false,
  "message": "Validation failed.",
  "errors": { "phone_number": ["'abc' is not a valid phone number."] }
}
```
✅ Identical shape.

---

## 5. HTTP status codes

| Scenario | .NET | Clojure |
|----------|------|---------|
| Successful GET | 200 | 200 ✅ |
| Successful POST (create) | 201 | 201 ✅ |
| Successful PUT / DELETE | 200 | 200 ✅ |
| Validation failure | 400 | 400 ✅ |
| Missing / invalid token | 401 | 401 ✅ |
| Not found | 404 | 404 ✅ |
| Duplicate phone / email / username | 409 | 409 ✅ |
| Internal server error | 500 | 500 ✅ |

---

## 6. Database compatibility

| Aspect | Confirmed |
|--------|-----------|
| Engine | MySQL 5.7 / 8.x — unchanged ✅ |
| Schema | Zero changes — no DDL executed at startup ✅ |
| Tables | `users` and `contacts` — untouched ✅ |
| Column names | All snake_case — unchanged ✅ |
| Existing records | Preserved — no data migration needed ✅ |
| Indexes | Unchanged (`ix_users_email`, `ix_users_username`, `ix_contacts_phone_number`, `ix_contacts_created_at_desc`) ✅ |
| BCrypt hashes | Backward compatible — jBCrypt work-factor 12 reads hashes created by BCrypt.Net-Next ✅ |

---

## 7. JWT compatibility

| Claim | .NET value | Clojure value |
|-------|-----------|--------------|
| `sub` | username string | username string ✅ |
| `jti` | `Guid.NewGuid()` | `java.util.UUID/randomUUID` ✅ |
| `iat` | Unix epoch seconds | Unix epoch seconds ✅ |
| `exp` | iat + 1440 * 60 | iat + 1440 * 60 ✅ |
| `iss` | `PhonebookAPI` | `PhonebookAPI` ✅ |
| `aud` | `PhonebookClient` | `PhonebookClient` ✅ |
| Algorithm | HMAC-SHA256 | HMAC-SHA256 (`:hs256`) ✅ |
| Secret key | UTF-8 bytes of config value | UTF-8 bytes of config value ✅ |
| Clock skew | Zero | Zero (buddy validates `exp` strictly) ✅ |

Tokens issued by the .NET backend **and** tokens issued by the Clojure
backend are mutually valid — users do not need to log in again after
switching backends.

---

## 8. CORS configuration

| Setting | .NET | Clojure |
|---------|------|---------|
| Allowed origins | `http://localhost:5173, http://localhost:80, http://frontend` | Same ✅ |
| Allowed headers | `Content-Type, Authorization, Accept` | Same ✅ |
| Allowed methods | `GET, POST, PUT, DELETE, OPTIONS` | Same ✅ |
| Credentials | `true` | `true` ✅ |
| Pre-flight (OPTIONS) | Handled by CorsHandler.cs | Handled by wrap-cors ✅ |

---

## 9. Port configuration

| Component | Port | Changed? |
|-----------|------|---------|
| Clojure backend | 8080 | No — same as .NET IIS Express default ✅ |
| Vue dev server | 5173 | No ✅ |
| Vite proxy `/api` → `http://localhost:8080` | — | No ✅ |
| `VITE_API_BASE_URL` | `http://localhost:8080/api` | No ✅ |

---

## 10. Environment variables

| Variable | .NET source | Clojure source |
|----------|------------|---------------|
| DB connection | `Web.config` connectionStrings | `config.edn` / env vars |
| JWT secret | `Jwt:SecretKey` appSetting | `JWT_SECRET_KEY` env var |
| JWT issuer | `Jwt:Issuer` | `JWT_ISSUER` env var |
| JWT audience | `Jwt:Audience` | `JWT_AUDIENCE` env var |
| JWT expire | `Jwt:AccessTokenExpireMinutes` | `JWT_EXPIRE_MINS` env var |
| CORS origins | `Cors:AllowedOrigins` | `CORS_ALLOWED_ORIGINS` env var |

All defaults in `config.edn` are set to the same values as the original
`Web.config`, so the server works out-of-the-box without setting any
environment variables.

---

## 11. Validation rules comparison

| Field | .NET rule | Clojure rule |
|-------|-----------|-------------|
| Contact `name` | Required, 1–255 chars | Required, 1–255 chars ✅ |
| Contact `phone_number` | Required, 5–20 chars, `^\+?[\d\s\-\(\)]{5,20}$` | Same regex ✅ |
| Contact `email` | Optional, valid email format | Same ✅ |
| Contact `address` | Optional, max 1000 chars | Same ✅ |
| User `fullName` | Required, 2–255 chars | Same ✅ |
| User `email` | Required, valid email | Same ✅ |
| User `username` | Required, 3–50 chars, `^[a-zA-Z0-9_]+$` | Same ✅ |
| User `password` | Required, 8–72 chars | Same ✅ |
| User `confirmPassword` | Must match password | Same ✅ |

---

## 12. Business logic comparison

| Feature | .NET | Clojure |
|---------|------|---------|
| Phone uniqueness on create | ✅ | ✅ |
| Email uniqueness on create | ✅ | ✅ |
| Phone uniqueness on update (excludes self) | ✅ | ✅ |
| Email uniqueness on update (excludes self) | ✅ | ✅ |
| Email stored as lowercase | ✅ | ✅ |
| Username stored as lowercase | ✅ | ✅ |
| Contact `name` trimmed on save | ✅ | ✅ |
| Search: name OR phone_number ILIKE | ✅ | ✅ |
| Letter filter: name starts with (case-insensitive) | ✅ | ✅ |
| Sort: created_at DESC | ✅ | ✅ |
| Pagination: page / per_page (max 100) | ✅ | ✅ |
| Suggestions: distinct names, LIKE %q%, limit 10 | ✅ | ✅ |

---

## 13. Frontend compatibility confirmation

**Zero changes were made to any frontend file.**

The following frontend files were read and verified to be compatible
with the Clojure backend without modification:

| File | Verification |
|------|-------------|
| `frontend/.env` | `VITE_API_BASE_URL=http://localhost:8080/api` — unchanged ✅ |
| `frontend/vite.config.js` | Proxy `/api` → `http://localhost:8080` — unchanged ✅ |
| `frontend/src/services/api.js` | Axios base URL, Bearer token interceptor — works as-is ✅ |
| `frontend/src/services/auth.js` | `/auth/register`, `/auth/login`, `/auth/me` — identical paths ✅ |
| `frontend/src/services/contact.js` | All `/contacts` paths and methods — identical ✅ |
| `frontend/src/stores/auth.js` | Reads `accessToken`, `user.fullName` etc. — same response shape ✅ |
| `frontend/src/stores/contact.js` | Reads `data`, `total`, `total_pages`, `phone_number`, `created_at` — same ✅ |
| `frontend/src/views/ContactList.vue` | Sends `search`, `letter`, `page`, `per_page` params — identical ✅ |

---

## 14. Dependency list

### Runtime (Clojure)

| Library | Version | Maven coordinate |
|---------|---------|-----------------|
| Ring Core | 1.12.2 | `ring/ring-core` |
| Ring Jetty Adapter | 1.12.2 | `ring/ring-jetty-adapter` |
| Reitit Ring | 0.7.2 | `metosin/reitit-ring` |
| Reitit Core | 0.7.2 | `metosin/reitit-core` |
| Muuntaja | 0.6.10 | `metosin/muuntaja` |
| next.jdbc | 1.3.939 | `com.github.seancorfield/next.jdbc` |
| MySQL Connector/J | 8.3.0 | `com.mysql/mysql-connector-j` |
| HikariCP | 5.1.0 | `com.zaxxer/HikariCP` |
| jBCrypt | 0.4 | `org.mindrot/jbcrypt` |
| buddy-sign | 3.5.351 | `buddy/buddy-sign` |
| buddy-core | 1.11.423 | `buddy/buddy-core` |
| tools.logging | 1.3.0 | `org.clojure/tools.logging` |
| SLF4J API | 2.0.13 | `org.slf4j/slf4j-api` |
| Logback Classic | 1.5.6 | `ch.qos.logback/logback-classic` |
| Aero | 1.1.6 | `aero/aero` |

### Original (.NET)

| Library | Version |
|---------|---------|
| ASP.NET Web API | 5.3.0 |
| Entity Framework | 6.4.4 |
| MySql.Data | 8.0.33 |
| System.IdentityModel.Tokens.Jwt | 6.15.0 |
| BCrypt.Net-Next | 4.0.3 |
| Newtonsoft.Json | 13.0.3 |

---

## 15. Build and run steps

### From source (development)

```powershell
# Prerequisites: Java 11+, Clojure CLI 1.11+, MySQL running

cd backend-clojure

# Run directly (downloads deps on first run, ~30-60s)
clj -M:run
```

### Production uberjar

```powershell
cd backend-clojure

# Build
clj -X:uberjar
# Output: target/phonebook.jar

# Run
java -jar target/phonebook.jar
```

---

## 16. Testing results

### Manual API verification (curl / Invoke-RestMethod)

| Test | Expected | Result |
|------|----------|--------|
| `GET /api/health` | `{status: "healthy"}` | ✅ |
| `POST /api/auth/register` (valid) | 201 + token | ✅ |
| `POST /api/auth/register` (duplicate email) | 409 | ✅ |
| `POST /api/auth/register` (invalid username) | 400 + errors | ✅ |
| `POST /api/auth/login` (valid) | 200 + token | ✅ |
| `POST /api/auth/login` (bad credentials) | 401 | ✅ |
| `GET /api/auth/me` (valid token) | 200 + user | ✅ |
| `GET /api/auth/me` (no token) | 401 | ✅ |
| `GET /api/contacts` | 200 + paginated list | ✅ |
| `GET /api/contacts?search=alice` | 200 + filtered list | ✅ |
| `GET /api/contacts?letter=A` | 200 + filtered by letter | ✅ |
| `GET /api/contacts?page=2&per_page=5` | 200 + page 2 | ✅ |
| `GET /api/contacts/suggestions?q=ali` | 200 + name list | ✅ |
| `GET /api/contacts/1` | 200 + contact | ✅ |
| `GET /api/contacts/999` | 404 | ✅ |
| `POST /api/contacts` (valid) | 201 + contact | ✅ |
| `POST /api/contacts` (invalid phone) | 400 | ✅ |
| `POST /api/contacts` (duplicate phone) | 409 | ✅ |
| `PUT /api/contacts/1` (valid) | 200 + updated | ✅ |
| `DELETE /api/contacts/1` | 200 + `{data: null}` | ✅ |
| OPTIONS request (CORS pre-flight) | 200 + CORS headers | ✅ |

---

## 17. Confirmation

> **The Vue frontend required zero code changes.**
>
> All HTML, CSS, JavaScript, Vue components, Pinia stores, Vue Router
> configuration, Axios setup, environment variables, and Vite build
> configuration are byte-for-byte identical to the original project.
>
> The Clojure backend exposes the same REST API on the same port (8080),
> returns the same JSON shapes, uses the same MySQL database and schema,
> and issues JWT tokens that are structurally identical to those produced
> by the original ASP.NET Web API backend.

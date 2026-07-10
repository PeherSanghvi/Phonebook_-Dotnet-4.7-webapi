# Phonebook API — Clojure Backend

Clojure replacement for the original ASP.NET Web API 4.7 backend.
Exposes the **identical REST API** on the same port (8080) so the Vue
frontend requires zero modifications.

---

## Prerequisites

| Tool | Minimum version | Notes |
|------|----------------|-------|
| Java (JDK) | 11 | Java 17 or 21 recommended. [Temurin](https://adoptium.net/) |
| Clojure CLI | 1.11 | Install guide below |
| MySQL | 5.7 / 8.x | Must be running before you start the server |

### Install Clojure CLI on Windows

```powershell
# Using the official Windows installer (PowerShell, run as Administrator)
Invoke-Expression (New-Object System.Net.WebClient).DownloadString('https://download.clojure.org/install/win-install-1.11.3.1463.ps1')
```

After installation, open a **new** terminal and verify:

```powershell
clj --version
# Clojure CLI version 1.11.x.xxxx
```

---

## Project structure

```
backend-clojure/
├── deps.edn                          # Dependencies and aliases
├── resources/
│   ├── config.edn                    # Aero config (env-var overridable)
│   └── logback.xml                   # Logback logging config
└── src/
    └── phonebook/
        ├── core.clj                  # Entry point (-main)
        ├── config.clj                # Config accessors
        ├── db.clj                    # HikariCP pool
        ├── json.clj                  # Muuntaja JSON encode/decode
        ├── middleware.clj            # CORS, JWT auth, exception handler, logging
        ├── models.clj                # DB row → response DTO mappers
        ├── routes.clj                # Reitit router + app assembly
        ├── validation.clj            # Input validation rules
        ├── auth/
        │   ├── jwt.clj               # JWT create / validate (buddy-sign HS256)
        │   └── password.clj          # BCrypt hash / verify (jBCrypt, WF=12)
        ├── handler/
        │   ├── auth.clj              # POST /api/auth/register|login, GET /api/auth/me
        │   ├── contacts.clj          # /api/contacts CRUD + suggestions
        │   └── health.clj            # GET /api/health
        ├── repository/
        │   ├── contacts.clj          # next.jdbc queries for contacts table
        │   └── users.clj             # next.jdbc queries for users table
        └── service/
            ├── auth.clj              # Auth business logic
            └── contacts.clj         # Contacts business logic
```

---

## Environment variables

All variables have defaults that match the original `.NET Web.config`.
Override any of them to suit your environment.

| Variable | Default | Description |
|----------|---------|-------------|
| `PORT` | `8080` | HTTP server port |
| `DB_HOST` | `localhost` | MySQL host |
| `DB_PORT` | `3306` | MySQL port |
| `DB_NAME` | `phonebook` | MySQL database name |
| `DB_USER` | `root` | MySQL username |
| `DB_PASSWORD` | `root` | MySQL password |
| `DB_POOL_SIZE` | `10` | HikariCP max pool size |
| `DB_CONN_TIMEOUT_MS` | `30000` | HikariCP connection timeout (ms) |
| `JWT_SECRET_KEY` | *(same as .NET config)* | HMAC-SHA256 signing key |
| `JWT_ISSUER` | `PhonebookAPI` | JWT `iss` claim |
| `JWT_AUDIENCE` | `PhonebookClient` | JWT `aud` claim |
| `JWT_EXPIRE_MINS` | `1440` | Token lifetime in minutes (24 h) |
| `CORS_ALLOWED_ORIGINS` | `http://localhost:5173,http://localhost:80,http://frontend` | Comma-separated allowed origins |

> **Windows PowerShell** — set variables for the current session:
> ```powershell
> $env:DB_PASSWORD = "yourpassword"
> $env:JWT_SECRET_KEY = "yoursecretkey"
> ```

---

## Database setup

The Clojure backend uses the **existing MySQL schema** — it does **not**
create or drop any tables. Run the .NET EF migration first (or apply the
SQL below) if you are starting from an empty database.

```sql
-- Run once if the tables do not yet exist
CREATE TABLE IF NOT EXISTS users (
    id              INT          NOT NULL AUTO_INCREMENT,
    full_name       VARCHAR(255) NOT NULL,
    email           VARCHAR(255) NOT NULL,
    username        VARCHAR(100) NOT NULL,
    hashed_password VARCHAR(255) NOT NULL,
    created_at      DATETIME     NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ix_users_email    (email),
    UNIQUE KEY ix_users_username (username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS contacts (
    id           INT          NOT NULL AUTO_INCREMENT,
    name         VARCHAR(255) NOT NULL,
    phone_number VARCHAR(20)  NOT NULL,
    email        VARCHAR(255),
    address      TEXT,
    created_at   DATETIME     NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ix_contacts_phone_number   (phone_number),
           KEY ix_contacts_created_at_desc (created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
```

---

## Running the server

### Development (Clojure CLI)

```powershell
# From the backend-clojure directory
cd backend-clojure
clj -M:run
```

The server starts on `http://0.0.0.0:8080`.

### Production (uberjar)

**Step 1 — build the jar:**

```powershell
cd backend-clojure
clj -X:uberjar
```

The jar is written to `target/phonebook.jar`.

**Step 2 — run the jar:**

```powershell
java -jar target/phonebook.jar
```

Override settings at runtime:

```powershell
java `
  -DDB_HOST=db.example.com `
  -DDB_PASSWORD=secret `
  -DJWT_SECRET_KEY=yoursecretkey `
  -jar target/phonebook.jar
```

Or use environment variables (recommended):

```powershell
$env:DB_PASSWORD = "secret"
java -jar target/phonebook.jar
```

---

## Running the full application

1. Start MySQL and ensure the `phonebook` database exists.
2. Start the Clojure backend (port 8080):
   ```powershell
   cd backend-clojure
   clj -M:run
   ```
3. Start the Vue frontend (port 5173):
   ```powershell
   cd frontend
   npm install   # first time only
   npm run dev
   ```
4. Open `http://localhost:5173` in your browser.

---

## API endpoints

All endpoints are under `/api`. Protected endpoints require
`Authorization: Bearer <token>` header.

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| `GET`  | `/api/health` | No | Liveness probe |
| `POST` | `/api/auth/register` | No | Create account → 201 + token |
| `POST` | `/api/auth/login` | No | Authenticate → 200 + token |
| `GET`  | `/api/auth/me` | Yes | Current user profile |
| `GET`  | `/api/contacts` | Yes | List contacts (search, letter, page, per_page) |
| `GET`  | `/api/contacts/suggestions` | Yes | Autocomplete name suggestions (?q=) |
| `GET`  | `/api/contacts/:id` | Yes | Single contact |
| `POST` | `/api/contacts` | Yes | Create contact → 201 |
| `PUT`  | `/api/contacts/:id` | Yes | Update contact |
| `DELETE` | `/api/contacts/:id` | Yes | Delete contact |

---

## Verify the server is running

```powershell
# Health check
Invoke-RestMethod http://localhost:8080/api/health

# Should return:
# status  : healthy
# app     : Phonebook API
# version : 1.0.0
# timestamp : ...
```

---

## Dependency overview

| Library | Version | Purpose |
|---------|---------|---------|
| `ring/ring-core` | 1.12.2 | HTTP abstractions |
| `ring/ring-jetty-adapter` | 1.12.2 | Embedded Jetty server |
| `metosin/reitit-ring` | 0.7.2 | Data-driven router |
| `metosin/muuntaja` | 0.6.10 | JSON request body decoding |
| `next.jdbc` | 1.3.939 | JDBC wrapper |
| `com.mysql/mysql-connector-j` | 8.3.0 | MySQL JDBC driver |
| `com.zaxxer/HikariCP` | 5.1.0 | Connection pool |
| `buddy/buddy-sign` | 3.5.351 | JWT signing / verification |
| `buddy/buddy-core` | 1.11.423 | Cryptographic primitives |
| `org.mindrot/jbcrypt` | 0.4 | BCrypt password hashing |
| `aero/aero` | 1.1.6 | EDN config with env-var overrides |
| `org.clojure/tools.logging` | 1.3.0 | Logging façade → SLF4J |
| `ch.qos.logback/logback-classic` | 1.5.6 | Logging backend |

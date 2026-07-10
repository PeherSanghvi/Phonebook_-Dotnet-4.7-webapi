# Phonebook Application (Clojure + Vue 3)

A full-stack Phonebook application built with **Clojure REST API** and **Vue 3**, featuring JWT Authentication, Contact Management, MySQL database integration, pagination, search, and a modern responsive UI.

---

# Features

* User Registration & Login
* JWT Authentication
* Contact CRUD (Create, Read, Update, Delete)
* Search Contacts
* Google-style Contact Suggestions / Autocomplete
* Pagination Support
* Email & Phone Validation
* Duplicate Contact Detection
* 10,000+ Contact Data Support
* Responsive Vue 3 Frontend
* MySQL Database
* REST API
* Token-based Authentication

---

# Tech Stack

## Backend

* Clojure
* Ring
* Jetty Server
* next.jdbc
* MySQL
* JWT Authentication
* HikariCP Connection Pool
* JSON API Responses

## Frontend

* Vue 3
* Vite
* Pinia
* Vue Router
* Axios
* Tailwind CSS

## Database

* MySQL

---

# Project Structure

```
Phonebook_Application/
│
├── backend-clojure/
│   │
│   ├── src/
│   │   └── phonebook/
│   │       ├── core.clj
│   │       ├── db.clj
│   │       ├── models.clj
│   │       ├── routes.clj
│   │       ├── controllers/
│   │       ├── services/
│   │       ├── middleware/
│   │       └── repositories/
│   │
│   ├── deps.edn
│   └── README.md
│
├── frontend/
│   │
│   ├── src/
│   ├── public/
│   ├── tests/
│   └── package.json
│
└── README.md
```

---

# Requirements

Install:

* Java JDK 21+
* Clojure CLI
* Node.js 18+
* MySQL Server

---

# Backend Setup

Navigate to backend:

```bash
cd backend-clojure
```

Install dependencies:

```bash
clj -P
```

Configure MySQL connection.

Example:

```
Database: phonebook
Host: localhost
Port: 3306
Username: root
Password: your_password
```

Start backend:

```bash
clj -M:run
```

Backend will start on:

```
http://localhost:8080
```

---

# Frontend Setup

Navigate:

```bash
cd frontend
```

Install packages:

```bash
npm install
```

Create `.env` file:

```env
VITE_API_BASE_URL=http://localhost:8080/api
```

Start Vue application:

```bash
npm run dev
```

Frontend:

```
http://localhost:5173
```

---

# Authentication Endpoints

| Method | Endpoint             |
| ------ | -------------------- |
| POST   | `/api/auth/register` |
| POST   | `/api/auth/login`    |
| GET    | `/api/auth/me`       |

---

# Contact Endpoints

| Method | Endpoint             |
| ------ | -------------------- |
| GET    | `/api/contacts`      |
| POST   | `/api/contacts`      |
| GET    | `/api/contacts/{id}` |
| PUT    | `/api/contacts/{id}` |
| DELETE | `/api/contacts/{id}` |

---

# Search & Pagination

Get paginated contacts:

```
GET /api/contacts?page=1&per_page=20
```

Response:

```json
{
  "success": true,
  "data": [],
  "total": 10000,
  "page": 1,
  "per_page": 20,
  "total_pages": 500
}
```

Search contacts:

```
GET /api/contacts/search?q=john
```

Suggestions:

```
GET /api/contacts/suggestions?q=jo
```

---

# Running the Project

## Start Backend

```bash
cd backend-clojure
clj -M:run
```

Backend:

```
http://localhost:8080
```

---

## Start Frontend

Open another terminal:

```bash
cd frontend
npm run dev
```

Frontend:

```
http://localhost:5173
```

---

# Database

Database:

```
MySQL
```

Required tables:

```
users
contacts
```

Example:

```
phonebook
 ├── users
 └── contacts
```

Database connection is configured in the backend database configuration file.

---

# API Testing

Recommended tools:

* Postman
* Thunder Client
* curl

Health Check:

```
GET http://localhost:8080/api/health
```

Register User:

```
POST http://localhost:8080/api/auth/register
```

Login:

```
POST http://localhost:8080/api/auth/login
```

Create Contact:

```
POST http://localhost:8080/api/contacts
```

---

---

# License

MIT License

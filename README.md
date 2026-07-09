# Phonebook Application (.NET Framework 4.7)

A full-stack Phonebook application built with **ASP.NET Web API (.NET Framework 4.7)** and **Vue 3**, featuring JWT Authentication, Contact Management, MySQL database, and a modern responsive UI.

---

# Features

- User Registration & Login
- JWT Authentication
- Contact CRUD (Create, Read, Update, Delete)
- Search Contacts
- Pagination
- Email & Phone Validation
- Duplicate Contact Detection
- Responsive Vue 3 Frontend
- MySQL Database
- REST API
- IIS Express Support

---

# Tech Stack

## Backend

- ASP.NET Web API (.NET Framework 4.7)
- Entity Framework 6
- MySQL
- JWT Authentication
- Newtonsoft.Json

## Frontend

- Vue 3
- Vite
- Pinia
- Vue Router
- Axios
- Tailwind CSS

---

# Project Structure

```
Phonebook_Dotnet_4.7_WebAPI/
│
├── backend-dotnet/
│   ├── Phonebook.API/
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   ├── Middleware/
│   │   ├── Helpers/
│   │   ├── Data/
│   │   ├── Migrations/
│   │   └── App_Start/
│   │
│   └── Phonebook.sln
│
├── frontend/
│   ├── src/
│   ├── public/
│   ├── tests/
│   └── package.json
│
└── README.md
```

---

# Requirements

- Visual Studio 2022
- .NET Framework 4.7
- Node.js 18+
- MySQL Server
- IIS Express

---

# Backend Setup

```bash
cd backend-dotnet
```

Restore NuGet packages.

Build the solution.

Run using IIS Express.

API will be available at:

```
http://localhost:8080
```

Health endpoint:

```
http://localhost:8080/api/health
```

---

# Frontend Setup

```bash
cd frontend
npm install
```

Create `.env`

```env
VITE_API_BASE_URL=http://localhost:8080/api
```

Start development server

```bash
npm run dev
```

Frontend:

```
http://localhost:5173
```

---

# Authentication Endpoints

| Method | Endpoint |
|---------|----------|
| POST | /api/auth/register |
| POST | /api/auth/login |
| GET | /api/auth/me |

---

# Contact Endpoints

| Method | Endpoint |
|---------|----------|
| GET | /api/contacts |
| POST | /api/contacts |
| GET | /api/contacts/{id} |
| PUT | /api/contacts/{id} |
| DELETE | /api/contacts/{id} |

---

# Running the Project

## Backend

```bash
cd backend-dotnet
```

Run with IIS Express

```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"<ProjectPath>\backend-dotnet\Phonebook.API" /port:8080
```

---

## Frontend

```bash
cd frontend
npm run dev
```

---

# Database

Database: **MySQL**

Update the connection string in:

```
Phonebook.API/Web.config
```

Then run the application.

---

# API Testing

Use:

- Postman
- Thunder Client
- curl

Example Health Check

```
GET http://localhost:8080/api/health
```

Example Register

```
POST http://localhost:8080/api/auth/register
```

---

# Screenshots

- Login Page
- Register Page
- Dashboard
- Contacts
- Add Contact
- Edit Contact

(Add screenshots here)

---

# Future Improvements

- Forgot Password
- Profile Management
- Contact Groups
- Import/Export CSV
- Dark Mode
- Unit Tests

---

# License

MIT License
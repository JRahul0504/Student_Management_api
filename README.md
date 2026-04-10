# 🎓 Student Management System API

A **production-ready ASP.NET Core Web API** for managing student data with secure authentication, clean architecture practices, and industry-standard tools.

---

# 🚀 Features

* ✅ Full CRUD Operations (Create, Read, Update, Delete)
* 🔐 JWT Authentication
* 🧩 Dependency Injection (DI)
* ⚙️ Entity Framework Core (Code First)
* 🔄 AutoMapper for object mapping
* ✅ FluentValidation for input validation
* 🛡️ Global Exception Handling Middleware
* 📊 Serilog Logging
* 📘 Swagger API Documentation

---

# 🧰 Tech Stack

* ASP.NET Core Web API (.NET 8)
* Entity Framework Core
* SQL Server
* JWT Bearer Authentication
* AutoMapper
* FluentValidation
* Serilog
* Swagger (Swashbuckle)

---

# 📦 NuGet Packages

```powershell
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Microsoft.AspNetCore.Authentication.JwtBearer
AutoMapper.Extensions.Microsoft.DependencyInjection
FluentValidation.AspNetCore
Serilog.AspNetCore
Serilog.Sinks.File
Swashbuckle.AspNetCore
```

---

# 📁 Project Structure

```
StudentManagementAPI
│
├── Controllers
├── Models
├── DTOs
├── Data
├── Repository
├── Middleware
├── Mapping
├── Validators
├── appsettings.json
└── Program.cs
```

---

# ⚙️ Setup Instructions

## 1️⃣ Clone Repository

```bash
git clone https://github.com/your-username/student-management-api.git
cd student-management-api
```

---

## 2️⃣ Configure Database

Update `appsettings.json`:

```json
"ConnectionStrings": {
  "Default": "Server=.;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

---

## 3️⃣ Run Migration

```powershell
Add-Migration Init
Update-Database
```

---

## 4️⃣ Run Project

```bash
dotnet run
```

Swagger will open at:

```
https://localhost:xxxx/swagger
```

---

# 🔐 Authentication Flow

1. Call **POST /api/Auth/login**
2. Get JWT Token
3. Click **Authorize** in Swagger
4. Add:

```
Bearer YOUR_TOKEN
```

---

# 📚 API Endpoints

## 🔐 Auth

| Method | Endpoint        | Description           |
| ------ | --------------- | --------------------- |
| POST   | /api/Auth/login | Login & get JWT token |

---

## 🎓 Student

| Method | Endpoint          | Description        |
| ------ | ----------------- | ------------------ |
| GET    | /api/Student      | Get all students   |
| GET    | /api/Student/{id} | Get student by ID  |
| POST   | /api/Student      | Create new student |
| PUT    | /api/Student/{id} | Update student     |
| DELETE | /api/Student/{id} | Delete student     |

---

# 🧪 Testing

* Swagger UI (built-in)
* Postman for API testing

---

# 📊 Logging

Logs are stored in:

```
/logs/log.txt
```

---

# ⚠️ Error Handling

Global exception middleware handles:

* Internal server errors
* Validation errors
* Unexpected exceptions

---

# 🧠 Key Concepts Used

* Middleware Pipeline
* JWT Authentication Flow
* Repository Pattern
* Dependency Injection
* Clean Code Practices

---

# 🎯 Interview Highlights

This project demonstrates:

* Real-world API development
* Secure authentication using JWT
* Clean architecture with separation of concerns
* Logging and exception handling
* Unit testing readiness

---

# 🚀 Future Improvements

* 🔑 Role-Based Authorization (Admin/User)
* 🔄 Refresh Token Implementation
* 📄 Pagination & Filtering
* 🐳 Docker Support
* ☁️ Deployment (Azure / IIS)

---

# 👨‍💻 Author

**Rahul Jatve**

---

# ⭐ Support

If you like this project, give it a ⭐ on GitHub!

---

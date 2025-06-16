# 📦 Course Catalog API

## 🚀 Task Title
**Design and Implement a Scalable ASP.NET Web API for Course Catalog Management**

---

## 📝 Description

Build a full-featured ASP.NET Web API for managing a course catalog system used by a training institute. The system should support course listing, enrollment management, user role-based access (Admin, Instructor, Student), and configuration-based feature toggling. This solution must demonstrate mastery of enterprise-level architecture and best practices.

---

## 📋 Business Requirements

### 🧑‍🎓 User Roles

- **Admin**:
  - Add, update, delete courses.
  - Manage users and assign roles.
  - Enable or disable features via configuration.

- **Instructor**:
  - Create or update content for assigned courses.
  - View enrollments for their courses.

- **Student**:
  - Browse and search available courses.
  - Enroll in courses.
  - View their enrollment history.

---

### 📘 Course Features

- Every course has:
  - Title, Description, Category
  - Instructor assignment
  - Start and end dates
  - Capacity (max number of students)
  - Tags (e.g., "dotnet", "webdev", "cloud")

- Soft delete feature (disabled courses not shown to students).
- Full-text search and filtering by category, tag, or date range.

---

### 📜 Enrollment Management

- Students can enroll or drop courses (if within allowed window).
- Capacity enforcement (no over-enrollment).
- Prevent duplicate enrollments.
- Enrollment logs per student.

---

### ⚙️ Configuration Requirements

- Toggle features using app settings (e.g., `EnableEnrollment = true`).
- Use the `IOptions<T>` pattern for settings.
- All configuration should be injectable and testable.

---

## 🎯 Objective

By completing this project, the learner will:

- Architect a real-world ASP.NET Web API using Onion Architecture.
- Implement role-based authentication and authorization using JWT.
- Use EF Core or Dapper for layered, testable data access.
- Apply dependency injection across services and repositories.
- Handle routing, error handling, filters, and logging.
- Understand configuration and feature toggling using `IOptions`.
- Secure the API with JWT and custom policies.
- Work with clean, maintainable code using best practices.

---

## 🧠 Topics Covered

- ASP.NET Core Web API
- Onion Architecture
- Controllers and Routing
- Dependency Injection
- EF Core or Dapper for Data Access
- DTOs and Model Validation
- Authentication using JWT
- Role-Based Authorization
- Configuration using `IOptions<T>`
- Middleware and Custom Filters
- Global Exception Handling
- Pagination, Filtering, and Searching
- Clean Architecture Principles
- SOLID & DRY Principles

---

## 🛠 Instructions

1. **Fork** this repository to your own GitHub account.
2. Set up the solution using the provided structure and implement the required features.
3. Use best practices, SOLID principles, and clean code techniques.
4. Structure the solution using Onion Architecture:
   - Domain
   - Application
   - Infrastructure
   - Web API
5. Use EF Core (or Dapper/ADO.NET) for your preferred data access technique.
6. Authenticate using JWT tokens.
7. Add Swagger for API exploration and testing.
8. Run and test the API using Swagger or Postman.
9. Submit your solution via Pull Request or as instructed.

---

## 📁 Project Structure

```
CourseCatalogAPI/
│
├── src/
│   ├── CourseCatalog.API/              → Web API layer (Controllers, Filters, Middleware)
│   ├── CourseCatalog.Application/      → Application logic, DTOs, Services, Interfaces
│   ├── CourseCatalog.Domain/           → Core entities and repository interfaces
│   ├── CourseCatalog.Infrastructure/   → EF Core or Dapper implementations
│
└── README.md
```

---

## 🔐 Authentication & Authorization

- Use **JWT Bearer Tokens** for authentication.
- Create seed users (Admin, Instructor, Student) on startup.
- Secure endpoints using `[Authorize(Roles = "Admin")]` and similar attributes.
- Implement token-based login via `AuthController`.

---

## 💡 Examples of Use Cases

| Role       | Action                                  | Endpoint                  |
|------------|------------------------------------------|---------------------------|
| Admin      | Add a new course                         | POST /api/courses         |
| Instructor | Update course content                    | PUT /api/courses/{id}     |
| Student    | Enroll in a course                       | POST /api/enrollments     |
| Admin      | Assign an instructor to a course         | PUT /api/courses/{id}/assign |
| All        | Search courses by category or keyword    | GET /api/courses/search   |

---

## ⚠️ Notes

- You may skip unit testing for this task.
- Use meaningful logging and error handling via middleware.
- Focus on clean architecture, correctness, and maintainability.
- Follow standard naming conventions and separation of concerns.
- Use `.NET 8` and `Nullable Reference Types` where appropriate.

---

Happy coding! 🎓🚀

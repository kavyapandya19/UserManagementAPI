# 👤 User Management API

## 📌 Project Overview
The **User Management API** is a RESTful API built using ASP.NET Core. It allows internal teams (HR and IT) to efficiently manage user data through standard CRUD operations.

This project was developed as part of a learning activity and enhanced using **Microsoft Copilot** for code generation, debugging, and optimization.

---

## 🚀 Features

- ✅ Create, Read, Update, Delete (CRUD) user records  
- ✅ Input validation (Name & Email)  
- ✅ Global error handling using middleware  
- ✅ Request & response logging  
- ✅ Token-based authentication middleware  
- ✅ Swagger UI for API testing  

---

## 🛠️ Technologies Used

- ASP.NET Core Web API  
- C#  
- Swagger (OpenAPI)  
- Middleware Architecture  

---

## 📂 API Endpoints

| Method | Endpoint | Description |
|--------|--------|------------|
| GET | `/users` | Get all users |
| GET | `/users/{id}` | Get user by ID |
| POST | `/users` | Create a new user |
| PUT | `/users/{id}` | Update user |
| DELETE | `/users/{id}` | Delete user |

---

## 🔐 Authentication

All endpoints require a token in the request header:
If the token is missing or invalid, the API returns:


---

## ⚙️ Middleware Implementation
 1. 🧯 Error Handling Middleware
- Catches unhandled exceptions  
- Returns consistent JSON response:
```json
{
  "error": "Internal server error"
}

2. 🔐 Authentication Middleware
Validates incoming request tokens
Blocks unauthorized access

3. 📊 Logging Middleware
Logs:
HTTP method
Request path
Response status code

✅ Validation Rules
Name must not be empty
Email must be in valid format

🤖 Use of Microsoft Copilot

Microsoft Copilot played a significant role in improving development efficiency and code quality:

🔍 1. Code Generation
Generated initial CRUD endpoints
Helped scaffold middleware components

🐞 2. Debugging Assistance
Identified missing validation for user inputs
Suggested improvements for handling null values and edge cases

⚡ 3. Performance Optimization
Recommended using an incremental ID instead of recalculating maximum ID
Helped simplify logic in API endpoints

🧱 4. Middleware Design
Assisted in creating:
Logging middleware
Authentication middleware
Error-handling middleware

🧹 5. Code Refactoring
Suggested removing redundant try-catch blocks
Encouraged use of centralized error handling

🧪 Testing

The API was tested using:
Swagger UI
Postman

Test Cases:
Valid requests with correct token
Invalid/missing token
Invalid input data
Non-existent user IDs
Exception handling scenarios

📈 Future Improvements
🔄 Integration with a database (EF Core + SQL Server)
🔐 Replace static token with JWT authentication
📝 Add DTOs and Fluent Validation
📊 Integrate structured logging (Serilog)

📌 Conclusion
This project demonstrates the use of ASP.NET Core to build a secure and maintainable API. The integration of middleware and the assistance of Microsoft Copilot significantly improved development speed, code quality, and overall design.

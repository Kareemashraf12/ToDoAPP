ToDo Application API

A secure ASP.NET Core Web API for managing personal ToDo items with JWT authentication. Each user can create, read, update, delete, and filter their own ToDo tasks.

Features

User registration and login

JWT-based authentication and authorization

Create, read, update, and delete ToDo items

Mark ToDo items as completed

Filter ToDo items by completion status

User-specific data isolation

Swagger UI for API testing

Technology Stack

ASP.NET Core Web API

SQL Server

Entity Framework Core

ASP.NET Core Identity

JWT (JSON Web Token) Authentication

Swagger / OpenAPI

Project Structure

ToDoApp

Application: DTOs, Interfaces, Services

Domain: Entities and Repository Interfaces

Infrastructure: DbContext, Repositories, Identity

Api: Controllers

Program.cs: Application configuration

Setup Instructions

Clone the repository
git clone https://github.com/your-username/todo-app.git

cd todo-app

Configure database connection in appsettings.json
"ConnectionStrings": {
"ToDoConnection": "Server=YOUR_SERVER;Database=ToDoDb;Trusted_Connection=True;"
}

Apply database migrations
dotnet ef database update

Run the application
dotnet run

Open Swagger UI
https://localhost:5001/swagger/index.html

Authentication

This API uses JWT authentication.

Register a new user
POST /api/auth/register

Login to get JWT token
POST /api/auth/login

Use the token in the Authorization header
Authorization: Bearer YOUR_TOKEN_HERE

ToDo API Endpoints

Authentication

POST /api/auth/register

POST /api/auth/login

ToDo (Authorization Required)

GET /api/todo → Get all ToDo items for the logged-in user

GET /api/todo/{id} → Get a specific ToDo item

POST /api/todo → Create a new ToDo item

PUT /api/todo/{id} → Update a ToDo item

DELETE /api/todo/{id} → Delete a ToDo item

PUT /api/todo/{id}/done → Mark a ToDo item as completed

GET /api/todo/filter?isComplete=true → Filter ToDo items

Notes

Each ToDo item is linked to the authenticated user

The database generates the ToDo Id automatically

POST requests return HTTP 201 (Created) following REST standards

Swagger supports JWT authentication using the Bearer scheme

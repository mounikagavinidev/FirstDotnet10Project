# Student Management System

## Project Overview

Student Management System is an ASP.NET Core Web API application developed to manage student information. It provides RESTful API endpoints to perform CRUD operations using C#, Entity Framework Core, and SQL Server.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- SQL Server
- Visual Studio

## Features

- Add new student details
- Retrieve all student records
- Update existing student information
- Delete student records
- Store and manage student data using SQL Server
- Implement database operations using Entity Framework Core
- Use Repository Pattern for data access

## API Endpoints
# Student Management System

## Project Overview

Student Management System is an ASP.NET Core Web API application developed to manage student information. It provides RESTful API endpoints to perform CRUD operations using C#, Entity Framework Core, and SQL Server.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- SQL Server
- Visual Studio

## Features

- Add new student details
- Retrieve all student records
- Update existing student information
- Delete student records
- Store and manage student data using SQL Server
- Implement database operations using Entity Framework Core
- Use Repository Pattern for data access

## API Endpoints

| HTTP Method | Endpoint | Description |
|:---|:---|:---|
| GET | `/api/School/GetAllStudents` | Retrieve all students |
| POST | `/api/School/AddStudent` | Add a new student |
| PUT | `/api/School/UpdateStudent` | Update student details |
| DELETE | `/api/School/DeleteStudent/{studentId}` | Delete a student |

## Project Structure

- **Controllers** – Handles incoming API requests.
- **Models** – Contains student and database models.
- **DTO** – Contains Data Transfer Objects.
- **Repositories** – Handles student data access operations.
- **Migrations** – Manages database schema changes.

## Database

- SQL Server is used for storing student information.
- Entity Framework Core is used for database operations.
- Code First Migrations are used to manage database schema changes.

## How to Run

1. Clone this repository.
2. Open the solution in Visual Studio.
3. Configure your SQL Server connection string in `appsettings.json`.
4. Apply the Entity Framework Core migrations using the Package Manager Console command `Update-Database`.
5. Build and run the application.

## Author

Mounika Gavini

## Project Structure

- **Controllers** – Handles incoming API requests.
- **Models** – Contains student and database models.
- **DTO** – Contains Data Transfer Objects.
- **Repositories** – Handles student data access operations.
- **Migrations** – Manages database schema changes.

## Database

- SQL Server is used for storing student information.
- Entity Framework Core is used for database operations.
- Code First Migrations are used to manage database schema changes.

## How to Run

1. Clone this repository.
2. Open the solution in Visual Studio.
3. Configure your SQL Server connection string in `appsettings.json`.
4. Apply the Entity Framework Core migrations using the Package Manager Console command `Update-Database`.
5. Build and run the application.

## Author

Mounika Gavini

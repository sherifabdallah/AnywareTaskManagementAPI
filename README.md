# Anyware Task Management API

A Task Management Backend API built with .NET 9, showcasing a clean DDD-style architecture, RESTful API design, JWT authentication, Redis caching, and background processing.

## Project Architecture

The solution follows a Domain-Driven Design (DDD) inspired layered architecture to ensure separation of concerns:

- **AnywareTaskManagement.Domain**: Contains the core business entities (`AppUser`, `TaskItem`), enums, and domain-specific exceptions.
- **AnywareTaskManagement.Application**: Contains business logic (`AuthService`, `TaskService`, `UserService`), DTOs, and interfaces.
- **AnywareTaskManagement.Infrastructure**: Implements data access (EF Core with PostgreSQL), caching (Redis), authentication (JWT), and background processing (`BackgroundService`).
- **AnywareTaskManagement.API**: The presentation layer, containing controllers, global exception handling middleware, and Swagger configuration.

## Features Implemented

1. **User Module**: Registration, login (JWT), and profile retrieval. Passwords hashed with BCrypt.
2. **Admin User Management**: Admin endpoints to list, create, and soft-delete users.
3. **Task Module**: CRUD operations for tasks, restricted to the logged-in user.
4. **Caching**: Redis is used to cache the "Get Task by ID" endpoint. Cache is invalidated upon task update.
5. **Background Processing**: An in-process `BackgroundService` and `ConcurrentQueue` simulate processing a task upon creation.
6. **Business Logic**:
   - Tasks are sorted by priority (High -> Low) then by creation date.
   - Prevent creating duplicate tasks with the same title on the same day for the same user.
7. **Database Seeding**: Automatically seeds a default admin user on startup.
8. **Global Exception Handling**: Returns RFC 7807 Problem Details for all errors.
9. **Docker Support**: `docker-compose` included for easy setup of PostgreSQL, Redis, and the API.

## Seeded Admin Credentials

Upon first startup, the system automatically seeds an admin user if one doesn't exist:
- **Email**: `admin@anyware.com`
- **Password**: `Admin@123`

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Docker Desktop (optional, for running dependencies via docker-compose)
- PostgreSQL (if running locally without Docker)
- Redis (if running locally without Docker)

## Setup and Run Instructions

### Option 1: Using Docker Compose (Recommended)

1. Open a terminal in the root directory (where `docker-compose.yml` is located).
2. Run the following command:
   ```bash
   docker-compose up --build
   ```
3. The API will be available at `http://localhost:8080`.
4. Swagger UI can be accessed at `http://localhost:8080/index.html`.

### Option 2: Running Locally (Manual Setup)

1. Ensure PostgreSQL and Redis are running locally on their default ports.
2. Update the `ConnectionStrings` in `src/AnywareTaskManagement.API/appsettings.json` or `appsettings.Development.json` if your local credentials differ.
3. Open a terminal in the root directory.
4. Restore dependencies and build the project:
   ```bash
   dotnet build
   ```
5. Run the API project:
   ```bash
   dotnet run --project src/AnywareTaskManagement.API
   ```
6. The database migrations and admin seeding will apply automatically on startup.
7. Swagger UI can be accessed at `http://localhost:5000/index.html` (or whatever port .NET assigns).

## Assumptions Made

- **Soft Delete**: Implemented a soft delete (`IsDeleted` flag) for users instead of a hard delete, as this is a common best practice in enterprise applications.
- **Background Processing**: Used an in-process `ConcurrentQueue` and a `BackgroundService` to meet the requirement without relying on external message brokers (like RabbitMQ) to keep the project easy to run and review.
- **Redis Caching**: The "Get Task by ID" cache has a TTL of 5 minutes and is actively invalidated if the task's status is updated.
- **Task Status/Priority**: Used enums for `TaskItemStatus` (Pending, InProgress, Done) and `TaskPriority` (Low, Medium, High).

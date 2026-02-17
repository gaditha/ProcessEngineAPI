# Process Engine API

Process Engine API built with .NET Core 8, MongoDB, and CQRS pattern.

## 🚀 Features

- ✅ Create, Read, Update, Delete Projects
- ✅ CQRS Pattern implementation with MediatR
- ✅ MongoDB integration
- ✅ RESTful API
- ✅ Swagger documentation

## 🛠️ Technologies

- .NET Core 8.0
- MongoDB
- MediatR (CQRS)
- Swagger/OpenAPI

## 📋 Prerequisites

- .NET SDK 8.0 or higher
- MongoDB (running locally or remote)

## ⚙️ Installation

1. Clone the repository:
```bash
git clone https://github.com/gaditha/ProcessEngineAPI.git
cd ProcessEngineAPI/ProcessEngine
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

4. Open Swagger UI:
```
http://localhost:5200/swagger
```

## 📚 API Endpoints

### Projects

- `POST /api/projects` - Create a new project
- `GET /api/projects` - Get all projects
- `GET /api/projects/{id}` - Get project by ID
- `PUT /api/projects/{id}` - Update a project
- `DELETE /api/projects/{id}` - Delete a project

## 🏗️ Project Structure
```
ProcessEngine/
├── Commands/          # CQRS Commands (Write operations)
├── Queries/           # CQRS Queries (Read operations)
├── Handlers/          # Command and Query handlers
├── Models/            # Data models
├── DTOs/              # Data Transfer Objects (response formatting)
├── Database/          # MongoDB configuration
├── Program.cs        # API Controllers
└── DESIGN.md         # Architecture documentation
```

## 📖 Design Decisions

See [DESIGN.md](DESIGN.md) for detailed architecture decisions, including:
- CQRS implementation
- MongoDB collection structure
- Concurrency handling approach

## 📄 License

This project was created as a technical assessment.
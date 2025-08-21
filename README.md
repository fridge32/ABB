# MiniML - Predictive Quality Control

## Technology Stack

### Frontend
- **Angular 20** with standalone components
- **TypeScript** for type safety
- **Modern CSS** with responsive design
- **Angular Signals** for reactive state management

### Backend
- **ASP.NET Core 8** Web API
- **C#** with modern language features
- **CsvHelper** for robust CSV parsing
- **Swagger/OpenAPI** for API documentation
- **Dependency Injection** for clean architecture
- **Structured Logging** with Serilog

## Prerequisites

### For Frontend (Angular)
- **Node.js** 18+ and npm
- **Angular CLI** 20+

### For Backend (ASP.NET Core)
- **.NET 8 SDK**
- **Visual Studio 2022** or **VS Code** with C# extension

## Installation & Setup

### 1. Frontend Setup

```bash
# Navigate to project root
cd abb

# Install dependencies
npm install

# Start development server
npm start
```

The Angular app will be available at: `http://localhost:4200`

### 2. Backend Setup

```bash
# Navigate to API project
cd MiniML.API

# Restore packages
dotnet restore

# Build the project
dotnet build

# Run the API
dotnet run
```

The ASP.NET Core API will be available at: `http://localhost:5000`

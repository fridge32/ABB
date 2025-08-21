# MiniML - Predictive Quality Control

A comprehensive web application for predictive quality control using machine learning, built with Angular 20 frontend and ASP.NET Core 8 backend.

## Features

### Screen 1: Upload Dataset
- **Drag & Drop Interface**: Upload CSV files with intuitive drag-and-drop functionality
- **File Validation**: Validates CSV format and file size (unlimited)
- **Schema Validation**: Ensures CSV contains required "Response" column
- **Synthetic Timestamp Generation**: Automatically adds timestamps if not present
- **Metadata Extraction**: Calculates and displays:
  - Total number of records
  - Number of columns
  - Pass rate (% of rows with Response = 1)
  - Date range (earliest to latest timestamp)
- **Real-time Processing**: Shows loading states and error handling
- **Memory Optimization**: Streaming processing for large files (4GB+ support)
- **Step Navigation**: 4-step workflow (Upload Dataset → Date Ranges → Model Training → Simulation)

### Screen 2: Date Ranges
- **Date Range Selection**: Three period cards for Training, Testing, and Simulation periods
- **Date Validation**: Backend validation for sequential, non-overlapping date ranges
- **Visual Feedback**: Success/error messages with appropriate icons
- **Period Summaries**: Display of days and date ranges for each period
- **Interactive Chart**: Chart.js visualization showing data distribution across months
- **State Management**: Local storage for persisting validated date ranges
- **Navigation**: Seamless transition to next step after validation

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

## Project Structure

```
├── src/                          # Angular Frontend
│   ├── app/
│   │   ├── upload/              # Screen 1: Upload Dataset
│   │   │   ├── upload.component.ts
│   │   │   ├── upload.component.html
│   │   │   └── upload.component.scss
│   │   ├── date-ranges/         # Screen 2: Date Ranges
│   │   │   ├── date-ranges.component.ts
│   │   │   ├── date-ranges.component.html
│   │   │   ├── date-ranges.component.scss
│   │   │   └── date-ranges.service.ts
│   │   ├── app.ts               # Main component with routing
│   │   ├── app.html             # Router outlet
│   │   ├── app.css              # Global styles
│   │   ├── app.config.ts        # App configuration
│   │   └── app.routes.ts        # Routing configuration
│   ├── index.html               # Entry point
│   └── main.ts                  # Bootstrap
├── MiniML.API/                   # ASP.NET Core Backend
│   ├── Controllers/
│   │   ├── UploadController.cs  # File upload API endpoints
│   │   └── DateRangeController.cs # Date range validation endpoints
│   ├── Models/
│   │   ├── FileMetadata.cs      # File upload data models
│   │   └── DateRangeModels.cs   # Date range validation models
│   ├── Services/
│   │   ├── ICsvProcessingService.cs
│   │   ├── CsvProcessingService.cs
│   │   ├── IDateRangeValidationService.cs
│   │   └── DateRangeValidationService.cs
│   ├── Program.cs               # Application startup
│   ├── appsettings.json         # Configuration
│   └── MiniML.API.csproj        # Project file
└── README.md                    # This file
```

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

### 3. API Documentation

Once the backend is running, you can access:
- **Swagger UI**: `http://localhost:5000`
- **Health Check**: `http://localhost:5000/health`
- **API Endpoints**: `http://localhost:5000/api/upload/*`

## API Endpoints

### POST /api/upload/dataset
Upload and process a CSV file for quality control analysis.

**Request:**
- Content-Type: `multipart/form-data`
- Body: CSV file

**Response:**
```json
{
  "success": true,
  "metadata": {
    "name": "dataset.csv",
    "size": "1.2 KB",
    "records": 14704,
    "columns": 5,
    "passRate": "70%",
    "dateRange": "2021-01-01 to 2021-12-31",
    "downloadUrl": "/api/download-original/dataset.csv"
  }
}
```

### GET /api/upload/download-original/{filename}
Download the original uploaded file (placeholder implementation).

### POST /api/date-range/validate-ranges
Validate date ranges for training, testing, and simulation periods.

**Request:**
```json
{
  "trainingPeriod": {
    "startDate": "2021-01-01",
    "endDate": "2021-08-31"
  },
  "testingPeriod": {
    "startDate": "2021-09-01",
    "endDate": "2021-10-31"
  },
  "simulationPeriod": {
    "startDate": "2021-11-01",
    "endDate": "2021-12-31"
  }
}
```

**Response:**
```json
{
  "isValid": true,
  "message": "Date ranges validated successfully!",
  "summary": {
    "training": {
      "records": 242000,
      "days": 242,
      "range": "2021-01-01 to 2021-08-31"
    },
    "testing": {
      "records": 60000,
      "days": 60,
      "range": "2021-09-01 to 2021-10-31"
    },
    "simulation": {
      "records": 60000,
      "days": 60,
      "range": "2021-11-01 to 2021-12-31"
    }
  },
  "chartData": {
    "labels": ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
    "datasets": [
      {
        "label": "Training",
        "data": [31000, 28000, 31000, 30000, 31000, 30000, 31000, 31000, 0, 0, 0, 0],
        "backgroundColor": "rgba(76, 175, 80, 0.8)",
        "borderColor": "rgba(76, 175, 80, 1)",
        "borderWidth": 1
      },
      {
        "label": "Testing",
        "data": [0, 0, 0, 0, 0, 0, 0, 0, 30000, 30000, 0, 0],
        "backgroundColor": "rgba(255, 152, 0, 0.8)",
        "borderColor": "rgba(255, 152, 0, 1)",
        "borderWidth": 1
      },
      {
        "label": "Simulation",
        "data": [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 30000, 31000],
        "backgroundColor": "rgba(33, 150, 243, 0.8)",
        "borderColor": "rgba(33, 150, 243, 1)",
        "borderWidth": 1
      }
    ]
  }
}
```

### GET /health
Health check endpoint for monitoring.

## Usage

1. **Start both servers** (frontend and backend)
2. **Open the application** at `http://localhost:4200`
3. **Upload a CSV file** using drag-and-drop or file picker
4. **View the extracted metadata** in the information cards
5. **Proceed to the next step** using the "Next" button

## CSV Requirements

Your CSV file must contain:
- **Header row** with column names
- **Response column** (case-insensitive, can be named "Response", "Target", or "Label")
- **Data rows** with Response values of 0 or 1
- **Optional timestamp column** (will generate synthetic timestamps if missing)

Example CSV format:
```csv
Feature1,Feature2,Feature3,Response,Timestamp
1.2,3.4,5.6,1,2021-01-01T00:00:00
2.3,4.5,6.7,0,2021-01-01T00:01:00
```

## Development

### Frontend Development
- Uses Angular 20 with standalone components
- Reactive state management with signals
- Modern CSS with responsive design
- TypeScript for type safety

### Backend Development
- Clean architecture with dependency injection
- Service layer for business logic
- Comprehensive error handling and logging
- CORS configured for development
- Swagger documentation

## Error Handling

The application provides comprehensive error handling:
- **File validation errors** (type, size, format)
- **CSV parsing errors** (malformed data, missing headers)
- **Schema validation errors** (missing Response column)
- **Network errors** (API connectivity issues)
- **User-friendly error messages** displayed in the UI

## Configuration

### Frontend Configuration
- API endpoint: `http://localhost:5000`
- File size limit: 50MB
- Supported formats: CSV only

### Backend Configuration
- Port: 5000 (HTTP) / 7000 (HTTPS)
- File size limit: 50MB
- CORS: Configured for development
- Logging: Console and Debug output

## Next Steps

This implementation covers **Screen 1: Upload Dataset** with all required functionality:
- ✅ File upload with drag-and-drop
- ✅ CSV validation and parsing
- ✅ Synthetic timestamp generation
- ✅ Metadata extraction and display
- ✅ Error handling and user feedback
- ✅ Step navigation
- ✅ Backend API integration

Future screens to implement:
- **Screen 2: Date Ranges** - Configure training/test date splits
- **Screen 3: Model Training** - Train ML models on the dataset
- **Screen 4: Simulation** - Run predictions and quality control analysis

## Troubleshooting

### Common Issues

1. **CORS Errors**: Ensure the backend is running on `http://localhost:5000`
2. **File Upload Fails**: Check file size (max 50MB) and format (CSV only)
3. **API Not Found**: Verify the backend is running and accessible
4. **CSV Parsing Errors**: Ensure your CSV has proper headers and Response column

### Logs

- **Frontend**: Check browser console for errors
- **Backend**: Check console output for detailed logs
- **API**: Use Swagger UI for testing endpoints

## License

This project is part of the MiniML Predictive Quality Control system for ABB.

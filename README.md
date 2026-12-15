
# Student API - Logging with Serilog

An ASP.NET Core Web API demonstrating structured logging using Serilog.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- Serilog
- Postman
- Visual Studio Code

## Features

- Retrieve student details using student ID.
- Log successful operations using Information level.
- Log missing student records using Warning level.
- Capture unexpected exceptions using Error level.
- Display logs in the console.
- Store logs in daily rolling files.
- Automatically log incoming HTTP requests.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students/1 | Retrieve student |
| GET | /api/students/99 | Test missing student |
| GET | /api/students/test-error | Test error logging |

## Logging Levels

1. Information - Successful student retrieval.
2. Warning - Student record not found.
3. Error - Unexpected exception.

## Log Storage

Log files are generated inside the `logs` folder.

## Run the Application

dotnet run

## Testing

Use Postman to test the API endpoints and verify the console and file logs.

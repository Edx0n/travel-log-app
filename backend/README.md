# Travel Log API

![badge0](https://img.shields.io/badge/.NET-8-512bd4?logo=dotnet&logoColor=white)
![badge1](https://img.shields.io/badge/ASP.NET_Core-8-512bd4?logo=dotnet&logoColor=white)
![badge2](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)

## Overview
Travel Log API provides a robust backend for managing trip journals, including destinations, expenses, and travel dates.

## Tech Stack
- .NET 8
- ASP.NET Core Web API
- In-memory data store

## Getting Started
1. Ensure .NET 8 SDK is installed.
2. Run `dotnet restore`.
3. Run `dotnet run`.
4. Access Swagger UI at `http://localhost:5000/swagger`.

## API Reference
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | /api/trips | List all trips |
| GET | /api/trips/{id} | Get trip details |
| POST | /api/trips | Create a new trip |
| PUT | /api/trips/{id} | Update a trip |
| DELETE | /api/trips/{id} | Delete a trip |
| GET | /api/trips/analytics | Get expense summary |
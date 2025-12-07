README.md — Commission Calculator (Avalpha Technologies Assessment)
Overview
This project implements a full-stack commission calculator for Avalpha Technologies.

It allows users to input:
    Local sales count
    Foreign sales count
    Average sale amount
and returns:
    Avalpha Technologies commission
    Competitor commission
    Local, foreign, and total amounts

The goal is to demonstrate clean architecture, testability, production-ready code, and React ↔ .NET API integration.

_______________________________________________________________________________________________________________________________________
Tech Stack
    Backend (API)
    .NET 7 / ASP.NET Core
    MVC Controller
    Dependency Injection
    xUnit for unit testing
    Swagger (OpenAPI)

Frontend
    React
    Vite (or CRA depending on template)
    TypeScript
    Axios/Fetch
    React Testing Library + Vitest/Jest

________________________________________________________________________________________________________________________________________

Folder Structure Backend 
/Controllers
    CommissionController.cs

/Models
    CommissionCalculationRequest.cs
    CommissionCalculationResponse.cs
    CommissionBreakdown.cs

/Services
    ICommissionService.cs
    CommissionService.cs

/Validators
    CommissionRequestValidator.cs

Program.cs
README.md

____________________________________________________________________________________________

This structure separates:

API layer
Business logic
DTOs
Validation
Unit tests

__________________________________________________________________________________________

Running the Backend

dotnet restore
dotnet run

https://localhost:<PORT>/swagger

____________________________________________________________________________________________

API Documentation

POST /api/commission/calculate

Request Body : 
{
  "localSalesCount": 10,
  "foreignSalesCount": 10,
  "averageSaleAmount": 100
}


Example Successful Response :

{
  "localSalesCount": 10,
  "foreignSalesCount": 10,
  "averageSaleAmount": 100,
  "avalphaCommission": {
    "local": 200,
    "foreign": 350,
    "total": 550
  },
  "competitorCommission": {
    "local": 20,
    "foreign": 75.5,
    "total": 95.5
  }
}


Validation Rules:
| Field               | Rule                        | Reason                          |
| ------------------- | --------------------------- | ------------------------------- |
| `LocalSalesCount`   | Must be ≥ 0                 | Negative sales not allowed      |
| `ForeignSalesCount` | Must be ≥ 0                 | Negative sales not allowed      |
| `AverageSaleAmount` | Must be ≥ 0 and ≤ 1,000,000 | Avoid invalid or extreme inputs |


If validation fails, API returns:
{
  "error": "Message explaining the issue"
}

Commission Calculation Logic
Avalpha Technologies

    Local rate: 20%
    Foreign rate: 35%

Formula:
    local = 0.20 × localSalesCount × avgSaleAmount  
    foreign = 0.35 × foreignSalesCount × avgSaleAmount  
    total = local + foreign

Competitor

    Local rate: 2%
    Foreign rate: 7.55%

Formuls :
local = 0.02 × localSalesCount × avgSaleAmount  
foreign = 0.0755 × foreignSalesCount × avgSaleAmount  
total = local + foreign

Business logic is encapsulated inside:
Services/CommissionService.cs


_______________________________________________________________________________

Running Tests

Restore test project
    dotnet restore

Run tests
    dotnet test

Unit tests cover:

    Correct commission calculation
    Edge cases
    Decimal precision

__________________________________________________________________________________

Design Decisions

Controller remained thin
    Only validates input & returns responses.

Business logic extracted to CommissionService
    Ensures testability & separation of concerns.

DTOs created for input/output
    Prevents over-posting and keeps response stable.

Validation separated
    Clean reusable validator.

Strong typing everywhere
    Better contract integrity between frontend and backend.

Swagger enabled
    Makes testing easier for interviewer.
________________________________________________________________
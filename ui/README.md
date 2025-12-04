How to Run
Backend (.NET API)
cd api
dotnet restore
dotnet build
dotnet run


API URL: https://localhost:44358/

Swagger: https://localhost:44358/swagger

Frontend (React)
cd ui
npm install
npm start


Browser URL: http://localhost:3000

How to Test
Backend (xUnit)
cd api
dotnet test


Tests:

Correct commission calculation

Negative input validation

Extremely large input validation

Frontend (Jest + React Testing Library)
cd ui
npm test


Tests:

Form input validation

API call success/failure

Results rendering

Loading state



Design Decisions & Trade-offs

Layered Architecture

Controller: HTTP requests & validation

Service: Business logic

Models/DTOs: Separate API contract from internal logic

Dependency Injection

ICommissionService injected into the controller for testability & loose coupling

Validation

Backend enforces:

Non-negative numbers

Maximum limits for large inputs

Returns 400 Bad Request with messages

Frontend-Backend Separation

React handles UI, loading state, validation alerts

Backend handles strict calculation & validation

Commission Rates

Hardcoded rates for simplicity (configurable in the future)

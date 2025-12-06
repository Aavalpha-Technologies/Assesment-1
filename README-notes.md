# Commission Calculator — Implementation Notes

## Overview
This document describes the implementation of the Commission Calculator application for Avalpha Technologies. The solution includes a complete backend API (.NET C#) and frontend UI (React) with comprehensive testing.

---

## Implementation Summary

### ✅ What Was Completed

1. **Backend Commission Calculation Logic** ✓
   - Implemented `CommissionCalculatorService` with accurate calculation logic
   - Service calculates both Avalpha Technologies and Competitor commissions
   - Proper separation of concerns using dependency injection

2. **API Controller with Validation** ✓
   - `CommisionController` validates all inputs before processing
   - Handles negative values, maximum bounds, and null requests
   - Returns appropriate HTTP status codes (200 OK, 400 Bad Request)

3. **CORS Configuration** ✓
   - Enabled CORS in `Program.cs` to allow React frontend communication
   - Development-friendly policy allowing all origins

4. **Frontend API Integration** ✓
   - React App now calls actual backend API via fetch
   - Proper error handling and loading states
   - Real-time validation feedback to users

5. **Input Validation** ✓
   - **Backend**: Validates at API level
     - Sales counts must be non-negative and ≤ 1,000,000
     - Average sale amount must be non-negative and ≤ £1,000,000
   - **Frontend**: Validates at UI level with error messages

6. **Comprehensive Testing** ✓
   - **Backend**: 17+ xUnit tests covering:
     - Valid calculations with business logic
     - Edge cases (zero values, large numbers, decimals)
     - Input validation scenarios
     - Controller behavior with mocked service
   - **Frontend**: 20+ React Testing Library tests covering:
     - Component rendering
     - User interactions
     - Form submission
     - Error handling
     - Loading states
     - Results display


---

## Technical Architecture

### Backend Structure
```
api/
├── Program.cs                 (DI configuration, CORS setup)
├── Controllers/
│   └── CommisionController.cs (API endpoint, DTOs, validation)
└── Services/
    └── CommissionCalculatorService.cs (Business logic, interfaces)
```

### Frontend Structure
```
ui/
└── src/
    ├── App.js          (Main component with API integration)
    ├── App.css         (Styling including error messages)
    ├── App.test.js     (Comprehensive test suite)
    └── ...
```

### Test Structure
```
api.tests/
├── CommissionCalculatorServiceTests.cs  (Business logic tests)
└── CommisionControllerTests.cs          (API validation tests)
```

---

## Business Logic Implementation

### Commission Rates
- **Avalpha Technologies**: Local 20%, Foreign 35%
- **Competitor**: Local 2%, Foreign 7.55%

### Calculation Formula
```
Avalpha Commission = (LocalSalesCount × AverageSaleAmount × 0.20) 
                   + (ForeignSalesCount × AverageSaleAmount × 0.35)

Competitor Commission = (LocalSalesCount × AverageSaleAmount × 0.02) 
                      + (ForeignSalesCount × AverageSaleAmount × 0.0755)
```


---

## How to Run

### Prerequisites
- .NET 8.0 SDK
- Node.js 16+
- npm or yarn

### Backend Setup
```bash
cd api
dotnet restore
dotnet build

# Run the API
dotnet run
# API will be available at https://localhost:5000

# Run tests
cd ../api.tests
dotnet test
```

### Frontend Setup
```bash
cd ui
npm install

# Run the app in development mode
npm start
# App will open at http://localhost:3000

# Run tests
npm test


```


---

## API Endpoints

### POST /commision
Calculates commission amounts for given sales data.

**Request**:
```json
{
  "localSalesCount": 10,
  "foreignSalesCount": 10,
  "averageSaleAmount": 100
}
```

**Response (200 OK)**:
```json
{
  "avalphaTechnologiesCommissionAmount": 550.00,
  "competitorCommissionAmount": 95.50
}
```

**Response (400 Bad Request)**:
```json
{
  "error": "Sales counts must be non-negative"
}
```

---


---

## Key Design Decisions

### 1. Service Layer Pattern
- Created `ICommissionCalculatorService` interface for testability
- Separates calculation logic from controller logic
- Allows easy mocking in unit tests
- Improves code reusability

### 2. Dependency Injection
- Service registered as `Scoped` in DI container
- Each request gets fresh service instance
- Production-best-practice approach

### 3. Decimal Type for Money
- Used `decimal` instead of `double` for financial calculations
- Prevents floating-point precision errors
- Industry standard for monetary values

### 4. Validation at Multiple Layers
- **Backend**: API validates all inputs
- **Frontend**: UI provides immediate feedback
- **Database**: Would add constraints if persistence was needed

### 5. Error Handling Strategy
- Backend: Returns structured error responses with descriptive messages
- Frontend: Displays user-friendly error messages
- Network errors: Detected and communicated to user

### 6. Testing Strategy
- **Unit Tests**: Focus on business logic (CommissionCalculatorService)
- **Integration Tests**: Test controller with mocked service
- **UI Tests**: Test React components with React Testing Library
- **100% Coverage Target**: All critical paths tested


---



---



---

## Commands Reference

### Backend
```bash
# Build
dotnet build

# Run
dotnet run

# Test
dotnet test

```

### Frontend
```bash
# Install dependencies
npm install

# Start development server
npm start

# Run tests
npm test

# Build production
npm run build

# Run specific test file
npm test App.test.js
```

---


---


```

---



---





---

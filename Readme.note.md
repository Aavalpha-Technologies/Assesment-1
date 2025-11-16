# Commission Calculator – Notes & Design Overview

## 1. Project Summary
This solution implements a simple Commission Calculator consisting of:
- **ASP.NET Core Web API (C#)** for all calculation logic.
- **React frontend** for user input and results display.
- **xUnit test project** for API correctness and validation.

The goal was to produce clean, understandable, and production-ready code with basic test coverage.

---

## 2. Architecture & Design Decisions

### **2.1 Separation of Concerns**
- API logic is kept inside a dedicated controller (`CommissionController`).
- Request/response DTOs were created to avoid binding domain logic directly to the controller.
- A separate test project was used (`CommissionCalculator.Tests`) to respect best practices.

### **2.2 Calculation Rules**
- Commission rates and limits are defined as **constants** in one place for transparency and future changes.
- Rounding behaviour uses `Math.Round(…, 2)` to standardize output and prevent floating-point inconsistencies.

### **2.3 Validation Strategy**
- Input validation is performed at the controller level.
- Clear error messages are returned via `BadRequest`.
- The logic ensures:
  - Sales counts ≥ 0
  - Sales counts ≤ 1,000,000
  - Average sale amount > 0 and ≤ 10,000,000

This prevents misuse and enforces domain boundaries.

---

## 3. Testing Notes

### **3.1 Test Coverage**
The test project includes:
- Valid request test
- Negative values validation tests
- Value limit enforcement tests
- Tests for null or invalid request body

### **3.2 Trade-offs**
- No integration tests or test server spin-up (kept scope small).
- Only key business rule cases covered due to time constraints.

This keeps tests lightweight but still meaningful.

---

## 4. CORS & Local Development Decisions
- CORS configured to allow `http://localhost:3000` (React dev server).
- Only `AllowAnyHeader` + `AllowAnyMethod` were enabled (sufficient for local development).
- `AllowCredentials()` kept enabled in case authenticated calls are added later.

In a production environment, CORS should be much more restrictive.

---

## 5. Folder Structure


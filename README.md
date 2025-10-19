# 🧮 Commission Calculator — Technical Assessment

> Finish and ship a production-quality Commission Calculator for **Avalpha Technologies**.  
> The API and React app are scaffolded; the controller exists but the logic & wiring are incomplete **by design**.

---

## 🚀 What you’ll build

- Connect **frontend (React)** ↔ **backend (C#/.NET)**  
- Implement commission calculations in the C# controller  
- Deliver clean, production-ready code (tests, structure, readability)

⏱ **Timebox:** up to **4 hours max**. Be pragmatic. Prioritize correctness, clarity, and the essentials.

---

## 🔀 Before you start (Fork + Setup)

1. **Fork** this repository into your own GitHub account.  
2. **Clone** your fork locally.  
3. Work in a feature branch, e.g. `feat/commission-impl`.  
4. When done, push to your fork and open a **Pull Request** back to your fork’s `main`.  
   - Add a short **README-notes.md** describing decisions, trade-offs, and anything unfinished.  
5. Share your fork/PR link with us.

> ✅ We want to see how you think, structure, and ****. Small, meaningful commits > one giant commit.

---

## 🧠 Business Rules

At **Avalpha Technologies**:
- **Local Sales Commission:** **20%**
- **Foreign Sales Commission:** **35%**

Competitors pay:
- **Local:** **2%**
- **Foreign:** **7.55%**

**Inputs:**
- `localSalesCount` (number)  
- `foreignSalesCount` (number)  
- `averageSaleAmount` (currency/number)  

**Output (example):**

Local Sales count: 10
Foreign Sales count: 10
Average Sales Amount: £100

Avalpha Commission:

Local = 20% * 10 * 100 = £200

Foreign = 35% * 10 * 100 = £350

Total = £550

Competitor Commission:

Local = 2% * 10 * 100 = £20

Foreign = 7.55% * 10 * 100 = £75.5

Total = £95.5

## 🧩 Your Tasks (Checklist)

- [ ] Wire up the **React frontend** to call the backend API  
- [ ] Implement calculation logic 
- [ ] Validate inputs (numbers ≥ 0, sensible upper bounds)  
- [ ] Return a typed, well-structured response (DTO)  
- [ ] Display results in the UI with clear labels and currency formatting  
- [ ] Handle errors gracefully (backend & UI)  
- [ ] Provide basic **docs**: how to run, how to test, decisions  
- [ ] Keep commits small and messages clear  

---

## 🧱 Tech Stack

- **Frontend:** React (Vite/CRA), TypeScript preferred (if scaffolded), Fetch/Axios OK  
- **Backend:** .NET (C#), minimal API or MVC controller  
- **Tests:** xUnit/NUnit + React Testing Library / Vitest/Jest  




# Project Details to Run
```markdown
# 🧮 Commission Calculator - Avalpha Technologies

Production-ready commission calculator with .NET Web API backend and React frontend.

## 📋 Table of Contents

- [Quick Start](#quick-start)
- [Backend API](#backend-api)
- [Frontend](#frontend)
- [Testing](#testing)
- [Project Structure](#project-structure)
- [Approach](#approach)
- [Tech Stack](#tech-stack)

---

## 🚀 Quick Start

### Backend
```
cd api
dotnet run
```
**Swagger UI:** `https://localhost:5001/swagger` or `http://localhost:5000/swagger`

### Frontend
```
cd ui/my-app
npm install
npm start
```
**Opens at:** `http://localhost:3000`

---

## 🔧 Backend API

### Run API
```
cd api
dotnet run
```

### Test in Swagger

1. Open Swagger UI at `https://localhost:5001/swagger`
2. Click **POST /Commision** → **Try it out**
3. Paste this request body:

```
{
  "localSalesCount": 10,
  "foreignSalesCount": 10,
  "averageSaleAmount": 100
}
```

4. Click **Execute**

**Expected Response:**
```
{
  "avalphaLocal": 200,
  "avalphaForeign": 350,
  "avalphaTotal": 550,
  "competitorLocal": 20,
  "competitorForeign": 75.5,
  "competitorTotal": 95.5
}
```

### Run Backend Tests
```
cd api/CommissionCalculator.Tests
dotnet test
```

✅ **Expected:** All tests pass

---

## 💻 Frontend

### Update API URL

Open `ui/my-app/src/App.js` and find line ~28:

```
const response = await fetch('https://localhost:5001/Commision', {
```

**Update the URL** to match your API port (check API console output).

### Run Frontend
cd ui
npm install
npm start

Press **`a`** to run all tests.

✅ **Expected:** All tests pass

---

## 🧪 Testing

### Backend (xUnit)
- **Location:** `api/CommissionCalculator.Tests/CommissionTests.cs`
- **Framework:** xUnit
- **Coverage:** Commission calculation logic, validation, edge cases

### Frontend (Jest + React Testing Library)
- **Location:** `ui/my-app/src/App.test.js`
- **Framework:** Jest + React Testing Library
- **Coverage:** Component rendering, API integration, error handling


---

## 🎯 Approach

**Backend Architecture:**  
Clean separation using Models (DTOs) → Services (business logic with commission rates) → Controllers (API endpoints) with dependency injection for testability.

**Frontend Architecture:**  
Component-based React with controlled form inputs, async API calls via fetch, error handling with user feedback, and state management for loading/results/errors.

---

## 🛠️ Tech Stack

### Backend
- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- xUnit

### Frontend
- React 18
- Jest
- React Testing Library

### Testing
- Backend: xUnit + .NET Test SDK
- Frontend: Jest + React Testing Library

---

## 🧮 Business Rules

**Avalpha Technologies Commission:**
- Local Sales: 20%
- Foreign Sales: 35%

**Competitor Commission:**
- Local Sales: 2%
- Foreign Sales: 7.55%

**Formula:**  
`Commission = (SalesCount × AverageSaleAmount × Rate)`

---

## ✅ End-to-End Test

1. **Start API:** `cd api && dotnet run`
2. **Start React:** `cd ui/my-app && npm start`
3. **Test in Browser:**
   - Enter: Local=10, Foreign=10, Amount=100
   - Click "Calculate Commission"
   - Verify: Avalpha £550.00, Competitor £95.50 ✅

---

## 📝 Assessment Completion

✅ Commission calculation logic implemented  
✅ API backend with proper structure  
✅ React frontend with form validation  
✅ API ↔ Frontend integration  
✅ Error handling (network, validation)  
✅ Unit tests (Backend + Frontend)  
✅ Swagger API documentation  
✅ Clean code with proper separation  

---

## 📄 License

This project was created as part of the Avalpha Technologies technical assessment.

---

## 👤 Author

**Yogesh**  
Assessment Submission - October 2025
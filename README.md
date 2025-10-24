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

- Docs
- Avalpha Technologies Commission Calculator Project Overview

A web-based commission calculator that computes Avalpha Technologies and competitor commissions based on local and foreign sales. Built with:

Backend: .NET 8 Minimal API

Frontend: React

Communication: REST API (JSON)

Features

Input validation (non-negative numbers, reasonable upper bounds)

Typed API response (DTO) for predictable data

Graceful error handling on both backend and frontend

Responsive React UI with real-time results

Prerequisites

.NET 8 SDK

Node.js & npm

Modern browser (Chrome, Edge, Firefox)

How to Run
Backend

Open terminal in backend folder (e.g., D:\Pune\Yash_Assesment\api)

Restore packages:

dotnet restore


Build the project:

dotnet build


Run the backend:

dotnet run


Default ports:

HTTP: http://localhost:5111

HTTPS: https://localhost:5000

⚠️ If using HTTPS, trust the dev certificate:

dotnet dev-certs https --trust

Frontend

Open terminal in React frontend folder

Install dependencies:

npm install


Run development server:

npm start


Frontend will run on http://localhost:3000 by default.

How to Test
Backend API

Use Postman, curl, or browser dev tools to test endpoint:

POST http://localhost:5000/api/commission
Body (JSON):

{
  "localSalesCount": 10,
  "foreignSalesCount": 5,
  "averageSaleAmount": 1000
}


Expected Response:

{
  "avalphaTotal": 2750,
  "competitorTotal": 152.75
}


Validation tests:

Negative numbers → should return 400 Bad Request

Extremely high numbers → 400 Bad Request with message

Frontend

Fill the form in React UI

Click Calculate Commission

Results will show Avalpha and competitor totals, along with the advantage

Errors and invalid inputs are displayed in the UI

Design Decisions

Typed DTOs

CommissionInput for request

CommissionResultDto for response

Provides consistency and type safety

Input Validation

Numbers ≥ 0

Sensible upper bounds (e.g., max 10,000 sales, £1,000,000 sale amount)

Prevents unrealistic calculations

Error Handling

Backend: 400 for validation errors, 500 for unexpected errors

Frontend: displays error messages and prevents crashes

CORS Configuration

Allows frontend (http://localhost:3000) to access backend during development

Minimal API Approach

Lightweight and fast for this small calculation service

Easy to extend if more endpoints are added

Frontend UX

Loading indicators during calculation

Advantage calculation displayed only when Avalpha > Competitor

Responsive layout and input validation

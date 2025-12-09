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


_______________________________Vikas Singh___________________________________________

✅ README – What Works, What Didn’t, and What Could Be Improved
🚀 How to Run the Project
Backend (API)

Open the solution in Visual Studio.

Set AvalphaTechnologies.CommissionCalculator.csproj as the startup project.

Run the application → It will start at:
https://localhost:5000

Frontend (React + Vite)

Navigate to the UI folder.

Run:
npm install
npm run start

The UI will run at:
https://localhost:3000


API & UI Communication : 
As long as API runs on port 5000, the React app (3000) will successfully send requests and display results.
If you wish to change backend port → Update it in launchSettings.json.

💡 What I Have Successfully Implemented
Backend
✔ Built a clean, scalable API using SOLID principles
✔ Proper separation of concerns: Controller → Service → Repository → Database
✔ No over-engineering; followed a production-style folder structure
✔ Implemented professional error handling & validations
✔ Added a full XUnit test project and executed test cases
✔ Wrote reusable services that can scale for new requirements

Frontend
✔ Created a modular React application with separate components
✔ Implemented form validation and dynamic result binding
✔ Connected frontend to API with clean service functions
✔ Basic UI state management
✔ Utilized Vite for fast dev environment and clean project setup

⛔ What I Could Not Complete (Due to Time Constraints)
Frontend
Could not write additional unit test cases using Vitest & React Testing Library
Could not modularize CSS:
Ideally each component should have its own .css / module
Could not implement advanced UX enhancements

Backend
Did not add authentication/authorization (JWT/Auth Middleware)
Did not implement centralized daily email-based error reporting
Could not implement reflection-based automatic service registration
(Instead, services were manually registered in Program.cs)

What I Could Have Done Better (Future Improvements)
Frontend Improvements
🔹 Use React Query for API state management & caching
🔹 Write complete test coverage using Vitest/Jest + RTL
🔹 Create fully reusable and atomic UI components
🔹 Implement global error boundary & toast notifications
🔹 Add CSS modules or Tailwind for better UI structure
🔹 Add dark/light theme toggle
🔹 Improve accessibility and form usability (ARIA attributes)


Backend Improvements
🔹 Implement JWT authentication & role-based access
🔹 Add Serilog or NLog with rolling daily logs + email alerts
🔹 Use FluentValidation instead of manual validation
🔹 Add Swagger request/response examples
🔹 Implement reflection-based dependency scanning:
Auto-register all services without manually editing Program.cs
🔹 Add caching (MemoryCache / Redis) for computed results
🔹 Write more integration tests using WebApplicationFactory
🔹 Add global exception middleware with structured API responses




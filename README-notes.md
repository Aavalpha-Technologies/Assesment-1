🧮 Avalpha Technologies — Commission Calculator

A full-stack web app to calculate and compare commissions between Avalpha Technologies and a competitor, based on local and foreign sales.

⚙️ Tech Stack

Frontend: React (Create React App), HTML, CSS, JavaScript

Backend: ASP.NET Core (.NET 8, C#)

Communication: REST API (JSON)

🚀 Setup Instructions
1️⃣ Backend (API)
cd api
dotnet restore
dotnet run


API URL:

https://localhost:5000/Commision

http://localhost:5111/Commision

Test with sample input:

curl -X POST "https://localhost:5000/Commision" ^
-H "Content-Type: application/json" ^
-d "{\"LocalSalesCount\":10,\"ForeignSalesCount\":10,\"AverageSaleAmount\":100}" -k


Expected Response:

{
  "avalphaTechnologiesCommissionAmount": 550.00,
  "competitorCommissionAmount": 95.50
}

2️⃣ Frontend (React UI)
cd ui
npm install
npm start


App URL:
http://localhost:3000

Enter sales details in the form to calculate commissions.

🧠 Business Rules
Type	Avalpha Rate	Competitor Rate
Local Sales	20%	2%
Foreign Sales	35%	7.55%
Formula
Total = (Rate * SalesCount * AverageSaleAmount)

✅ Features

React form connected to .NET API

Validates inputs (≥ 0, within upper limits)

Calculates and returns structured JSON (DTO)

Displays formatted results and Avalpha’s advantage

Handles backend and UI errors gracefully

CORS configured for http://localhost:3000

📄 Validation

If invalid inputs are provided, API returns:

{
  "errors": ["LocalSalesCount must be >= 0."]
}

🧱 Run Summary

Backend: dotnet run → API runs on port 5000

Frontend: npm start → UI runs on port 3000

Calculate: Enter values → get Avalpha vs Competitor commissions instantly

👨‍💻 Author

Parag Satav
Full Stack .NET Developer
📧 paragsatav25@gmail.com

🔗 LinkedIn
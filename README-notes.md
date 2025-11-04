# 🧾 README Notes — Avalpha Technologies Commission Calculator

## 🧠 Implementation Summary
- The backend is built with **ASP.NET Core 8 Web API** using a controller-based approach.
- Commission calculation logic is implemented inside the `CommissionController.cs` file.
- Used DTO classes (`CommissionRequest` and `CommissionResponse`) to handle input/output in a clean and structured way.
- Added an **xUnit test project** to verify that the commission calculation logic works correctly.
- The frontend is developed with **React (Create React App)** and uses **Axios** to communicate with the backend API.

---

## ⚙️ How to Run the Project

### Backend
1. Open a terminal in the backend folder.
2. Run the following commands:
   ```bash
   dotnet build
   dotnet run

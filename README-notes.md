
---

# README-notes.md

## Decisions Made

1. **Backend**

   * Created `CommissionService` to encapsulate commission calculation logic.
   * Used constants for Avalpha and Competitor commission rates.
   * Input validation ensures sales counts ≥ 0 and average sale > 0.
   * Controller returns a typed DTO (`CommissionCalculationResponse`) for clean API responses.
   * Followed best practice: dependency injection for service and logger.

2. **Frontend**

   * React functional component with `useState` for form and results state.
   * Axios used to call backend API.
   * Form input validation ensures values ≥ 0 before submission.
   * Display errors from API using a dedicated error message element (or can be enhanced to use a toaster).
   * Commission results displayed with currency formatting.

---

## Trade-offs

* Rates are **hardcoded** in the backend for simplicity; in production, these could come from a configuration or database.
* Frontend validation is **basic**; no advanced validation library used.
* Toast notifications were optional; implemented basic inline error display for assessment speed.
* Frontend tests are minimal; backend has unit tests for service and controller.
* Styling is functional, not fully polished or responsive (assessment focus is functionality).

---

## Unfinished / Next Steps

* Add **frontend toast notifications** for API errors.
* Improve **UI responsiveness and styling**.
* Implement **more comprehensive frontend unit tests**.
* Extend backend to handle **additional business rules** if required.
* Add **end-to-end tests** connecting frontend and backend.

---


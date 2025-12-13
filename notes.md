# Implementation & Setup Notes

## Implementation Details

### Backend (.NET)
* **Logic Migration:** The core commission calculation logic has been moved from the frontend to the backend.
* **MediatR Pattern:** The backend logic is implemented using `MediatR` to handle requests (Commands/Queries), promoting a clean separation of concerns.
* **Validation:** Abstract validators have been added for models to ensure input data integrity. Validator messages were also updated.
* **CORS:** A CORS (Cross-Origin Resource Sharing) policy was configured to allow the frontend to communicate with the backend API successfully.
* **Testing:** .NET unit tests were added to verify the backend logic and fix bugs.

### Frontend
* **API Integration:** The frontend was refactored to remove local calculation logic and instead make HTTP API calls to the backend to get the commission data.
* **Error Handling:** Implemented handling for API errors to provide feedback to the user if the calculation fails.
* **Testing:** Added UI tests to verify the integration and frontend behavior.

## Setup Instructions

Since the calculation logic is now server-side, both the backend and frontend must be running for the application to function correctly.

1.  **Backend Setup:**
    * Navigate to the backend project directory.
    * Restore dependencies: `dotnet restore`
    * Run the application: `dotnet run`
    * *Note:* The PR mentions adding a **default port for local dev**, so ensure the API is running on the expected port (check `launchSettings.json` if issues arise).

2.  **Frontend Setup:**
    * Navigate to the frontend project directory.
    * Install dependencies: `npm install` (or `yarn install`)
    * Start the development server: `npm start` (or `yarn start`)
    * Ensure the frontend API configuration points to the running backend URL/port.

3.  **Running Tests:**
    * **Backend:** Run `dotnet test` to execute the newly added backend tests.
    * **Frontend:** Run the frontend test script (e.g., `npm test`) to execute the UI tests.

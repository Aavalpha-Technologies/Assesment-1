import { useState } from "react";
import "./App.css";
import logo from "./logo.png";
import CalculatorForm from "./components/CalculatorForm";
import Results from "./components/Results";
import { calculateCommission } from "./services/commissionApi";

function App() {
  const [error, setError] = useState("");
  const [results, setResults] = useState({
  avalphaTechnologiesCommissionAmount: 0,
  competitorCommissionAmount: 0
});

  const handleCalculation = async (formData) => {
    setError("");
    try {
      const response = await calculateCommission({
        localSalesCount: Number(formData.localSalesCount),
        foreignSalesCount: Number(formData.foreignSalesCount),
        averageSaleAmount: Number(formData.averageSaleAmount)
      });
      setResults(response);
    } catch (err) {
      setResults(null);
      setError(err.message);
    }
  };

  return (
    <div className="App">
      <header className="App-header">
        <div className="logo-container">
          <img src={logo} className="App-logo" alt="Avalpha Technologies Logo" />
          <h1 className="company-title">Avalpha Technologies</h1>
          <h2 className="app-subtitle">Commission Calculator</h2>
        </div>
      </header>

      <main className="main-content">
          {error && <div className="error-message">{error}</div>}

        <div className="calculator-container">
          <CalculatorForm onCalculate={handleCalculation} />
          <Results data={results} />
        </div>
      </main>

      <footer className="App-footer">
        © 2025 Avalpha Technologies
      </footer>
    </div>
  );
}

export default App;

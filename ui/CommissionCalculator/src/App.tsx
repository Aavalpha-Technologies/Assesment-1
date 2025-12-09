// src/App.jsx
import { useState } from "react";
import SalesForm from "./components/form/SalesForm.jsx";
import ResultsSummary from "./components/Results/ResultsSummary.jsx";
import { calculateCommission } from "./services/commissionApi.js";
import logo from "./logo.png";
import "./App.css";

export default function App() {
  const [results, setResults] = useState({
    avalpha: 0,
    competitor: 0,
  });

  const [isLoading, setIsLoading] = useState(false);

  interface SalesFormData {
    localSalesCount: number;
    foreignSalesCount: number;
    averageSaleAmount: number;
  }

  async function handleCalculate(formData: SalesFormData) {
    setIsLoading(true);
    try {
      const payload = {
        localSalesCount: Number(formData.localSalesCount),
        foreignSalesCount: Number(formData.foreignSalesCount),
        averageSaleAmount: Number(formData.averageSaleAmount),
      };

      const data = await calculateCommission(payload);

      setResults({
        avalpha: data.avalphaCommission.total,
        competitor: data.competitorCommission.total,
      });
    } catch (error) {
      console.error(error);
      setIsLoading(false);
    }
  }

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
        <div className="calculator-layout">

          <SalesForm onCalculate={handleCalculate} isLoading={isLoading} />

          <ResultsSummary
            avalpha={results.avalpha}
            competitor={results.competitor}
          />

        </div>
      </main>

      <footer className="App-footer">
        <p>&copy; 2025 Avalpha Technologies. All rights reserved.</p>
      </footer>
    </div>
  );
}

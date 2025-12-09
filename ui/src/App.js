import './App.css';
import logo from './logo.png';
import { useState } from 'react';

import SalesForm from './Components/Form/SalesForm';
import ResultsSummary from './Components/Results/ResultsSummary';
import { fetchCommission } from './services/commissionApi';

function App() {
  const [results, setResults] = useState({
    avalphaTechnologiesCommission: 0,
    competitorCommission: 0
  });
  const [isLoading, setIsLoading] = useState(false);

  const handleFormSubmit = async (formData) => {
    setIsLoading(true);
    try {
      const commissionResults = await fetchCommission(formData);
      setResults(commissionResults);
    } catch (error) {
      alert('Something went wrong while fetching data from backend. See console for details.');
    } finally {
      setIsLoading(false);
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
        <div className="calculator-container">
          <div className="form-section">
            <h3>Sales Information</h3>
            <SalesForm onSubmit={handleFormSubmit} isLoading={isLoading} />
          </div>

          <ResultsSummary results={results} />
        </div>
      </main>

      <footer className="App-footer">
        <p>&copy; 2025 Avalpha Technologies. All rights reserved.</p>
      </footer>
    </div>
  );
}

export default App;

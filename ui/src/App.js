import logo from './logo.png';
import './App.css';
import { useState } from 'react';

function App() {
  const [formData, setFormData] = useState({
    localSalesCount: 0,
    foreignSalesCount: 0,
    averageSaleAmount: 0
  });

  const [results, setResults] = useState(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const formatter = new Intl.NumberFormat('en-GB', {
    style: 'currency',
    currency: 'GBP'
  });

  const handleInputChange = (e) => {
    const { name, value } = e.target;

    setFormData(prev => ({
      ...prev,
      [name]: Number(value)
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    // Basic frontend validation
    if (
      formData.localSalesCount < 0 ||
      formData.foreignSalesCount < 0 ||
      formData.averageSaleAmount < 0
    ) {
      setError('All values must be non-negative.');
      setIsLoading(false);
      return;
    }

    try {
      const response = await fetch('/api/commission/calculate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(formData)
      });

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || 'Failed to calculate commission');
      }

      const data = await response.json();
      setResults(data);
    } catch (err) {
      setError(err.message || 'Something went wrong');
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

            <form onSubmit={handleSubmit} className="calculator-form">
              <div className="form-group">
                <label>Local Sales Count</label>
                <input
                  type="number"
                  name="localSalesCount"
                  value={formData.localSalesCount}
                  onChange={handleInputChange}
                  min="0"
                  required
                />
              </div>

              <div className="form-group">
                <label>Foreign Sales Count</label>
                <input
                  type="number"
                  name="foreignSalesCount"
                  value={formData.foreignSalesCount}
                  onChange={handleInputChange}
                  min="0"
                  required
                />
              </div>

              <div className="form-group">
                <label>Average Sale Amount (£)</label>
                <input
                  type="number"
                  step="0.01"
                  name="averageSaleAmount"
                  value={formData.averageSaleAmount}
                  onChange={handleInputChange}
                  min="0"
                  required
                />
              </div>

              <button
                type="submit"
                className={`calculate-btn ${isLoading ? 'loading' : ''}`}
                disabled={isLoading}
              >
                {isLoading ? 'Calculating...' : 'Calculate Commission'}
              </button>
            </form>

            {error && <p className="error-text">{error}</p>}
          </div>

          {results && (
            <div className="results-section">
              <h3>Commission Results</h3>

              <div className="results-grid">
                <div className="result-card avalpha-card">
                  <h4>Avalpha Technologies</h4>
                  <div className="result-amount">
                    {formatter.format(results.avalpha.total)}
                  </div>
                </div>

                <div className="result-card competitor-card">
                  <h4>Competitor</h4>
                  <div className="result-amount">
                    {formatter.format(results.competitor.total)}
                  </div>
                </div>
              </div>

              <div className="advantage-indicator">
                <p className="advantage-text">
                  Avalpha Technologies advantage:
                  <strong>
                    {' '}
                    {formatter.format(
                      results.avalpha.total - results.competitor.total
                    )}
                  </strong>
                </p>
              </div>
            </div>
          )}
        </div>
      </main>

      <footer className="App-footer">
        <p>&copy; 2025 Avalpha Technologies. All rights reserved.</p>
      </footer>
    </div>
  );
}

export default App;

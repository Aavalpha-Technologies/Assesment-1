import logo from './logo.png';
import './App.css';
import { useState } from 'react';
import apiService from './services/apiService';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

function App() {
  const [formData, setFormData] = useState({
    localSalesCount: '',
    foreignSalesCount: '',
    averageSaleAmount: ''
  });

  const [results, setResults] = useState({
    avalphaTechnologiesCommission: 0,
    competitorCommission: 0
  });

  const [isLoading, setIsLoading] = useState(false);

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value
    }));
  };

  const isValidForm = () => {
    const { localSalesCount, foreignSalesCount, averageSaleAmount } = formData;

    if (!localSalesCount || !foreignSalesCount || !averageSaleAmount) {
      toast.warning('Please fill in all fields.');
      return false;
    }

    if (
      Number(localSalesCount) <= 0 ||
      Number(foreignSalesCount) <= 0 ||
      Number(averageSaleAmount) <= 0
    ) {
      toast.error('All values must be greater than zero.');
      return false;
    }

    return true;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!isValidForm()) return;

    setIsLoading(true);
    setResults({ avalphaTechnologiesCommission: 0, competitorCommission: 0 });

    try {
      const body = {
        localSalesCount: Number(formData.localSalesCount),
        foreignSalesCount: Number(formData.foreignSalesCount),
        averageSaleAmount: Number(formData.averageSaleAmount)
      };

      const response = await apiService.post('/Commission', body);

      if (response?.data) {
        setResults({
          avalphaTechnologiesCommission: response.data.avalphaTechnologiesCommissionAmount ?? 0,
          competitorCommission: response.data.competitorCommissionAmount ?? 0
        });

        toast.success('Commission calculated successfully!');
      } else {
        toast.error('No data received from server.');
      }
    } catch (err) {
      console.error('API Error:', err);
      toast.error(err.response?.data || 'Something went wrong. Please try again later.');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="App">
      <ToastContainer position="top-right" autoClose={3000} />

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
                <label htmlFor="localSalesCount">Local Sales Count</label>
                <input
                  type="number"
                  id="localSalesCount"
                  name="localSalesCount"
                  value={formData.localSalesCount}
                  onChange={handleInputChange}
                  placeholder="Enter number of local sales"
                  min="1"
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="foreignSalesCount">Foreign Sales Count</label>
                <input
                  type="number"
                  id="foreignSalesCount"
                  name="foreignSalesCount"
                  value={formData.foreignSalesCount}
                  onChange={handleInputChange}
                  placeholder="Enter number of foreign sales"
                  min="1"
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="averageSaleAmount">Average Sale Amount (£)</label>
                <input
                  type="number"
                  step="0.01"
                  id="averageSaleAmount"
                  name="averageSaleAmount"
                  value={formData.averageSaleAmount}
                  onChange={handleInputChange}
                  placeholder="Enter average sale amount"
                  min="0.01"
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
          </div>

          <div className="results-section">
            <h3>Commission Results</h3>
            <div className="results-grid">
              <div className="result-card avalpha-card">
                <div className="result-header">
                  <h4>Avalpha Technologies</h4>
                  <span className="commission-rates">Local: 5% | Foreign: 7%</span>
                </div>
                <div className="result-amount">
                  £{results.avalphaTechnologiesCommission.toFixed(2)}
                </div>
              </div>

              <div className="result-card competitor-card">
                <div className="result-header">
                  <h4>Competitor</h4>
                  <span className="commission-rates">Local: 6% | Foreign: 8%</span>
                </div>
                <div className="result-amount">
                  £{results.competitorCommission.toFixed(2)}
                </div>
              </div>
            </div>

            {results.avalphaTechnologiesCommission > 0 && (
              <div className="advantage-indicator">
                <p className="advantage-text">
                  Avalpha Technologies advantage:
                  <strong>
                    {' '}
                    £
                    {(
                      results.avalphaTechnologiesCommission -
                      results.competitorCommission
                    ).toFixed(2)}
                  </strong>
                </p>
              </div>
            )}
          </div>
        </div>
      </main>

      <footer className="App-footer">
        <p>&copy; 2025 Avalpha Technologies. All rights reserved.</p>
      </footer>
    </div>
  );
}

export default App;

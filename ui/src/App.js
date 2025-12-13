import logo from './logo.png';
import './App.css';
import { useState } from 'react';
import { calculate } from './apis/commission';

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
  const [errors, setErrors] = useState({});
  const [apiError, setApiError] = useState('');

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    if (value < 0) {
      setErrors(prev => ({ ...prev, [name]: 'Value cannot be negative' }));
      return;
    }
    setErrors(prev => ({ ...prev, [name]: null }));
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setIsLoading(true);
    
    try {
      const data = await calculate(formData);
      if (!data.avalphaTechnologiesCommissionAmount || !data.competitorCommissionAmount) {
        setApiError('Invalid response format from server');
        return;
      }
      setApiError('');
      setResults({
        avalphaTechnologiesCommission: data.avalphaTechnologiesCommissionAmount,
        competitorCommission: data.competitorCommissionAmount
      });
    } catch (error) {
      setApiError('API call failed');
      console.error('API call failed:', error);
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
                <label htmlFor="localSalesCount">Local Sales Count</label>
                <input 
                  type="number" 
                  id="localSalesCount"
                  name="localSalesCount"
                  value={formData.localSalesCount}
                  min={0}
                  onChange={handleInputChange}
                  placeholder="Enter number of local sales"
                  required
                />
                {errors.localSalesCount && <span style={{color: 'red', fontSize: '12px'}}>{errors.localSalesCount}</span>}
              </div>

              <div className="form-group">
                <label htmlFor="foreignSalesCount">Foreign Sales Count</label>
                <input 
                  type="number" 
                  id="foreignSalesCount"
                  name="foreignSalesCount"
                  min={0}
                  value={formData.foreignSalesCount}
                  onChange={handleInputChange}
                  placeholder="Enter number of foreign sales"
                  required
                />
                {errors.foreignSalesCount && <span style={{color: 'red', fontSize: '12px'}}>{errors.foreignSalesCount}</span>}
              </div>
              
              <div className="form-group">
                <label htmlFor="averageSaleAmount">Average Sale Amount (£)</label>
                <input 
                  type="number" 
                  step="0.01"
                  id="averageSaleAmount"
                  name="averageSaleAmount"
                  min={0}
                  value={formData.averageSaleAmount}
                  onChange={handleInputChange}
                  placeholder="Enter average sale amount"
                  required
                />
                {errors.averageSaleAmount && <span style={{color: 'red', fontSize: '12px'}}>{errors.averageSaleAmount}</span>}
              </div>

              <button 
                type="submit" 
                className={`calculate-btn ${isLoading ? 'loading' : ''}`}
                disabled={isLoading}
              >
                {isLoading ? 'Calculating...' : 'Calculate Commission'}
              </button>
              {apiError && <div style={{color: 'red', marginTop: '10px'}}>{apiError}</div>}
            </form>
          </div>

          <div className="results-section">
            <h3>Commission Results</h3>
            <div className="results-grid">
              <div className="result-card avalpha-card">
                <div className="result-header">
                  <h4>Avalpha Technologies</h4>
                  <span className="commission-rates">Local: 20% | Foreign: 35%</span>
                </div>
                <div className="result-amount">
                  £{results.avalphaTechnologiesCommission}
                </div>
              </div>
              
              <div className="result-card competitor-card">
                <div className="result-header">
                  <h4>Competitor</h4>
                  <span className="commission-rates">Local: 2% | Foreign: 7.55%</span>
                </div>
                <div className="result-amount">
                  £{results.competitorCommission}
                </div>
              </div>
            </div>
            
            {results.avalphaTechnologiesCommission > 0 && (
              <div className="advantage-indicator">
                <p className="advantage-text">
                  Avalpha Technologies advantage: 
                  <strong> £{(results.avalphaTechnologiesCommission - results.competitorCommission).toFixed(2)}</strong>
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

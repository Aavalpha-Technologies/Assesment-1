import { useState } from 'react';
import './App.css';

function App() {
  const [localSalesCount, setLocalSalesCount] = useState('');
  const [foreignSalesCount, setForeignSalesCount] = useState('');
  const [averageSaleAmount, setAverageSaleAmount] = useState('');
  const [avalphaCommission, setAvalphaCommission] = useState({ local: 0, foreign: 0, total: 0 });
  const [competitorCommission, setCompetitorCommission] = useState({ local: 0, foreign: 0, total: 0 });

  const calculate = async (event) => {
    event.preventDefault(); // prevent page reload

    const payload = {
      localSalesCount: Number(localSalesCount),
      foreignSalesCount: Number(foreignSalesCount),
      averageSaleAmount: Number(averageSaleAmount)
    };

    try {
      const response = await fetch('https://localhost:44358/api/Commission/calculate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Accept': 'application/json'
        },
        body: JSON.stringify(payload)
      });

      if (!response.ok) {
        throw new Error('Network response was not ok');
      }

      const data = await response.json();

      // Update state with response
      setAvalphaCommission(data.avalphaCommission);
      setCompetitorCommission(data.competitorCommission);
    } catch (error) {
      console.error('Error calling API:', error);
    }
  };

  return (
    <div className="App">
      <header className="App-header">
        <form onSubmit={calculate}>
          <label htmlFor="localSalesCount">Local Sales Count</label>
          <input
            id="localSalesCount"
            value={localSalesCount}
            onChange={(e) => setLocalSalesCount(e.target.value)}
          /><br />

          <label htmlFor="foreignSalesCount">Foreign Sales Count</label>
          <input
            id="foreignSalesCount"
            value={foreignSalesCount}
            onChange={(e) => setForeignSalesCount(e.target.value)}
          /><br />

          <label htmlFor="averageSaleAmount">Average Sale Amount</label>
          <input
            id="averageSaleAmount"
            value={averageSaleAmount}
            onChange={(e) => setAverageSaleAmount(e.target.value)}
          /><br />

          <button type="submit">Calculate</button>
        </form>
      </header>

      <div>
        <h3>Results</h3>
        <p>Total Avalpha Technologies commission: {avalphaCommission.total}</p>
        <p> - Local: {avalphaCommission.local}, Foreign: {avalphaCommission.foreign}</p>

        <p>Total Competitor commission: {competitorCommission.total}</p>
        <p> - Local: {competitorCommission.local}, Foreign: {competitorCommission.foreign}</p>
      </div>
    </div>
  );
}

export default App;

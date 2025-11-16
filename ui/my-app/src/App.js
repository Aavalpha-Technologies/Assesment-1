import logo from './logo.svg';
import './App.css';

import { useState } from 'react';

function App() {
  const [avalphaTotal, setAvalphaTotal] = useState(0);
  const [competitorTotal, setCompetitorTotal] = useState(0);

  // CORRECT BACKEND URL
  const API_URL = "http://localhost:5000/api/Commission/calculate";

  async function calculate(e) {
    e.preventDefault();
    console.log("calculatefun")
    const form = e.target;
    const localSales = Number(form.localSalesCount.value);
    const foreignSales = Number(form.foreignSalesCount.value);
    const averageSale = Number(form.averageSaleAmount.value);
    console.log(localSales);

    if (localSales < 0 || foreignSales < 0 || averageSale <= 0) {
      alert("Please enter valid values.");
      return;
    }

    try {
      const response = await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          localSalesCount: localSales,
          foreignSalesCount: foreignSales,
          averageSaleAmount: averageSale
        })
      });

      if (!response.ok) {
        alert("Server error");
        return;
      }

      const data = await response.json();

      setAvalphaTotal(data.avalphaTechnologiesCommissionAmount);
      setCompetitorTotal(data.competitorCommissionAmount);

    } catch (err) {
      console.error(err);
      alert("API not reachable!");
    }
  }

  return (
    <div className="App">
      <h2>Commission Calculator</h2>

      <form onSubmit={() => {
        console.log("TEST");
         calculate()
      }}>
        <label>Local Sales Count</label>
        <input name="localSalesCount" />

        <label>Foreign Sales Count</label>
        <input name="foreignSalesCount" />

        <label>Average Sale Amount</label>
        <input name="averageSaleAmount" />

        <button type="submit">Calculate</button>
      </form>

      <div>
        <h3>Results</h3>
        <p>Avalpha Commission: {avalphaTotal}</p>
        <p>Competitor Commission: {competitorTotal}</p>
      </div>
    </div>
  );
}

export default App;

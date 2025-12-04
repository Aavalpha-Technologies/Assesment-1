function Results({ data }) {
  const avalpha = data?.avalphaTechnologiesCommissionAmount || 0;
  const competitor = data?.competitorCommissionAmount || 0;

  return (
    <div className="results-section">
      <h3>Commission Results</h3>

      <div className="results-grid">
        <div className="result-card avalpha-card">
          <div className="result-header">
            <h4>Avalpha Technologies</h4>
          </div>
          <div className="result-amount">£{avalpha.toFixed(2)}</div>
        </div>

        <div className="result-card competitor-card">
          <div className="result-header">
            <h4>Competitor</h4>
          </div>
          <div className="result-amount">£{competitor.toFixed(2)}</div>
        </div>
      </div>

      <div className="advantage-indicator">
        <p>
          Avalpha Advantage:{" "}
          <strong>£{(avalpha - competitor).toFixed(2)}</strong>
        </p>
      </div>
    </div>
  );
}

export default Results;

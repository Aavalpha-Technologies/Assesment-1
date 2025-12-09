import React from 'react';
import ResultsCard from './ResultsCard';

const ResultsSummary = ({ results }) => {
  const { avalphaTechnologiesCommission, competitorCommission } = results;

  const advantage = (Number(avalphaTechnologiesCommission) - Number(competitorCommission)).toFixed(2);

  return (
    <div className="results-section">
      <h3>Commission Results</h3>

      <div className="results-grid">
        <ResultsCard
          title="Avalpha Technologies"
          localRate="20%"
          foreignRate="35%"
          amount={avalphaTechnologiesCommission}
          cardClass="avalpha-card"
        />

        <ResultsCard
          title="Competitor"
          localRate="2%"
          foreignRate="7.55%"
          amount={competitorCommission}
          cardClass="competitor-card"
        />
      </div>

      {Number(avalphaTechnologiesCommission) > 0 && (
        <div className="advantage-indicator">
          <p className="advantage-text">
            Avalpha Technologies advantage:
            <strong> £{advantage}</strong>
          </p>
        </div>
      )}
    </div>
  );
};

export default ResultsSummary;

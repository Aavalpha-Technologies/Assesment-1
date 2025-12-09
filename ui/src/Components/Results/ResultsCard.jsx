import React from 'react';

const ResultsCard = ({ title, localRate, foreignRate, amount, cardClass }) => {
  return (
    <div className={`result-card ${cardClass}`}>
      <div className="result-header">
        <h4>{title}</h4>
        <span className="commission-rates">
          Local: {localRate} | Foreign: {foreignRate}
        </span>
      </div>
      <div className="result-amount">
        £{amount}
      </div>
    </div>
  );
};

export default ResultsCard;

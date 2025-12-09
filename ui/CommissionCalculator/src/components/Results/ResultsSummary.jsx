import ResultsCard from "./ResultsCard";
import { formatCurrency } from "../../utils/currency";
import "./Results.css";

export default function ResultsSummary({ avalpha, competitor }) {
  const showAdvantage = avalpha > 0;

  return (
    <div className="results-wrapper">
      <h3>Commission Results</h3>

      <div className="results-grid">
        <ResultsCard
          title="Avalpha Technologies"
          rates="Local: 20% | Foreign: 35%"
          total={avalpha}
        />

        <ResultsCard
          title="Competitor"
          rates="Local: 2% | Foreign: 7.55%"
          total={competitor}
        />
      </div>

      {showAdvantage && (
        <div className="advantage-box">
          Avalpha Advantage:
          <strong> {formatCurrency(avalpha - competitor)}</strong>
        </div>
      )}
    </div>
  );
}

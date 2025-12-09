import { formatCurrency } from "../../utils/currency";
import "./Results.css";

export default function ResultsCard({ title, rates, total }) {
  return (
    <div className="result-card">
      <div className="result-header">
        <h4>{title}</h4>
        <span className="commission-rates">{rates}</span>
      </div>

      <div className="result-amount">
        {formatCurrency(total)}
      </div>
    </div>
  );
}

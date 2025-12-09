import "./SalesForm.css";
import { useState } from "react";

const initialState = {
  localSalesCount: "",
  foreignSalesCount: "",
  averageSaleAmount: "",
};

export default function SalesForm({ onSubmit, isLoading }) {
  const [formData, setFormData] = useState(initialState);

  const handleChange = (e) => {
    const { name, value } = e.target;

    // Prevent negative numbers & invalid inputs
    if (Number(value) < 0) return;

    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();

    onSubmit({
      localSalesCount: Number(formData.localSalesCount),
      foreignSalesCount: Number(formData.foreignSalesCount),
      averageSaleAmount: Number(formData.averageSaleAmount),
    });
  };

  return (
    <form className="sales-form" onSubmit={handleSubmit}>
      <h3>Sales Information</h3>

      <div className="form-group">
        <label>Local Sales Count</label>
        <input
          type="number"
          name="localSalesCount"
          value={formData.localSalesCount}
          onChange={handleChange}
          placeholder="Enter number of local sales"
          required
        />
      </div>

      <div className="form-group">
        <label>Foreign Sales Count</label>
        <input
          type="number"
          name="foreignSalesCount"
          value={formData.foreignSalesCount}
          onChange={handleChange}
          placeholder="Enter number of foreign sales"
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
          onChange={handleChange}
          placeholder="Enter average sale amount"
          required
        />
      </div>

      <button type="submit" className="calculate-btn" disabled={isLoading}>
        {isLoading ? "Calculating..." : "Calculate Commission"}
      </button>
    </form>
  );
}

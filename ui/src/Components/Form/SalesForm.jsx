import { useState } from 'react';

const SalesForm = ({ onSubmit, isLoading }) => {
  const [formData, setFormData] = useState({
    localSalesCount: '',
    foreignSalesCount: '',
    averageSaleAmount: ''
  });

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    onSubmit({
      localSalesCount: Number(formData.localSalesCount),
      foreignSalesCount: Number(formData.foreignSalesCount),
      averageSaleAmount: Number(formData.averageSaleAmount)
    });
  };

  return (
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
  );
};

export default SalesForm;

import { useState } from "react";

function CalculatorForm({ onCalculate }) {
    const [formData, setFormData] = useState({
        localSalesCount: "",
        foreignSalesCount: "",
        averageSaleAmount: ""
    });

    const [isLoading, setIsLoading] = useState(false);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData((prev) => ({
            ...prev,
            [name]: value
        }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setIsLoading(true);

        await onCalculate(formData);
        setIsLoading(false);
    };

    return (
        <form className="calculator-form" onSubmit={handleSubmit}>
            <div className="results-section">
                <h3>Sales Information</h3>
            </div>

            <div className="form-group">
                <label>Local Sales Count</label>
                <input
                    type="number"
                    name="localSalesCount"
                    value={formData.localSalesCount}
                    onChange={handleChange}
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
                    required
                />
            </div>

            <button type="submit" className="calculate-btn" disabled={isLoading}>
                {isLoading ? "Calculating..." : "Calculate"}
            </button>
        </form>
    );
}

export default CalculatorForm;

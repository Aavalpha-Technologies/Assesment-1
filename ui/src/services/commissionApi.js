const API_BASE_URL = process.env.REACT_APP_API_BASE_URL;
export const fetchCommission = async ({ localSalesCount, foreignSalesCount, averageSaleAmount }) => {
  try {
    const response = await fetch(`${API_BASE_URL}/Commission`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json'
      },
      body: JSON.stringify({
        localSalesCount,
        foreignSalesCount,
        averageSaleAmount
      })
    });

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(`Failed to fetch commission data: ${errorText}`);
    }

    const data = await response.json();

    return {
      avalphaTechnologiesCommission: data.avalphaCommission.total.toFixed(2),
      competitorCommission: data.competitorCommission.total.toFixed(2)
    };
  } catch (error) {
    console.error('API error:', error);
    throw error;
  }
};

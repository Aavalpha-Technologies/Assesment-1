export const calculateCommission = async (formData) => {
  try {
    const response = await fetch("https://localhost:44358/Commision/calculate", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        LocalSalesCount: parseInt(formData.localSalesCount),
        ForeignSalesCount: parseInt(formData.foreignSalesCount),
        AverageSaleAmount: parseFloat(formData.averageSaleAmount)
      })
    });

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(errorText || "Failed to calculate commission");
    }

    const data = await response.json();
    return data;
  } catch (err) {
    throw err;
  }
};

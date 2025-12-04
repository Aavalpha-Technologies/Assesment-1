export const calculateCommission = async (payload) => {
  const response = await fetch("https://localhost:44358/Commission/calculate", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  });

  if (!response.ok) {
    const errorData = await response.json().catch(() => null);
    const errorMessage = errorData?.error || "API error";
    throw new Error(errorMessage);
  }

  return response.json();
};

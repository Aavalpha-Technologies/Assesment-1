// src/services/api.js

const BASE_URL = "https://localhost:5000/api";

export async function calculateCommission(payload) {
  try {
    const response = await fetch(`${BASE_URL}/Commission/calculate`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Accept: "application/json",
      },
      body: JSON.stringify(payload),
    });

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(
        `API Error (${response.status}): ${errorText || "Unknown error"}`
      );
    }

    return await response.json();
  } catch (err) {
    console.error("Commission API error:", err);
    throw err; // rethrow so UI can handle it
  }
}

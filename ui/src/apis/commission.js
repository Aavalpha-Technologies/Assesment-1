import client from './client';

export const calculate = async (data) => {
  const response = await client.post('/commission/calculate', data);
  return response.data;
};
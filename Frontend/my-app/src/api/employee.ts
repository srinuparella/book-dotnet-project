import axios from 'axios';

const API = axios.create({
  baseURL: 'https://localhost:5001/api',
});

API.interceptors.request.use(config => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export const getEmployees = () => API.get('/employees');
export const createEmployee = (employee: any) => API.post('/employees', employee);
export const updateEmployee = (id: number, employee: any) => API.put(`/employees/${id}`, employee);
export const deleteEmployee = (id: number) => API.delete(`/employees/${id}`);

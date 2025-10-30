import axios from 'axios';

const API = axios.create({
  baseURL: 'https://localhost:5001/api',
});

export const register = (data: { username: string; password: string }) =>
  API.post('/auth/register', data);

export const login = (data: { username: string; password: string }) =>
  API.post('/auth/login', data);

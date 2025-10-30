import React, { useState } from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Login from './Components/Login';
import EmployeeList from './Components/EmployeeList';
import Reports from './pages/Reports';

function App() {
  const [token, setToken] = useState(localStorage.getItem('token'));

  if (!token) return <Login onLogin={setToken} />;

  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<EmployeeList />} />
        <Route path="/reports" element={<Reports />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;


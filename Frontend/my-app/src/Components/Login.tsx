import React, { useState } from 'react';
import { login } from '../api/auth';

const Login = ({ onLogin }: { onLogin: (token: string) => void }) => {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');

  const submit = async () => {
    const res = await login({ username, password });
    const token = res.data.token;
    localStorage.setItem('token', token);
    onLogin(token);
  };

  return (
    <div>
      <input placeholder="Username" onChange={(e) => setUsername(e.target.value)} />
      <input placeholder="Password" type="password" onChange={(e) => setPassword(e.target.value)} />
      <button onClick={submit}>Login</button>
    </div>
  );
};

export default Login;

import React, { useEffect, useState } from 'react';
import { getEmployees, deleteEmployee } from '../api/employee';

const EmployeeList = () => {
  const [employees, setEmployees] = useState([]);

  const fetchData = async () => {
    const res = await getEmployees();
    setEmployees(res.data);
  };

  useEffect(() => {
    fetchData();
  }, []);

  return (
    <div>
      <h2>Employees</h2>
      <table>
        <thead>
          <tr><th>Name</th><th>Email</th><th>Action</th></tr>
        </thead>
        <tbody>
          {employees.map((e: any) => (
            <tr key={e.employeeId}>
              <td>{e.name}</td>
              <td>{e.email}</td>
              <td>
                <button onClick={() => deleteEmployee(e.employeeId).then(fetchData)}>Delete</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default EmployeeList;

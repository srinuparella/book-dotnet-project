const Reports = () => {
  const downloadFile = async (type: 'excel' | 'pdf') => {
    const res = await fetch(`https://localhost:5001/api/reports/employees/${type}`, {
      headers: {
        Authorization: `Bearer ${localStorage.getItem('token') || ''}`,
      },
    });
    const blob = await res.blob();
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `EmployeesReport.${type === 'pdf' ? 'pdf' : 'xlsx'}`;
    a.click();
  };

  return (
    <div>
      <h2>Download Reports</h2>
      <button onClick={() => downloadFile('pdf')}>Download PDF</button>
      <button onClick={() => downloadFile('excel')}>Download Excel</button>
    </div>
  );
};

export default Reports;

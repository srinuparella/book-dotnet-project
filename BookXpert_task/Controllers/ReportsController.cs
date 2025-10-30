using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection.Metadata;
using BookXpert_task.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Helpers;
//using BookXpert_task.Data;
using BookXpert_task.Report;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
//using Document = System.Reflection.Metadata.Document;

namespace BookXpert_task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Reports/employees/excel
        [HttpGet("employees/excel")]
        public async Task<IActionResult> GetEmployeesExcel()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .OrderBy(e => e.Name)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Employees");

            // Header row
            ws.Cell(1, 1).Value = "EmployeeId";
            ws.Cell(1, 2).Value = "Name";
            ws.Cell(1, 3).Value = "Email";
            ws.Cell(1, 4).Value = "Department";
            ws.Cell(1, 5).Value = "Salary";
            ws.Cell(1, 6).Value = "JoinDate";
            ws.Cell(1, 7).Value = "AttendanceDays";

            // Fill rows
            var row = 2;
            foreach (var e in employees)
            {
                ws.Cell(row, 1).Value = e.EmployeeId;
                ws.Cell(row, 2).Value = e.Name;
                ws.Cell(row, 3).Value = e.Email;
                ws.Cell(row, 4).Value = e.Department;
                ws.Cell(row, 5).Value = Convert.ToDouble(e.Salary);
                ws.Cell(row, 6).Value = e.JoinDate.ToString("yyyy-MM-dd");
                ws.Cell(row, 7).Value = e.AttendanceDays;
                row++;
            }

            // Auto-fit & styling
            ws.Columns().AdjustToContents();
            ws.RangeUsed().SetAutoFilter();

            // Summary sheet by Department
            var summary = workbook.Worksheets.Add("Department Summary");
            summary.Cell(1, 1).Value = "Department";
            summary.Cell(1, 2).Value = "EmployeeCount";
            summary.Cell(1, 3).Value = "AvgSalary";
            summary.Cell(1, 4).Value = "TotalAttendance";

            var deptGroups = employees
                .GroupBy(x => string.IsNullOrWhiteSpace(x.Department) ? "Unspecified" : x.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Any() ? g.Average(x => x.Salary) : 0,
                    TotalAttendance = g.Sum(x => x.AttendanceDays)
                })
                .OrderByDescending(d => d.Count)
                .ToList();

            row = 2;
            foreach (var d in deptGroups)
            {
                summary.Cell(row, 1).Value = d.Department;
                summary.Cell(row, 2).Value = d.Count;
                summary.Cell(row, 3).Value = Convert.ToDouble(Math.Round(d.AvgSalary, 2));
                summary.Cell(row, 4).Value = d.TotalAttendance;
                row++;
            }

            summary.Columns().AdjustToContents();

            // Stream to client
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            var fileName = $"Employees_Report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("employees/pdf")]
        public async Task<IActionResult> GetEmployeesPdf()
        {
            var employees = await _context.Employees.ToListAsync();

            var deptGroups = employees
                .GroupBy(x => string.IsNullOrWhiteSpace(x.Department) ? "Unspecified" : x.Department)
                .Select(g => new DepartmentSummary
                {
                    Department = g.Key,
                    EmployeeCount = g.Count(),
                    AvgSalary = (double)Math.Round(g.Average(x => x.Salary), 2),
                    TotalAttendance = g.Sum(x => x.AttendanceDays)
                }).ToList();

            var doc = new EmployeeReportDocument(employees, deptGroups);

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return File(ms.ToArray(), "application/pdf", $"Employees_Report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf");
        }


        private byte[] GeneratePdfBytes(List<BookXpert_task.Model.Employee> employees, List<DepartmentSummary> deptSummary)
        {
            // Ensure QuestPDF license (if required by version). If you see license warnings, set as appropriate.
            // QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text("Employee Directory Report")
                        .FontSize(16).Bold().AlignCenter();

                    page.Content()
                        .Column(col =>
                        {
                            col.Spacing(10);

                            // Summary block
                            col.Item().Text($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC").FontSize(9);

                            col.Item().Element(container =>
                            {
                                container.Row(r =>
                                {
                                    r.AutoItem().Column(c =>
                                    {
                                        c.Item().Text("Department Summary").Bold();
                                        c.Item().Table(tbl =>
                                        {
                                            tbl.ColumnsDefinition(columns =>
                                            {
                                                columns.RelativeColumn(3);
                                                columns.RelativeColumn(2);
                                                columns.RelativeColumn(2);
                                                columns.RelativeColumn(2);
                                            });

                                            // Header
                                            tbl.Header(header =>
                                            {
                                                header.Cell().Element(CellStyle).Text("Department");
                                                header.Cell().Element(CellStyle).Text("Employees");
                                                header.Cell().Element(CellStyle).Text("Avg Salary");
                                                header.Cell().Element(CellStyle).Text("Total Attendance");
                                            });

                                            // Rows
                                            foreach (var d in deptSummary)
                                            {
                                                tbl.Cell().Element(CellStyle).Text(d.Department);
                                                tbl.Cell().Element(CellStyle).AlignRight().Text(d.EmployeeCount.ToString());
                                                tbl.Cell().Element(CellStyle).AlignRight().Text(d.AvgSalary.ToString("F2"));
                                                tbl.Cell().Element(CellStyle).AlignRight().Text(d.TotalAttendance.ToString());
                                            }

                                            static IContainer CellStyle(IContainer c) => c.Padding(3).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                                        });
                                    });
                                });
                            });

                            col.Item().PageBreak();

                            // Employee table
                            col.Item().Text("Employee Directory").Bold();
                            col.Item().Table(tbl =>
                            {
                                tbl.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(40); // ID
                                    columns.RelativeColumn(3);  // Name
                                    columns.RelativeColumn(4);  // Email
                                    columns.RelativeColumn(2);  // Department
                                    columns.RelativeColumn(2);  // Salary
                                    columns.RelativeColumn(2);  // JoinDate
                                    columns.RelativeColumn(2);  // Attendance
                                });

                                // Header
                                tbl.Header(header =>
                                {
                                    header.Cell().Element(HeaderCell).Text("ID");
                                    header.Cell().Element(HeaderCell).Text("Name");
                                    header.Cell().Element(HeaderCell).Text("Email");
                                    header.Cell().Element(HeaderCell).Text("Department");
                                    header.Cell().Element(HeaderCell).Text("Salary");
                                    header.Cell().Element(HeaderCell).Text("Join Date");
                                    header.Cell().Element(HeaderCell).Text("Attendance");
                                });

                                // Rows
                                foreach (var e in employees)
                                {
                                    tbl.Cell().Element(CellStyle).Text(e.EmployeeId.ToString());
                                    tbl.Cell().Element(CellStyle).Text(e.Name);
                                    tbl.Cell().Element(CellStyle).Text(e.Email);
                                    tbl.Cell().Element(CellStyle).Text(string.IsNullOrEmpty(e.Department) ? "-" : e.Department);
                                    tbl.Cell().Element(CellStyle).AlignRight().Text(Convert.ToDouble(e.Salary).ToString("F2"));
                                    tbl.Cell().Element(CellStyle).Text(e.JoinDate.ToString("yyyy-MM-dd"));
                                    tbl.Cell().Element(CellStyle).AlignRight().Text(e.AttendanceDays.ToString());
                                }

                                static IContainer HeaderCell(IContainer c) => c.Padding(4).Background(Colors.Grey.Lighten3).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                                static IContainer CellStyle(IContainer c) => c.Padding(3).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                            });

                        });

                    page.Footer()
                          .AlignCenter()
                                   .Text(text =>
                                         {
                                      text.Span("Page ");
                                       text.CurrentPageNumber();
                                        text.Span(" / ");
                                        text.TotalPages();
                                   });

                });
            });

            using var ms = new MemoryStream();
            document.GeneratePdf(ms);
            return ms.ToArray();
        }

        private void CellStyle(IContainer container)
        {
            throw new NotImplementedException();
        }
    }
}

using BookXpert_task.Model;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BookXpert_task.Report
{
    public class EmployeeReportDocument : IDocument
    {
        private readonly List<Employee> _employees;
        private readonly List<DepartmentSummary> _deptSummary;

        public EmployeeReportDocument(List<Employee> employees, List<DepartmentSummary> deptGroups)
        {
            _employees = employees;
            _deptSummary = deptGroups;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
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

                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Text($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC").FontSize(9);

                    // Department Summary Table
                    col.Item().Text("Department Summary").Bold();
                    col.Item().Table(tbl =>
                    {
                        tbl.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        tbl.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Department");
                            header.Cell().Element(CellStyle).Text("Employees");
                            header.Cell().Element(CellStyle).Text("Avg Salary");
                            header.Cell().Element(CellStyle).Text("Total Attendance");
                        });

                        foreach (var d in _deptSummary)
                        {
                            tbl.Cell().Element(CellStyle).Text(d.Department);
                            tbl.Cell().Element(CellStyle).AlignRight().Text(d.EmployeeCount.ToString());
                            tbl.Cell().Element(CellStyle).AlignRight().Text(d.AvgSalary.ToString("F2"));
                            tbl.Cell().Element(CellStyle).AlignRight().Text(d.TotalAttendance.ToString());
                        }

                        static IContainer CellStyle(IContainer c) => c.Padding(3).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                    });

                    col.Item().PageBreak();

                    // Employee Table
                    col.Item().Text("Employee Directory").Bold();
                    col.Item().Table(tbl =>
                    {
                        tbl.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(40);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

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

                        foreach (var e in _employees)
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
        }
    }
}

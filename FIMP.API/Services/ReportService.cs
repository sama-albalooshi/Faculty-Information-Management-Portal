using ClosedXML.Excel;
using FIMP.API.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FIMP.API.Services
{
    public class ReportService
    {
        private static readonly string HeaderColor = "#1E4B3E";

        public byte[] GenerateFacultyPdf(string title, List<Faculty> faculties, Func<Faculty, string> getDepartment)
        {
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.Header().Text(title).FontSize(18).Bold();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Full Name").FontColor(Colors.White).Bold();
                            header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Department").FontColor(Colors.White).Bold();
                            header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Position").FontColor(Colors.White).Bold();
                        });

                        foreach (var f in faculties)
                        {
                            table.Cell().Border(1).Padding(5).Text(f.FullName);
                            table.Cell().Border(1).Padding(5).Text(getDepartment(f));
                            table.Cell().Border(1).Padding(5).Text(f.Position);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.Now.ToString("yyyy-MM-dd"));
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateFacultyExcel(string title, List<Faculty> faculties, Func<Faculty, string> getDepartment)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add(title);
            sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

            sheet.Cell(1, 1).Value = "Full Name";
            sheet.Cell(1, 2).Value = "Department";
            sheet.Cell(1, 3).Value = "Position";
            var headerRange = sheet.Range(1, 1, 1, 3);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            int row = 2;
            foreach (var f in faculties)
            {
                sheet.Cell(row, 1).Value = f.FullName;
                sheet.Cell(row, 2).Value = getDepartment(f);
                sheet.Cell(row, 3).Value = f.Position;
                sheet.Range(row, 1, row, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Range(row, 1, row, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                row++;
            }

            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateTeachingLoadPdf(List<(Faculty Faculty, List<Teaching> Teachings)> data)
        {
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.Header().Text("Teaching Load Report").FontSize(18).Bold();

                    page.Content().Column(column =>
                    {
                        foreach (var (faculty, teachings) in data)
                        {
                            column.Item().PaddingTop(20).Background(HeaderColor).Padding(8).Column(nameCol =>
                            {
                                nameCol.Item().Text(faculty.FullName).FontSize(14).Bold().FontColor(Colors.White);
                                nameCol.Item().Text($"{faculty.Position} — {faculty.Department?.DepartmentName}").FontSize(10).FontColor(Colors.White);
                            });

                            column.Item().PaddingTop(8).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });

                                // صف Total أولاً، فوق صف عناوين الأعمدة
                                
                                table.Header(header =>
                                {
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(5).Text("Total").Bold();
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(5).Text($"{teachings.Count} course(s)").Bold();
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(5).Text(teachings.Sum(t => t.NumOfSections).ToString()).Bold();
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(5).Text(teachings.Sum(t => t.NumOfStudents).ToString()).Bold();
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(5).Text("");

                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Course Code").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Course Name").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Sections").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Students").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Lab Supervisor").FontColor(Colors.White).Bold();
                                });

                                foreach (var t in teachings)
                                {
                                    table.Cell().Border(1).Padding(5).Text(t.Course?.CourseCode ?? "");
                                    table.Cell().Border(1).Padding(5).Text(t.Course?.CourseName ?? "");
                                    table.Cell().Border(1).Padding(5).Text(t.NumOfSections.ToString());
                                    table.Cell().Border(1).Padding(5).Text(t.NumOfStudents.ToString());
                                    table.Cell().Border(1).Padding(5).Text(t.LabSupervisor);
                                }
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.Now.ToString("yyyy-MM-dd"));
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateTeachingLoadExcel(List<(Faculty Faculty, List<Teaching> Teachings)> data)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Teaching Load");
            sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            int row = 1;

            foreach (var (faculty, teachings) in data)
            {
                var nameRange = sheet.Range(row, 1, row, 5);
                sheet.Cell(row, 1).Value = faculty.FullName;
                nameRange.Merge();
                nameRange.Style.Font.Bold = true;
                nameRange.Style.Font.FontSize = 13;
                nameRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
                nameRange.Style.Font.FontColor = XLColor.White;
                row++;

                var infoRange = sheet.Range(row, 1, row, 5);
                sheet.Cell(row, 1).Value = $"{faculty.Position} — {faculty.Department?.DepartmentName}";
                infoRange.Merge();
                infoRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
                infoRange.Style.Font.FontColor = XLColor.White;
                row++;

                // صف Total فوق صف العناوين
                sheet.Cell(row, 1).Value = "Total";
                sheet.Cell(row, 2).Value = $"{teachings.Count} course(s)";
                sheet.Cell(row, 3).Value = teachings.Sum(t => t.NumOfSections);
                sheet.Cell(row, 4).Value = teachings.Sum(t => t.NumOfStudents);
                var totalRange = sheet.Range(row, 1, row, 5);
                totalRange.Style.Font.Bold = true;
                totalRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                totalRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                totalRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                row++;

                sheet.Cell(row, 1).Value = "Course Code";
                sheet.Cell(row, 2).Value = "Course Name";
                sheet.Cell(row, 3).Value = "Sections";
                sheet.Cell(row, 4).Value = "Students";
                sheet.Cell(row, 5).Value = "Lab Supervisor";
                var headerRange = sheet.Range(row, 1, row, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                row++;

                foreach (var t in teachings)
                {
                    sheet.Cell(row, 1).Value = t.Course?.CourseCode ?? "";
                    sheet.Cell(row, 2).Value = t.Course?.CourseName ?? "";
                    sheet.Cell(row, 3).Value = t.NumOfSections;
                    sheet.Cell(row, 4).Value = t.NumOfStudents;
                    sheet.Cell(row, 5).Value = t.LabSupervisor;
                    var dataRange = sheet.Range(row, 1, row, 5);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;
                }

                row += 2;
            }

            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GeneratePublicationsPdf(List<(Faculty Faculty, List<Publication> Publications)> data)
        {
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.Header().Text("Publications Report").FontSize(18).Bold();

                    page.Content().Column(column =>
                    {
                        foreach (var (faculty, publications) in data)
                        {
                            var sorted = publications.OrderBy(p => p.PublicationYear).ToList();

                            column.Item().PaddingTop(20).Background(HeaderColor).Padding(8).Column(nameCol =>
                            {
                                nameCol.Item().Text(faculty.FullName).FontSize(14).Bold().FontColor(Colors.White);
                                nameCol.Item().Text($"{faculty.Position} — {faculty.Department?.DepartmentName}").FontSize(10).FontColor(Colors.White);
                            });

                            column.Item().PaddingTop(8).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                });
                                

                                table.Header(header =>
                                {
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(8).Text("Total Publications").Bold();
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(8).Text(sorted.Count.ToString()).Bold();
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(8).Text("");
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(8).Text("");
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(8).Text("");
                                    header.Cell().Border(0).Background(Colors.Grey.Lighten3).Padding(8).Text("");
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Title").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Publisher").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Year").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Authors").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("DOI").FontColor(Colors.White).Bold();
                                    header.Cell().Border(1).Background(HeaderColor).Padding(5).Text("Status").FontColor(Colors.White).Bold();
                                });

                                foreach (var p in sorted)
                                {
                                    table.Cell().Border(1).Padding(5).Text(p.Title);
                                    table.Cell().Border(1).Padding(5).Text(p.Publisher);
                                    table.Cell().Border(1).Padding(5).Text(p.PublicationYear);
                                    table.Cell().Border(1).Padding(5).Text(p.Authors);
                                    table.Cell().Border(1).Padding(5).Text(p.Doi);
                                    table.Cell().Border(1).Padding(5).Text(p.Status);
                                }
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.Now.ToString("yyyy-MM-dd"));
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GeneratePublicationsExcel(List<(Faculty Faculty, List<Publication> Publications)> data)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Publications");
            sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            int row = 1;

            foreach (var (faculty, publications) in data)
            {
                var sorted = publications.OrderBy(p => p.PublicationYear).ToList();

                var nameRange = sheet.Range(row, 1, row, 6);
                sheet.Cell(row, 1).Value = faculty.FullName;
                nameRange.Merge();
                nameRange.Style.Font.Bold = true;
                nameRange.Style.Font.FontSize = 13;
                nameRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
                nameRange.Style.Font.FontColor = XLColor.White;
                row++;

                var infoRange = sheet.Range(row, 1, row, 6);
                sheet.Cell(row, 1).Value = $"{faculty.Position} — {faculty.Department?.DepartmentName}";
                infoRange.Merge();
                infoRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
                infoRange.Style.Font.FontColor = XLColor.White;
                row++;

                // صف الإجمالي مظلل بنفس طريقة Teaching Load
                sheet.Cell(row, 1).Value = "Total Publications";
                sheet.Cell(row, 2).Value = sorted.Count;
                var totalRange = sheet.Range(row, 1, row, 6);
                totalRange.Style.Font.Bold = true;
                totalRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                totalRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                totalRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                row++;

                sheet.Cell(row, 1).Value = "Title";
                sheet.Cell(row, 2).Value = "Publisher";
                sheet.Cell(row, 3).Value = "Year";
                sheet.Cell(row, 4).Value = "Authors";
                sheet.Cell(row, 5).Value = "DOI";
                sheet.Cell(row, 6).Value = "Status";
                var headerRange = sheet.Range(row, 1, row, 6);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderColor);
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                row++;

                foreach (var p in sorted)
                {
                    sheet.Cell(row, 1).Value = p.Title;
                    sheet.Cell(row, 2).Value = p.Publisher;
                    sheet.Cell(row, 3).Value = p.PublicationYear;
                    sheet.Cell(row, 4).Value = p.Authors;
                    sheet.Cell(row, 5).Value = p.Doi;
                    sheet.Cell(row, 6).Value = p.Status;
                    var dataRange = sheet.Range(row, 1, row, 6);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;
                }

                row += 2;
            }

            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
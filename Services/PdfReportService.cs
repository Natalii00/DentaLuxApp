using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace DentaLuxApp.Services
{
    public class PdfReportService
    {
        public byte[] GenerateContract(int planId)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Header().Text($"Договор на оказание услуг № {planId}").FontSize(18).Bold();

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingVertical(10).Text("Смета услуг:");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(40);
                                cols.RelativeColumn(120);
                                cols.ConstantColumn(80);
                            });

                            // Заголовок таблицы
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("№");
                                header.Cell().Element(CellStyle).Text("Наименование услуги");
                                header.Cell().AlignRight().Element(CellStyle).Text("Сумма, руб.");
                            });

                            // Строка данных (пример услуги)
                            table.Cell().Element(CellStyle).Text("1");
                            table.Cell().Element(CellStyle).Text("Лечение кариеса");
                            table.Cell().AlignRight().Element(CellStyle).Text("2500");

                            // Строка итога — объединение делается через создание ячейки с Span
                            // Вызываем Row у самой таблицы, а внутри создаем ячейки
                           
                            table.Cell().AlignRight().Element(CellStyle).Text("2500 руб.");
                        });
                    });
                });
            }).GeneratePdf();
        }

        static IContainer CellStyle(IContainer container) =>
            container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
    }
}
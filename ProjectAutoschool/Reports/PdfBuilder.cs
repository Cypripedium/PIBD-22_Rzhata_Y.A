using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace ProjectAutoschool.Reports
{
    internal class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            if (File.Exists(filePath))
                File.Delete(filePath);

            GlobalFontSettings.FontResolver = new CustomFontResolver();
            _filePath = filePath;
            _document = new Document();
            DefineStyles();
        }

        public PdfBuilder AddHeader(string header)
        {
            _document.AddSection().AddParagraph(header, "NormalBold");
            return this;
        }

        public PdfBuilder AddParagraph(string text)
        {
            _document.LastSection.AddParagraph(text, "Normal");
            return this;
        }

        public PdfBuilder AddPieChart(string title,
            List<(string Caption, double Value)> data)
        {
            if (data == null || data.Count == 0)
            {
                _document.LastSection.AddParagraph(
                    "Нет данных для отображения диаграммы", "Normal");
                return this;
            }

            var chart = new Chart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);

            chart.TopArea.AddParagraph(title);

            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());

            var xseries = chart.XValues.AddXSeries();
            xseries.Add(data.Select(x => x.Caption).ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;


            _document.LastSection.Add(chart);


            _document.LastSection.AddParagraph("Расшифровка:", "NormalBold");
            var table = _document.LastSection.AddTable();
            table.Borders.Width = 0.5;

            table.AddColumn(Unit.FromCentimeter(8));
            table.AddColumn(Unit.FromCentimeter(4));

            var headerRow = table.AddRow();
            headerRow.Cells[0].AddParagraph("Курсант");
            headerRow.Cells[1].AddParagraph("Сумма, руб.");
            headerRow.Cells[0].Format.Font.Bold = true;
            headerRow.Cells[1].Format.Font.Bold = true;

            foreach (var item in data)
            {
                var row = table.AddRow();
                row.Cells[0].AddParagraph(item.Caption);
                row.Cells[1].AddParagraph(item.Value.ToString("N2"));
            }

            var totalRow = table.AddRow();
            totalRow.Cells[0].AddParagraph("Всего");
            totalRow.Cells[1].AddParagraph(data.Sum(x => x.Value).ToString("N2"));
            totalRow.Cells[0].Format.Font.Bold = true;
            totalRow.Cells[1].Format.Font.Bold = true;

            return this;
        }

        [Obsolete]
        public void Build()
        {
            try
            {
                var renderer = new PdfDocumentRenderer(true)
                {
                    Document = _document
                };

                renderer.RenderDocument();
                renderer.PdfDocument.Save(_filePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ошибка при рендеринге PDF: {ex}");
                throw;
            }
        }

        private void DefineStyles()
        {
            var style = _document.Styles["Normal"];
            style!.Font.Name = "Arial";
            style.Font.Size = 12;

            var boldStyle = _document.Styles.AddStyle(
                "NormalBold", "Normal");
            boldStyle.Font.Bold = true;
            boldStyle.Font.Size = 14;
        }
    }
}
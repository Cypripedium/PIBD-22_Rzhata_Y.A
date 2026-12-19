using ProjectAutoschool.Reports;
using Unity;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormChartReport : Form
    {
        private readonly IUnityContainer _container;

        public FormChartReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
        }

        private void ButtonCreateReport_Click(object sender, EventArgs e)
        {
            try
            {
                var dateFrom = dateTimePickerDateFrom.Value;
                var dateTo = dateTimePickerDateTo.Value;

                if (dateTo < dateFrom)
                {
                    throw new Exception(
                        "Дата окончания должна быть не раньше даты начала");
                }

                // ✅ Диалог сохранения — как в Excel-отчёте
                var sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    DefaultExt = "pdf",
                    CheckFileExists = false,
                    OverwritePrompt = true,
                    Title = "Сохранить отчёт как"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    throw new Exception("Не выбран файл для отчёта");
                }

                if (_container.Resolve<ChartReport>()
                    .CreateChart(sfd.FileName, dateFrom, dateTo))
                {
                    MessageBox.Show("Отчёт сформирован",
                        "Формирование отчёта",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Возникли ошибки при формировании отчёта. " +
                        "Подробности в логах",
                        "Формирование отчёта",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка при создании отчёта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
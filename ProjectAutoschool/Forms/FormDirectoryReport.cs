using ProjectAutoschool.Reports;
using Unity;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDirectoryReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
        }

        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxStudents.Checked &&
                    !checkBoxStudyGroups.Checked &&
                    !checkBoxInstructors.Checked)
                {
                    throw new Exception("Не выбран ни один справочник для выгрузки");
                }

                var sfd = new SaveFileDialog
                {
                    Filter = "Word Files|*.docx"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    throw new Exception("Не выбран файл для отчета");
                }

                if (_container.Resolve<DirectoryReport>().CreateDoc(
                    sfd.FileName,
                    checkBoxStudents.Checked,
                    checkBoxStudyGroups.Checked,
                    checkBoxInstructors.Checked))
                {
                    MessageBox.Show("Документ сформирован",
                        "Формирование документа",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при формировании документа. " +
                                    "Подробности в логах",
                        "Формирование документа",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании отчета",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
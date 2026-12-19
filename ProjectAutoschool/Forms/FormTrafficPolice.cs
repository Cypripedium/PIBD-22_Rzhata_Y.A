using ProjectAutoschool.Repositories;
using System;
using System.Windows.Forms;
using Unity;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormTrafficPolice : Form
    {
        private readonly IUnityContainer _container;
        private readonly IGIBDDStatementRepository _gibddStatementRepository;

        public FormTrafficPolice(IUnityContainer container,
                                 IGIBDDStatementRepository gibddStatementRepository)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
            _gibddStatementRepository = gibddStatementRepository ??
                throw new ArgumentNullException(nameof(gibddStatementRepository));
        }

        private void FormTrafficPolice_Load(object sender, EventArgs e)
        {
            try
            {
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormTrafficPoliceStatement>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonDel_Click(object sender, EventArgs e)
        {
            if (!TryGetIdentifierFromSelectedRow(out var findId))
            {
                return;
            }

            if (MessageBox.Show("Удалить запись?", "Удаление",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _gibddStatementRepository.DeleteGIBDDStatement(findId);
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при удалении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadList() =>
            dataGridViewData.DataSource = _gibddStatementRepository.ReadGIBDDStatements();

        private bool TryGetIdentifierFromSelectedRow(out int id)
        {
            id = 0;
            if (dataGridViewData.SelectedRows.Count < 1)
            {
                MessageBox.Show("Нет выбранной записи", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
            return true;
        }
    }
}
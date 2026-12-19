using ProjectAutoschool.Entities.Forms;
using ProjectAutoschool.Repositories;
using System;
using System.Windows.Forms;
using Unity;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormStudyGroups : Form
    {
        private readonly IUnityContainer _container;
        private readonly IStudyGroupRepository _studyGroupRepository;

        public FormStudyGroups(IUnityContainer container, IStudyGroupRepository studyGroupRepository)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
            _studyGroupRepository = studyGroupRepository ??
                throw new ArgumentNullException(nameof(studyGroupRepository));
        }

        private void FormStudyGroups_Load(object sender, EventArgs e)
        {
            try
            {
                LoadList();

                // ✅ Скрываем технические колонки с проверкой на null
                if (dataGridViewData.Columns["Id"] != null)
                    dataGridViewData.Columns["Id"].Visible = false;

                if (dataGridViewData.Columns["InstructorId"] != null)
                    dataGridViewData.Columns["InstructorId"].Visible = false;

                // Настраиваем заголовки
                if (dataGridViewData.Columns["Name"] != null)
                    dataGridViewData.Columns["Name"].HeaderText = "Название группы";
                if (dataGridViewData.Columns["Category"] != null)
                    dataGridViewData.Columns["Category"].HeaderText = "Категория";
                if (dataGridViewData.Columns["StartDate"] != null)
                {
                    dataGridViewData.Columns["StartDate"].HeaderText = "Дата начала";
                    dataGridViewData.Columns["StartDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dataGridViewData.Columns["InstructorFullName"] != null)
                    dataGridViewData.Columns["InstructorFullName"].HeaderText = "Инструктор";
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
                _container.Resolve<FormStudyGroup>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonUpd_Click(object sender, EventArgs e)
        {
            if (!TryGetIdentifierFromSelectedRow(out var findId))
            {
                return;
            }

            try
            {
                var form = _container.Resolve<FormStudyGroup>();
                form.Id = findId;
                form.ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при изменении",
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
                _studyGroupRepository.DeleteStudyGroup(findId);
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при удалении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadList() =>
            dataGridViewData.DataSource = _studyGroupRepository.ReadStudyGroups();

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
using ProjectAutoschool.Entities.Forms;
using ProjectAutoschool.Repositories;
using System;
using System.Windows.Forms;
using Unity;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormPayments : Form
    {
        private readonly IUnityContainer _container;
        private readonly IPaymentRepository _paymentRepository;

        public FormPayments(IUnityContainer container, IPaymentRepository paymentRepository)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
            _paymentRepository = paymentRepository ??
                throw new ArgumentNullException(nameof(paymentRepository));
        }

        private void FormPayments_Load(object sender, EventArgs e)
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
                _container.Resolve<FormPayment>().ShowDialog();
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
                _paymentRepository.DeletePayment(findId);
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при удалении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadList() =>
            dataGridViewData.DataSource = _paymentRepository.ReadPayments();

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

        private void FormStudents_Load(object sender, EventArgs e)
        {
            try
            {
                LoadList();

                // Скрываем технические колонки
                dataGridViewData.Columns["Id"].Visible = false;
                dataGridViewData.Columns["GroupId"].Visible = false;
                dataGridViewData.Columns["FullName"].Visible = false; // дублирует ФИО

                // Настраиваем заголовки на русском
                if (dataGridViewData.Columns["FirstName"] != null)
                    dataGridViewData.Columns["FirstName"].HeaderText = "Имя";
                if (dataGridViewData.Columns["LastName"] != null)
                    dataGridViewData.Columns["LastName"].HeaderText = "Фамилия";
                if (dataGridViewData.Columns["Phone"] != null)
                    dataGridViewData.Columns["Phone"].HeaderText = "Телефон";
                if (dataGridViewData.Columns["TotalCost"] != null)
                {
                    dataGridViewData.Columns["TotalCost"].HeaderText = "Полная стоимость";
                    dataGridViewData.Columns["TotalCost"].DefaultCellStyle.Format = "N2"; // формат числа
                }
                if (dataGridViewData.Columns["Debt"] != null)
                {
                    dataGridViewData.Columns["Debt"].HeaderText = "Остаток долга";
                    dataGridViewData.Columns["Debt"].DefaultCellStyle.Format = "N2"; // формат числа
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
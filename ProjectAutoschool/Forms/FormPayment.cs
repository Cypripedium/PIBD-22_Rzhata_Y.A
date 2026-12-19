using ProjectAutoschool.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormPayment : Form
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IStudentRepository _studentRepository;

        public FormPayment(IPaymentRepository paymentRepository,
                           IStudentRepository studentRepository)
        {
            InitializeComponent();
            _paymentRepository = paymentRepository ??
                throw new ArgumentNullException(nameof(paymentRepository));
            _studentRepository = studentRepository ??
                throw new ArgumentNullException(nameof(studentRepository));

            comboBoxStudent.DisplayMember = "FullName";
            comboBoxStudent.ValueMember = "Id";
            comboBoxStudent.DataSource = _studentRepository.ReadStudents().ToList();

            dateTimePickerPaymentDate.Value = DateTime.Now;
            dateTimePickerPaymentDate.Enabled = false;

            numericUpDownAmount.Maximum = 1000000;
            numericUpDownAmount.Minimum = 0;
        }

        private void ComboBoxStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedItem = comboBoxStudent.SelectedItem as Student;
            if (selectedItem == null)
            {
                labelTotalCostValue.Text = "—";
                numericUpDownAmount.Maximum = 0;
                numericUpDownAmount.Value = 0;
                return;
            }

            // ✅ Показываем остаток долга, а не полную стоимость
            labelTotalCostValue.Text = selectedItem.Debt.ToString("N2") + " руб.";

            // ✅ Ограничиваем сумму остатком долга
            numericUpDownAmount.Maximum = selectedItem.Debt;
            numericUpDownAmount.Value = 0;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedItem = comboBoxStudent.SelectedItem as Student;
                if (selectedItem == null)
                {
                    throw new Exception("Не выбран курсант");
                }

                var amount = numericUpDownAmount.Value;
                if (amount <= 0)
                {
                    throw new Exception("Сумма оплаты должна быть больше нуля");
                }

                // ✅ Проверка: сумма не превышает остаток долга
                if (amount > selectedItem.Debt)
                {
                    throw new Exception($"Сумма оплаты ({amount:N2} руб.) превышает " +
                                        $"остаток долга ({selectedItem.Debt:N2} руб.)");
                }

                var studentId = selectedItem.Id;
                var paymentDate = dateTimePickerPaymentDate.Value;

                // Создаём оплату
                _paymentRepository.CreatePayment(
                    Payment.CreateOperation(0, studentId, paymentDate, amount));

                // ✅ Уменьшаем долг курсанта
                var newDebt = selectedItem.Debt - amount;
                _studentRepository.UpdateStudentDebt(studentId, newDebt);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();
    }
}
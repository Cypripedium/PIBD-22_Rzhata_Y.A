using ProjectAutoschool.Entities.Enums;
using ProjectAutoschool.Operations;
using ProjectAutoschool.Repositories;
using System;
using System.Windows.Forms;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormInternalExam : Form
    {
        private readonly IInternalExamRepository _internalExamRepository;
        private readonly IStudentRepository _studentRepository;

        public FormInternalExam(IInternalExamRepository internalExamRepository,
                                IStudentRepository studentRepository)
        {
            InitializeComponent();
            _internalExamRepository = internalExamRepository ??
                throw new ArgumentNullException(nameof(internalExamRepository));
            _studentRepository = studentRepository ??
                throw new ArgumentNullException(nameof(studentRepository));

            comboBoxStudent.DataSource = _studentRepository.ReadStudents();
            comboBoxStudent.DisplayMember = "LastName";
            comboBoxStudent.ValueMember = "Id";

            comboBoxExamType.DataSource = Enum.GetValues(typeof(ExamType));
            comboBoxExamType.SelectedItem = ExamType.Theory;

            dateTimePickerExamDate.Value = DateTime.Now;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxStudent.SelectedIndex < 0 ||
                    comboBoxExamType.SelectedIndex < 1) 
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                var studentId = (int)comboBoxStudent.SelectedValue!;
                var examType = (ExamType)comboBoxExamType.SelectedItem!;
                var examDate = dateTimePickerExamDate.Value;
                var grade = Convert.ToInt32(numericUpDownGrade.Value);

                _internalExamRepository.CreateInternalExam(
                    InternalExam.CreateEntity(0, studentId, examType, examDate, grade));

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
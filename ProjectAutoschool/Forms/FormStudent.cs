using ProjectAutoschool.Repositories;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Linq;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormStudent : Form
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudyGroupRepository _studyGroupRepository;  // ← добавить
        private int? _studentId;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var student = _studentRepository.ReadStudentById(value);
                    if (student == null)
                        throw new InvalidDataException(nameof(student));

                    textBoxFirstName.Text = student.FirstName;
                    textBoxLastName.Text = student.LastName;
                    textBoxPhone.Text = student.Phone;
                    numericUpDownTotalCost.Value = student.TotalCost;

                    // Выбираем группу в ComboBox
                    if (student.GroupId.HasValue)
                        comboBoxGroup.SelectedValue = student.GroupId.Value;

                    _studentId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public FormStudent(IStudentRepository studentRepository,
                          IStudyGroupRepository studyGroupRepository)  // ← добавить параметр
        {
            InitializeComponent();
            _studentRepository = studentRepository ??
                throw new ArgumentNullException(nameof(studentRepository));
            _studyGroupRepository = studyGroupRepository ??
                throw new ArgumentNullException(nameof(studyGroupRepository));

            // Заполняем ComboBox группами
            comboBoxGroup.DisplayMember = "Name";
            comboBoxGroup.ValueMember = "Id";
            comboBoxGroup.DataSource = _studyGroupRepository.ReadStudyGroups().ToList();


        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLastName.Text))
                    throw new Exception("Имеются незаполненные поля");

                int? groupId = comboBoxGroup.SelectedValue as int?;

                if (_studentId.HasValue)
                    _studentRepository.UpdateStudent(CreateStudent(_studentId.Value, groupId));
                else
                    _studentRepository.CreateStudent(CreateStudent(0, groupId));

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();

        private Student CreateStudent(int id, int? groupId) =>
            Student.CreateEntity(id,
                textBoxFirstName.Text,
                textBoxLastName.Text,
                textBoxPhone.Text,
                numericUpDownTotalCost.Value,
                groupId);
    }
}
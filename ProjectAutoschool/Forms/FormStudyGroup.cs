using ProjectAutoschool.Entities.Enums;
using ProjectAutoschool.Repositories;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormStudyGroup : Form
    {
        private readonly IStudyGroupRepository _studyGroupRepository;
        private readonly IInstructorRepository _instructorRepository;
        private int? _studyGroupId;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var group = _studyGroupRepository.ReadStudyGroupById(value);
                    if (group == null)
                        throw new InvalidDataException(nameof(group));

                    textBoxGroupName.Text = group.Name;
                    comboBoxCategory.SelectedItem = group.Category;
                    dateTimePickerStartDate.Value = group.StartDate;

                    // Выбираем инструктора по его ID
                    if (group.InstructorId > 0)
                        comboBoxInstructor.SelectedValue = group.InstructorId;

                    _studyGroupId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public FormStudyGroup(IStudyGroupRepository studyGroupRepository,
                              IInstructorRepository instructorRepository)
        {
            InitializeComponent();
            _studyGroupRepository = studyGroupRepository ??
                throw new ArgumentNullException(nameof(studyGroupRepository));
            _instructorRepository = instructorRepository ??
                throw new ArgumentNullException(nameof(instructorRepository));

            // Заполняем ComboBox категории
            comboBoxCategory.DataSource = Enum.GetValues(typeof(CategoryType));

            // Заполняем ComboBox инструкторов
            comboBoxInstructor.DataSource = _instructorRepository.ReadInstructors();
            comboBoxInstructor.DisplayMember = "FullName";  // или "LastName" если нет FullName
            comboBoxInstructor.ValueMember = "Id";
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxGroupName.Text) ||
                    comboBoxCategory.SelectedIndex < 1 ||
                    comboBoxInstructor.SelectedIndex < 0)
                    throw new Exception("Имеются незаполненные поля");

                var instructorId = (int)comboBoxInstructor.SelectedValue!;

                if (_studyGroupId.HasValue)
                    _studyGroupRepository.UpdateStudyGroup(CreateStudyGroup(_studyGroupId.Value, instructorId));
                else
                    _studyGroupRepository.CreateStudyGroup(CreateStudyGroup(0, instructorId));

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();

        private StudyGroup CreateStudyGroup(int id, int instructorId) =>
            StudyGroup.CreateEntity(id,
                textBoxGroupName.Text,
                (CategoryType)comboBoxCategory.SelectedItem!,
                dateTimePickerStartDate.Value,
                instructorId);
    }
}
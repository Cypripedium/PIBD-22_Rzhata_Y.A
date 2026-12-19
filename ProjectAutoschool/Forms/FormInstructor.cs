using ProjectAutoschool.Entities.Enums;
using ProjectAutoschool.Repositories;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormInstructor : Form
    {
        private readonly IInstructorRepository _instructorRepository;
        private int? _instructorId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var instructor = _instructorRepository.ReadInstructorById(value);
                    if (instructor == null)
                        throw new InvalidDataException(nameof(instructor));

                    textBoxFirstName.Text = instructor.FirstName;
                    textBoxLastName.Text = instructor.LastName;
                    comboBoxCategory.SelectedItem = instructor.Category;
                    textBoxCarModel.Text = instructor.CarModel;
                    _instructorId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public FormInstructor(IInstructorRepository instructorRepository)
        {
            InitializeComponent();
            _instructorRepository = instructorRepository ??
                throw new ArgumentNullException(nameof(instructorRepository));

            comboBoxCategory.DataSource = Enum.GetValues(typeof(CategoryType));
            comboBoxCategory.SelectedItem = CategoryType.None;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
                    comboBoxCategory.SelectedIndex < 1) // CategoryType.None = 0
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_instructorId.HasValue)
                {
                    _instructorRepository.UpdateInstructor(
                        CreateInstructor(_instructorId.Value));
                }
                else
                {
                    _instructorRepository.CreateInstructor(CreateInstructor(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();

        private Instructor CreateInstructor(int id) =>
            Instructor.CreateEntity(id,
                textBoxFirstName.Text,
                textBoxLastName.Text,
                (CategoryType)comboBoxCategory.SelectedItem!,
                textBoxCarModel.Text);
    }
}
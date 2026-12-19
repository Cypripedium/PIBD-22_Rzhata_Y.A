using ProjectAutoschool.Entities.Enums;
using ProjectAutoschool.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ProjectAutoschool.Entities.Forms
{
    public partial class FormTrafficPoliceStatement : Form
    {
        private readonly IGIBDDStatementRepository _gibddStatementRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IInternalExamRepository _internalExamRepository;
        private bool _isUpdating = false; // Флаг для предотвращения рекурсии

        public FormTrafficPoliceStatement(IGIBDDStatementRepository gibddStatementRepository,
                                          IInstructorRepository instructorRepository,
                                          IStudentRepository studentRepository,
                                          IInternalExamRepository internalExamRepository)
        {
            InitializeComponent();
            _gibddStatementRepository = gibddStatementRepository ??
                throw new ArgumentNullException(nameof(gibddStatementRepository));
            _instructorRepository = instructorRepository ??
                throw new ArgumentNullException(nameof(instructorRepository));
            _studentRepository = studentRepository ??
                throw new ArgumentNullException(nameof(studentRepository));
            _internalExamRepository = internalExamRepository ??
                throw new ArgumentNullException(nameof(internalExamRepository));

            comboBoxInstructor.DisplayMember = "FullName";
            comboBoxInstructor.ValueMember = "Id";
            comboBoxInstructor.DataSource = _instructorRepository.ReadInstructors().ToList();

            dateTimePickerExamDate.Value = DateTime.Now;
            dateTimePickerExamDate.Enabled = false;

            SetupStudentDataGridView();
        }

        private void SetupStudentDataGridView()
        {
            dataGridViewStudents.AllowUserToAddRows = true;
            dataGridViewStudents.AllowUserToDeleteRows = true;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.MultiSelect = false;



            // Колонка для выбора курсанта
            var studentColumn = new DataGridViewComboBoxColumn
            {
                Name = "ColumnStudent",
                HeaderText = "Курсант",
                DisplayMember = "FullName",
                ValueMember = "Id",
                DataSource = _studentRepository.ReadStudents().ToList(),
                Width = 200
            };
            dataGridViewStudents.Columns.Add(studentColumn);

            // Колонка для оценки по теории (только для чтения, заполняется автоматически)
            var theoryGradeColumn = new DataGridViewTextBoxColumn
            {
                Name = "ColumnTheoryGrade",
                HeaderText = "Оценка (теория)",
                Width = 120,
                ReadOnly = true  // ← делаем только для чтения
            };
            dataGridViewStudents.Columns.Add(theoryGradeColumn);

            // Колонка для оценки по вождению (только для чтения, заполняется автоматически)
            var drivingGradeColumn = new DataGridViewTextBoxColumn
            {
                Name = "ColumnDrivingGrade",
                HeaderText = "Оценка (вождение)",
                Width = 120,
                ReadOnly = true  // ← делаем только для чтения
            };
            dataGridViewStudents.Columns.Add(drivingGradeColumn);

            // ✅ Подписываемся на событие изменения ячейки
            dataGridViewStudents.CellValueChanged += DataGridViewStudents_CellValueChanged;

            // Нужно для срабатывания события при изменении ComboBox
            dataGridViewStudents.CurrentCellDirtyStateChanged +=
                DataGridViewStudents_CurrentCellDirtyStateChanged;
        }

        // Обработчик изменения ячейки
        private void DataGridViewStudents_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что изменилась именно колонка с курсантом
            if (e.ColumnIndex == dataGridViewStudents.Columns["ColumnStudent"].Index &&
                e.RowIndex >= 0)
            {
                UpdateExamGrades(e.RowIndex);
            }
        }

        // Обработчик для немедленного срабатывания события при изменении ComboBox
        private void DataGridViewStudents_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dataGridViewStudents.IsCurrentCellDirty)
            {
                dataGridViewStudents.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // Метод для обновления оценок
        private void UpdateExamGrades(int rowIndex)
        {
            if (_isUpdating) return;

            try
            {
                var row = dataGridViewStudents.Rows[rowIndex];
                if (row == null) return;

                var studentCell = row.Cells["ColumnStudent"];
                if (studentCell == null) return;  // ✅ Добавлена проверка

                var studentIdCell = studentCell.Value;

                if (studentIdCell == null)
                {
                    var theoryCell = row.Cells["ColumnTheoryGrade"];
                    var drivingCell = row.Cells["ColumnDrivingGrade"];

                    if (theoryCell != null) theoryCell.Value = null;
                    if (drivingCell != null) drivingCell.Value = null;
                    return;
                }

                var studentId = Convert.ToInt32(studentIdCell);
                var (theoryGrade, drivingGrade) = _internalExamRepository.GetLastExamGrades(studentId);

                _isUpdating = true;

                var theoryGradeCell = row.Cells["ColumnTheoryGrade"];
                var drivingGradeCell = row.Cells["ColumnDrivingGrade"];

                if (theoryGradeCell != null)
                    theoryGradeCell.Value = theoryGrade.HasValue ? theoryGrade.Value : (object)DBNull.Value;

                if (drivingGradeCell != null)
                    drivingGradeCell.Value = drivingGrade.HasValue ? drivingGrade.Value : (object)DBNull.Value;

                _isUpdating = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении оценок: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedInstructor = comboBoxInstructor.SelectedItem as Instructor;
                if (selectedInstructor == null)
                {
                    throw new Exception("Не выбран инструктор");
                }

                if (dataGridViewStudents.Rows.Count < 1)
                {
                    throw new Exception("Не добавлены курсанты");
                }

                var instructorId = selectedInstructor.Id;
                var examDate = dateTimePickerExamDate.Value;

                var students = CreateStudentListFromDataGridView();

                if (students.Count == 0)
                {
                    throw new Exception("Не заполнены данные курсантов");
                }

                // ✅ Проверка: все ли курсанты сдали внутренние экзамены
                foreach (var student in students)
                {
                    if (student.TheoryGrade == 0 || student.DrivingGrade == 0)
                    {
                        var studentName = _studentRepository.ReadStudentById(student.StudentId).FullName;
                        throw new Exception($"Курсант {studentName} не сдал внутренние экзамены");
                    }
                }

                var statement = GIBDDStatement.CreateOperation(
                    0, instructorId, examDate, students);

                _gibddStatementRepository.CreateGIBDDStatement(statement);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e) => Close();

        private List<GIBDDStatementStudent> CreateStudentListFromDataGridView()
        {
            var list = new List<GIBDDStatementStudent>();

            foreach (DataGridViewRow row in dataGridViewStudents.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                var studentIdCell = row.Cells["ColumnStudent"].Value;
                var theoryGradeCell = row.Cells["ColumnTheoryGrade"].Value;
                var drivingGradeCell = row.Cells["ColumnDrivingGrade"].Value;

                if (studentIdCell == null || theoryGradeCell == null || drivingGradeCell == null)
                {
                    continue;
                }

                var studentId = Convert.ToInt32(studentIdCell);
                var theoryGrade = Convert.ToInt32(theoryGradeCell);
                var drivingGrade = Convert.ToInt32(drivingGradeCell);

                list.Add(GIBDDStatementStudent.CreateElement(0, studentId, theoryGrade, drivingGrade));
            }

            return list;
        }
    }
}
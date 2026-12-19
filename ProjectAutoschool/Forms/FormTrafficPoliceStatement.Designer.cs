namespace ProjectAutoschool.Entities.Forms
{
    partial class FormTrafficPoliceStatement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBoxInstructor = new ComboBox();
            dateTimePickerExamDate = new DateTimePicker();
            labelInstructor = new Label();
            labelExamDate = new Label();
            groupBoxStudents = new GroupBox();
            dataGridViewStudents = new DataGridView();
            buttonSave = new Button();
            buttonCancel = new Button();
            groupBoxStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            SuspendLayout();
            // 
            // comboBoxInstructor
            // 
            comboBoxInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxInstructor.FormattingEnabled = true;
            comboBoxInstructor.Location = new Point(180, 30);
            comboBoxInstructor.Name = "comboBoxInstructor";
            comboBoxInstructor.Size = new Size(220, 28);
            comboBoxInstructor.TabIndex = 0;
            // 
            // dateTimePickerExamDate
            // 
            dateTimePickerExamDate.Location = new Point(180, 70);
            dateTimePickerExamDate.Name = "dateTimePickerExamDate";
            dateTimePickerExamDate.Size = new Size(220, 27);
            dateTimePickerExamDate.TabIndex = 1;
            // 
            // labelInstructor
            // 
            labelInstructor.AutoSize = true;
            labelInstructor.Location = new Point(20, 33);
            labelInstructor.Name = "labelInstructor";
            labelInstructor.Size = new Size(85, 20);
            labelInstructor.TabIndex = 2;
            labelInstructor.Text = "Инструктор";
            // 
            // labelExamDate
            // 
            labelExamDate.AutoSize = true;
            labelExamDate.Location = new Point(20, 73);
            labelExamDate.Name = "labelExamDate";
            labelExamDate.Size = new Size(120, 20);
            labelExamDate.TabIndex = 3;
            labelExamDate.Text = "Дата экзамена";
            // 
            // groupBoxStudents
            // 
            groupBoxStudents.Controls.Add(dataGridViewStudents);
            groupBoxStudents.Location = new Point(20, 110);
            groupBoxStudents.Name = "groupBoxStudents";
            groupBoxStudents.Size = new Size(480, 250);
            groupBoxStudents.TabIndex = 4;
            groupBoxStudents.TabStop = false;
            groupBoxStudents.Text = "Курсанты";
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.AllowUserToAddRows = true;
            dataGridViewStudents.AllowUserToDeleteRows = true;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudents.Dock = DockStyle.Fill;
            dataGridViewStudents.Location = new Point(3, 23);
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.Size = new Size(474, 224);
            dataGridViewStudents.TabIndex = 0;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(180, 380);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(300, 380);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // FormTrafficPoliceStatement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 430);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(groupBoxStudents);
            Controls.Add(labelExamDate);
            Controls.Add(labelInstructor);
            Controls.Add(dateTimePickerExamDate);
            Controls.Add(comboBoxInstructor);
            Name = "FormTrafficPoliceStatement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Создание ведомости ГИБДД";
            groupBoxStudents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxInstructor;
        private DateTimePicker dateTimePickerExamDate;
        private Label labelInstructor;
        private Label labelExamDate;
        private GroupBox groupBoxStudents;
        private DataGridView dataGridViewStudents;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
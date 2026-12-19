using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ProjectAutoschool.Entities.Forms
{
    partial class FormInternalExam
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
            comboBoxStudent = new ComboBox();
            dateTimePickerExamDate = new DateTimePicker();
            comboBoxExamType = new ComboBox();
            numericUpDownGrade = new NumericUpDown();
            labelStudent = new Label();
            labelExamDate = new Label();
            labelExamType = new Label();
            labelGrade = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGrade).BeginInit();
            SuspendLayout();
            // 
            // comboBoxStudent
            // 
            comboBoxStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStudent.FormattingEnabled = true;
            comboBoxStudent.Location = new Point(180, 30);
            comboBoxStudent.Name = "comboBoxStudent";
            comboBoxStudent.Size = new Size(220, 28);
            comboBoxStudent.TabIndex = 0;
            // 
            // dateTimePickerExamDate
            // 
            dateTimePickerExamDate.Location = new Point(180, 70);
            dateTimePickerExamDate.Name = "dateTimePickerExamDate";
            dateTimePickerExamDate.Size = new Size(220, 27);
            dateTimePickerExamDate.TabIndex = 1;
            // 
            // comboBoxExamType
            // 
            comboBoxExamType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxExamType.FormattingEnabled = true;
            comboBoxExamType.Location = new Point(180, 110);
            comboBoxExamType.Name = "comboBoxExamType";
            comboBoxExamType.Size = new Size(220, 28);
            comboBoxExamType.TabIndex = 2;
            // 
            // numericUpDownGrade
            // 
            numericUpDownGrade.Location = new Point(180, 150);
            numericUpDownGrade.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDownGrade.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownGrade.Name = "numericUpDownGrade";
            numericUpDownGrade.Size = new Size(220, 27);
            numericUpDownGrade.TabIndex = 3;
            numericUpDownGrade.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // labelStudent
            // 
            labelStudent.AutoSize = true;
            labelStudent.Location = new Point(20, 33);
            labelStudent.Name = "labelStudent";
            labelStudent.Size = new Size(74, 20);
            labelStudent.TabIndex = 4;
            labelStudent.Text = "Курсант";
            // 
            // labelExamDate
            // 
            labelExamDate.AutoSize = true;
            labelExamDate.Location = new Point(20, 73);
            labelExamDate.Name = "labelExamDate";
            labelExamDate.Size = new Size(120, 20);
            labelExamDate.TabIndex = 5;
            labelExamDate.Text = "Дата экзамена";
            // 
            // labelExamType
            // 
            labelExamType.AutoSize = true;
            labelExamType.Location = new Point(20, 113);
            labelExamType.Name = "labelExamType";
            labelExamType.Size = new Size(110, 20);
            labelExamType.TabIndex = 6;
            labelExamType.Text = "Тип экзамена";
            // 
            // labelGrade
            // 
            labelGrade.AutoSize = true;
            labelGrade.Location = new Point(20, 152);
            labelGrade.Name = "labelGrade";
            labelGrade.Size = new Size(62, 20);
            labelGrade.TabIndex = 7;
            labelGrade.Text = "Оценка";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(180, 200);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(300, 200);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // FormInternalExam
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 260);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelGrade);
            Controls.Add(labelExamType);
            Controls.Add(labelExamDate);
            Controls.Add(labelStudent);
            Controls.Add(numericUpDownGrade);
            Controls.Add(comboBoxExamType);
            Controls.Add(dateTimePickerExamDate);
            Controls.Add(comboBoxStudent);
            Name = "FormInternalExam";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Создание внутреннего экзамена";
            ((System.ComponentModel.ISupportInitialize)numericUpDownGrade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxStudent;
        private DateTimePicker dateTimePickerExamDate;
        private ComboBox comboBoxExamType;
        private NumericUpDown numericUpDownGrade;
        private Label labelStudent;
        private Label labelExamDate;
        private Label labelExamType;
        private Label labelGrade;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
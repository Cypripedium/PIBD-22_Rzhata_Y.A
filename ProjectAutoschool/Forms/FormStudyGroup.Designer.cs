namespace ProjectAutoschool.Entities.Forms
{
    partial class FormStudyGroup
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
            textBoxGroupName = new TextBox();
            comboBoxCategory = new ComboBox();
            dateTimePickerStartDate = new DateTimePicker();
            comboBoxInstructor = new ComboBox();
            labelGroupName = new Label();
            labelCategory = new Label();
            labelStartDate = new Label();
            labelInstructor = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // textBoxGroupName
            // 
            textBoxGroupName.Location = new Point(150, 30);
            textBoxGroupName.Name = "textBoxGroupName";
            textBoxGroupName.Size = new Size(200, 27);
            textBoxGroupName.TabIndex = 0;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(150, 70);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(200, 28);
            comboBoxCategory.TabIndex = 1;
            // 
            // dateTimePickerStartDate
            // 
            dateTimePickerStartDate.Location = new Point(150, 110);
            dateTimePickerStartDate.Name = "dateTimePickerStartDate";
            dateTimePickerStartDate.Size = new Size(200, 27);
            dateTimePickerStartDate.TabIndex = 2;
            // 
            // comboBoxInstructor
            // 
            comboBoxInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxInstructor.FormattingEnabled = true;
            comboBoxInstructor.Location = new Point(150, 150);
            comboBoxInstructor.Name = "comboBoxInstructor";
            comboBoxInstructor.Size = new Size(200, 28);
            comboBoxInstructor.TabIndex = 3;
            // 
            // labelGroupName
            // 
            labelGroupName.AutoSize = true;
            labelGroupName.Location = new Point(20, 33);
            labelGroupName.Name = "labelGroupName";
            labelGroupName.Size = new Size(58, 20);
            labelGroupName.TabIndex = 4;
            labelGroupName.Text = "Группа";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(20, 73);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(81, 20);
            labelCategory.TabIndex = 5;
            labelCategory.Text = "Категория";
            // 
            // labelStartDate
            // 
            labelStartDate.AutoSize = true;
            labelStartDate.Location = new Point(20, 113);
            labelStartDate.Name = "labelStartDate";
            labelStartDate.Size = new Size(120, 20);
            labelStartDate.TabIndex = 6;
            labelStartDate.Text = "Дата начала";
            // 
            // labelInstructor
            // 
            labelInstructor.AutoSize = true;
            labelInstructor.Location = new Point(20, 153);
            labelInstructor.Name = "labelInstructor";
            labelInstructor.Size = new Size(85, 20);
            labelInstructor.TabIndex = 7;
            labelInstructor.Text = "Инструктор";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(150, 200);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(95, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(255, 200);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(95, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // StudyGroupForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 260);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelInstructor);
            Controls.Add(labelStartDate);
            Controls.Add(labelCategory);
            Controls.Add(labelGroupName);
            Controls.Add(comboBoxInstructor);
            Controls.Add(dateTimePickerStartDate);
            Controls.Add(comboBoxCategory);
            Controls.Add(textBoxGroupName);
            Name = "StudyGroupForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Карточка учебной группы";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxGroupName;
        private ComboBox comboBoxCategory;
        private DateTimePicker dateTimePickerStartDate;
        private ComboBox comboBoxInstructor;
        private Label labelGroupName;
        private Label labelCategory;
        private Label labelStartDate;
        private Label labelInstructor;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
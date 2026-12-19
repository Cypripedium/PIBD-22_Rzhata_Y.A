namespace ProjectAutoschool.Entities.Forms
{
    partial class FormInstructor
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
            textBoxFirstName = new TextBox();
            textBoxLastName = new TextBox();
            comboBoxCategory = new ComboBox();
            textBoxCarModel = new TextBox();
            labelFirstName = new Label();
            labelLastName = new Label();
            labelCategory = new Label();
            labelCarModel = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(150, 30);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(200, 27);
            textBoxFirstName.TabIndex = 0;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(150, 70);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(200, 27);
            textBoxLastName.TabIndex = 1;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(150, 110);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(200, 28);
            comboBoxCategory.TabIndex = 2;
            // 
            // textBoxCarModel
            // 
            textBoxCarModel.Location = new Point(150, 150);
            textBoxCarModel.Name = "textBoxCarModel";
            textBoxCarModel.Size = new Size(200, 27);
            textBoxCarModel.TabIndex = 3;
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(20, 33);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(39, 20);
            labelFirstName.TabIndex = 4;
            labelFirstName.Text = "Имя";
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(20, 73);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(73, 20);
            labelLastName.TabIndex = 5;
            labelLastName.Text = "Фамилия";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(20, 113);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(81, 20);
            labelCategory.TabIndex = 6;
            labelCategory.Text = "Категория";
            // 
            // labelCarModel
            // 
            labelCarModel.AutoSize = true;
            labelCarModel.Location = new Point(20, 153);
            labelCarModel.Name = "labelCarModel";
            labelCarModel.Size = new Size(100, 20);
            labelCarModel.TabIndex = 7;
            labelCarModel.Text = "Марка авто";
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
            // FormInstructor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 260);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelCarModel);
            Controls.Add(labelCategory);
            Controls.Add(labelLastName);
            Controls.Add(labelFirstName);
            Controls.Add(textBoxCarModel);
            Controls.Add(comboBoxCategory);
            Controls.Add(textBoxLastName);
            Controls.Add(textBoxFirstName);
            Name = "FormInstructor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Карточка инструктора";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxFirstName;
        private TextBox textBoxLastName;
        private ComboBox comboBoxCategory;
        private TextBox textBoxCarModel;
        private Label labelFirstName;
        private Label labelLastName;
        private Label labelCategory;
        private Label labelCarModel;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
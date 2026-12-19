namespace ProjectAutoschool.Entities.Forms
{
    partial class InstructorsForm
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
            textBoxLastName = new TextBox();
            textBoxFirstName = new TextBox();
            numericUpDownDriveCategory = new NumericUpDown();
            textBoxCarNumber = new TextBox();
            labelLastName = new Label();
            labelFirstName = new Label();
            labelDriveCategory = new Label();
            label4 = new Label();
            buttonSave_Click = new Button();
            buttonCancel_Click = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDriveCategory).BeginInit();
            SuspendLayout();
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(325, 74);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(159, 27);
            textBoxLastName.TabIndex = 0;
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(328, 142);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(156, 27);
            textBoxFirstName.TabIndex = 1;
            // 
            // numericUpDownDriveCategory
            // 
            numericUpDownDriveCategory.Location = new Point(334, 210);
            numericUpDownDriveCategory.Name = "numericUpDownDriveCategory";
            numericUpDownDriveCategory.Size = new Size(150, 27);
            numericUpDownDriveCategory.TabIndex = 2;
            // 
            // textBoxCarNumber
            // 
            textBoxCarNumber.Location = new Point(334, 282);
            textBoxCarNumber.Name = "textBoxCarNumber";
            textBoxCarNumber.Size = new Size(150, 27);
            textBoxCarNumber.TabIndex = 3;
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(200, 74);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(73, 20);
            labelLastName.TabIndex = 4;
            labelLastName.Text = "Фамилия";
            labelLastName.Click += label1_Click;
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(199, 149);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(39, 20);
            labelFirstName.TabIndex = 5;
            labelFirstName.Text = "Имя";
            // 
            // labelDriveCategory
            // 
            labelDriveCategory.AutoSize = true;
            labelDriveCategory.Location = new Point(200, 210);
            labelDriveCategory.Name = "labelDriveCategory";
            labelDriveCategory.Size = new Size(81, 20);
            labelDriveCategory.TabIndex = 6;
            labelDriveCategory.Text = "Категория";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(199, 291);
            label4.Name = "label4";
            label4.Size = new Size(121, 20);
            label4.TabIndex = 7;
            label4.Text = "Номер машины";
            // 
            // buttonSave
            // 
            buttonSave_Click.Location = new Point(200, 360);
            buttonSave_Click.Name = "buttonSave";
            buttonSave_Click.Size = new Size(94, 29);
            buttonSave_Click.TabIndex = 8;
            buttonSave_Click.Text = "Сохранить";
            buttonSave_Click.UseVisualStyleBackColor = true;
            buttonSave_Click.Click += button1_Click;
            // 
            // buttonCancel
            // 
            buttonCancel_Click.Location = new Point(344, 360);
            buttonCancel_Click.Name = "buttonCancel";
            buttonCancel_Click.Size = new Size(94, 29);
            buttonCancel_Click.TabIndex = 9;
            buttonCancel_Click.Text = "Отмена";
            buttonCancel_Click.UseVisualStyleBackColor = true;
            // 
            // InstructorsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCancel_Click);
            Controls.Add(buttonSave_Click);
            Controls.Add(label4);
            Controls.Add(labelDriveCategory);
            Controls.Add(labelFirstName);
            Controls.Add(labelLastName);
            Controls.Add(textBoxCarNumber);
            Controls.Add(numericUpDownDriveCategory);
            Controls.Add(textBoxFirstName);
            Controls.Add(textBoxLastName);
            Name = "InstructorsForm";
            Text = "InstructorsForm";
            ((System.ComponentModel.ISupportInitialize)numericUpDownDriveCategory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxLastName;
        private TextBox textBoxFirstName;
        private NumericUpDown numericUpDownDriveCategory;
        private TextBox textBoxCarNumber;
        private Label labelLastName;
        private Label labelFirstName;
        private Label labelDriveCategory;
        private Label label4;
        private Button buttonSave_Click;
        private Button buttonCancel_Click;
    }
}
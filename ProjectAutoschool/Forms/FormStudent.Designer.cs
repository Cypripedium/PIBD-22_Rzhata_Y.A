using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ProjectAutoschool.Entities.Forms
{
    partial class FormStudent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private ComboBox comboBoxGroup;
        private Label labelGroup;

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
            numericUpDownTotalCost = new NumericUpDown();
            labelFirstName = new Label();
            labelLastName = new Label();
            labelPhone = new Label();
            labelTotalCost = new Label();
            textBoxPhone = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            comboBoxGroup = new ComboBox();
            labelGroup = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTotalCost).BeginInit();
            SuspendLayout();
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(233, 26);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(200, 27);
            textBoxFirstName.TabIndex = 0;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(233, 66);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(200, 27);
            textBoxLastName.TabIndex = 1;
            // 
            // numericUpDownTotalCost
            // 
            numericUpDownTotalCost.Location = new Point(233, 146);
            numericUpDownTotalCost.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownTotalCost.Name = "numericUpDownTotalCost";
            numericUpDownTotalCost.Size = new Size(200, 27);
            numericUpDownTotalCost.TabIndex = 3;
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
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(20, 113);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(69, 20);
            labelPhone.TabIndex = 6;
            labelPhone.Text = "Телефон";
            // 
            // labelTotalCost
            // 
            labelTotalCost.AutoSize = true;
            labelTotalCost.Location = new Point(20, 152);
            labelTotalCost.Name = "labelTotalCost";
            labelTotalCost.Size = new Size(154, 20);
            labelTotalCost.TabIndex = 7;
            labelTotalCost.Text = "Стоимость обучения";
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(233, 106);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(200, 27);
            textBoxPhone.TabIndex = 2;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(237, 240);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(95, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(338, 240);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(95, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // comboBoxGroup
            // 
            comboBoxGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGroup.FormattingEnabled = true;
            comboBoxGroup.Location = new Point(233, 186);
            comboBoxGroup.Name = "comboBoxGroup";
            comboBoxGroup.Size = new Size(200, 28);
            comboBoxGroup.TabIndex = 4;
            // 
            // labelGroup
            // 
            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(20, 193);
            labelGroup.Name = "labelGroup";
            labelGroup.Size = new Size(58, 20);
            labelGroup.TabIndex = 10;
            labelGroup.Text = "Группа";
            // 
            // FormStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 321);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelTotalCost);
            Controls.Add(labelPhone);
            Controls.Add(labelLastName);
            Controls.Add(labelFirstName);
            Controls.Add(numericUpDownTotalCost);
            Controls.Add(textBoxPhone);
            Controls.Add(textBoxLastName);
            Controls.Add(textBoxFirstName);
            Controls.Add(comboBoxGroup);
            Controls.Add(labelGroup);
            Name = "FormStudent";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Карточка курсанта";
            ((System.ComponentModel.ISupportInitialize)numericUpDownTotalCost).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxFirstName;
        private TextBox textBoxLastName;
        private TextBox textBoxPhone;
        private NumericUpDown numericUpDownTotalCost;
        private Label labelFirstName;
        private Label labelLastName;
        private Label labelPhone;
        private Label labelTotalCost;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
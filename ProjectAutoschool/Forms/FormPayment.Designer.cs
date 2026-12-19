namespace ProjectAutoschool.Entities.Forms
{
    partial class FormPayment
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
            dateTimePickerPaymentDate = new DateTimePicker();
            numericUpDownAmount = new NumericUpDown();
            labelStudent = new Label();
            labelPaymentDate = new Label();
            labelAmount = new Label();
            labelTotalCost = new Label();
            labelTotalCostValue = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmount).BeginInit();
            SuspendLayout();
            // 
            // comboBoxStudent
            // 
            comboBoxStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStudent.FormattingEnabled = true;
            comboBoxStudent.Location = new Point(200, 30);
            comboBoxStudent.Name = "comboBoxStudent";
            comboBoxStudent.Size = new Size(220, 28);
            comboBoxStudent.TabIndex = 0;
            comboBoxStudent.SelectedIndexChanged += ComboBoxStudent_SelectedIndexChanged;
            // 
            // dateTimePickerPaymentDate
            // 
            dateTimePickerPaymentDate.Location = new Point(200, 70);
            dateTimePickerPaymentDate.Name = "dateTimePickerPaymentDate";
            dateTimePickerPaymentDate.Size = new Size(220, 27);
            dateTimePickerPaymentDate.TabIndex = 1;
            // 
            // numericUpDownAmount
            // 
            numericUpDownAmount.DecimalPlaces = 2;
            numericUpDownAmount.Location = new Point(200, 110);
            numericUpDownAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownAmount.Name = "numericUpDownAmount";
            numericUpDownAmount.Size = new Size(220, 27);
            numericUpDownAmount.TabIndex = 2;
            // 
            // labelStudent
            // 
            labelStudent.AutoSize = true;
            labelStudent.Location = new Point(20, 33);
            labelStudent.Name = "labelStudent";
            labelStudent.Size = new Size(74, 20);
            labelStudent.TabIndex = 3;
            labelStudent.Text = "Курсант";
            // 
            // labelPaymentDate
            // 
            labelPaymentDate.AutoSize = true;
            labelPaymentDate.Location = new Point(20, 73);
            labelPaymentDate.Name = "labelPaymentDate";
            labelPaymentDate.Size = new Size(110, 20);
            labelPaymentDate.TabIndex = 4;
            labelPaymentDate.Text = "Дата оплаты";
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Location = new Point(20, 113);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(140, 20);
            labelAmount.TabIndex = 5;
            labelAmount.Text = "Сумма оплаты, руб.";
            // 
            // labelTotalCost
            // 
            labelTotalCost.AutoSize = true;
            labelTotalCost.Location = new Point(20, 153);
            labelTotalCost.Name = "labelTotalCost";
            labelTotalCost.Size = new Size(180, 20);
            labelTotalCost.TabIndex = 6;
            labelTotalCost.Text = "Полная стоимость обучения:";
            // 
            // labelTotalCostValue
            // 
            labelTotalCostValue.AutoSize = true;
            labelTotalCostValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTotalCostValue.ForeColor = Color.DarkBlue;
            labelTotalCostValue.Location = new Point(200, 153);
            labelTotalCostValue.Name = "labelTotalCostValue";
            labelTotalCostValue.Size = new Size(20, 20);
            labelTotalCostValue.TabIndex = 7;
            labelTotalCostValue.Text = "—";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(200, 200);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(320, 200);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // FormPayment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 260);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelTotalCostValue);
            Controls.Add(labelTotalCost);
            Controls.Add(labelAmount);
            Controls.Add(labelPaymentDate);
            Controls.Add(labelStudent);
            Controls.Add(numericUpDownAmount);
            Controls.Add(dateTimePickerPaymentDate);
            Controls.Add(comboBoxStudent);
            Name = "FormPayment";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Создание оплаты";
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxStudent;
        private DateTimePicker dateTimePickerPaymentDate;
        private NumericUpDown numericUpDownAmount;
        private Label labelStudent;
        private Label labelPaymentDate;
        private Label labelAmount;
        private Label labelTotalCost;
        private Label labelTotalCostValue;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
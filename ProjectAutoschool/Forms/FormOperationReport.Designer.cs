namespace ProjectAutoschool.Entities.Forms
{
    partial class FormOperationReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelDateFrom = new Label();
            labelDateTo = new Label();
            dateTimePickerDateFrom = new DateTimePicker();
            dateTimePickerDateTo = new DateTimePicker();
            buttonCreateReport = new Button();
            labelInfo = new Label();
            SuspendLayout();

            // labelDateFrom
            labelDateFrom.AutoSize = true;
            labelDateFrom.Location = new Point(20, 20);
            labelDateFrom.Text = "Дата начала:";

            // dateTimePickerDateFrom
            dateTimePickerDateFrom.Location = new Point(150, 17);
            dateTimePickerDateFrom.Size = new Size(200, 27);

            // labelDateTo
            labelDateTo.AutoSize = true;
            labelDateTo.Location = new Point(20, 60);
            labelDateTo.Text = "Дата окончания:";

            // dateTimePickerDateTo
            dateTimePickerDateTo.Location = new Point(150, 57);
            dateTimePickerDateTo.Size = new Size(200, 27);

            // labelInfo
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(20, 100);
            labelInfo.Text = "Отчёт включает: оплаты, внутренние экзамены, экзамены ГИБДД";
            labelInfo.ForeColor = System.Drawing.Color.Gray;

            // buttonCreateReport
            buttonCreateReport.Location = new Point(150, 140);
            buttonCreateReport.Size = new Size(150, 30);
            buttonCreateReport.Text = "Создать отчёт";
            buttonCreateReport.Click += ButtonCreateReport_Click;

            // FormOperationReport
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 200);
            Controls.Add(labelDateFrom);
            Controls.Add(dateTimePickerDateFrom);
            Controls.Add(labelDateTo);
            Controls.Add(dateTimePickerDateTo);
            Controls.Add(labelInfo);
            Controls.Add(buttonCreateReport);
            Name = "FormOperationReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Сводный отчёт по курсантам (Excel)";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelDateFrom;
        private Label labelDateTo;
        private DateTimePicker dateTimePickerDateFrom;
        private DateTimePicker dateTimePickerDateTo;
        private Button buttonCreateReport;
        private Label labelInfo;
    }
}
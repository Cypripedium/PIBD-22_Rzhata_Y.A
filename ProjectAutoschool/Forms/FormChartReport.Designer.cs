namespace ProjectAutoschool.Entities.Forms
{
    partial class FormChartReport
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
            SuspendLayout();

            // labelDateFrom
            labelDateFrom.AutoSize = true;
            labelDateFrom.Location = new Point(20, 20);
            labelDateFrom.Name = "labelDateFrom";
            labelDateFrom.Text = "Дата начала:";

            // dateTimePickerDateFrom
            dateTimePickerDateFrom.Location = new Point(130, 17);
            dateTimePickerDateFrom.Name = "dateTimePickerDateFrom";
            dateTimePickerDateFrom.Size = new Size(200, 27);

            // labelDateTo
            labelDateTo.AutoSize = true;
            labelDateTo.Location = new Point(20, 60);
            labelDateTo.Name = "labelDateTo";
            labelDateTo.Text = "Дата окончания:";

            // dateTimePickerDateTo
            dateTimePickerDateTo.Location = new Point(130, 57);
            dateTimePickerDateTo.Name = "dateTimePickerDateTo";
            dateTimePickerDateTo.Size = new Size(200, 27);

            // buttonCreateReport
            buttonCreateReport.Location = new Point(130, 100);
            buttonCreateReport.Name = "buttonCreateReport";
            buttonCreateReport.Size = new Size(150, 30);
            buttonCreateReport.Text = "Создать отчёт";
            buttonCreateReport.UseVisualStyleBackColor = true;
            buttonCreateReport.Click += ButtonCreateReport_Click;

            // FormChartReport
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 150);
            Controls.Add(labelDateFrom);
            Controls.Add(dateTimePickerDateFrom);
            Controls.Add(labelDateTo);
            Controls.Add(dateTimePickerDateTo);
            Controls.Add(buttonCreateReport);
            Name = "FormChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчёт с диаграммой (PDF)";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelDateFrom;
        private Label labelDateTo;
        private DateTimePicker dateTimePickerDateFrom;
        private DateTimePicker dateTimePickerDateTo;
        private Button buttonCreateReport;
    }
}
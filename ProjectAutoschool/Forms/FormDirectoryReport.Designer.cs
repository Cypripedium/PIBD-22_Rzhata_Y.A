using DocumentFormat.OpenXml.Spreadsheet;

namespace ProjectAutoschool.Entities.Forms
{
    partial class FormDirectoryReport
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
            checkBoxStudents = new CheckBox();
            checkBoxStudyGroups = new CheckBox();
            checkBoxInstructors = new CheckBox();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // checkBoxStudents
            // 
            checkBoxStudents.AutoSize = true;
            checkBoxStudents.Location = new Point(20, 20);
            checkBoxStudents.Name = "checkBoxStudents";
            checkBoxStudents.Size = new Size(100, 24);
            checkBoxStudents.Text = "Курсанты";
            checkBoxStudents.UseVisualStyleBackColor = true;
            // 
            // checkBoxStudyGroups
            // 
            checkBoxStudyGroups.AutoSize = true;
            checkBoxStudyGroups.Location = new Point(20, 50);
            checkBoxStudyGroups.Name = "checkBoxStudyGroups";
            checkBoxStudyGroups.Size = new Size(150, 24);
            checkBoxStudyGroups.Text = "Учебные группы";
            checkBoxStudyGroups.UseVisualStyleBackColor = true;
            // 
            // checkBoxInstructors
            // 
            checkBoxInstructors.AutoSize = true;
            checkBoxInstructors.Location = new Point(20, 80);
            checkBoxInstructors.Name = "checkBoxInstructors";
            checkBoxInstructors.Size = new Size(120, 24);
            checkBoxInstructors.Text = "Инструкторы";
            checkBoxInstructors.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(20, 120);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(150, 30);
            buttonBuild.Text = "Создать отчет";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 180);
            Controls.Add(checkBoxInstructors);
            Controls.Add(checkBoxStudyGroups);
            Controls.Add(checkBoxStudents);
            Controls.Add(buttonBuild);
            Name = "FormDirectoryReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по справочникам";
            ResumeLayout(false);
            PerformLayout();
        }

        private CheckBox checkBoxStudents;
        private CheckBox checkBoxStudyGroups;
        private CheckBox checkBoxInstructors;
        private Button buttonBuild;
    }
}
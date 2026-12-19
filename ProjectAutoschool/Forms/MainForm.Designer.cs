namespace ProjectAutoschool
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            курсантыToolStripMenuItem = new ToolStripMenuItem();
            группыToolStripMenuItem = new ToolStripMenuItem();
            инструкторыToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            оплатыToolStripMenuItem = new ToolStripMenuItem();
            внутренниеЭкзаменыToolStripMenuItem = new ToolStripMenuItem();
            ведомостиГИБДДToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            отчётыToolStripMenuItem = new ToolStripMenuItem();
            отчетПоСправочникамToolStripMenuItem = new ToolStripMenuItem();
            отчетПоОперациямToolStripMenuItem = new ToolStripMenuItem();
            отчетСДиаграммойToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem, отчётыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { курсантыToolStripMenuItem, группыToolStripMenuItem, инструкторыToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // курсантыToolStripMenuItem
            // 
            курсантыToolStripMenuItem.Name = "курсантыToolStripMenuItem";
            курсантыToolStripMenuItem.Size = new Size(183, 26);
            курсантыToolStripMenuItem.Text = "Курсанты";
            курсантыToolStripMenuItem.Click += курсантыToolStripMenuItem_Click;
            // 
            // группыToolStripMenuItem
            // 
            группыToolStripMenuItem.Name = "группыToolStripMenuItem";
            группыToolStripMenuItem.Size = new Size(183, 26);
            группыToolStripMenuItem.Text = "Группы";
            группыToolStripMenuItem.Click += группыToolStripMenuItem_Click;
            // 
            // инструкторыToolStripMenuItem
            // 
            инструкторыToolStripMenuItem.Name = "инструкторыToolStripMenuItem";
            инструкторыToolStripMenuItem.Size = new Size(183, 26);
            инструкторыToolStripMenuItem.Text = "Инструкторы";
            инструкторыToolStripMenuItem.Click += инструкторыToolStripMenuItem_Click;
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оплатыToolStripMenuItem, внутренниеЭкзаменыToolStripMenuItem, ведомостиГИБДДToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(95, 24);
            операцииToolStripMenuItem.Text = "Операции";
            // 
            // оплатыToolStripMenuItem
            // 
            оплатыToolStripMenuItem.Name = "оплатыToolStripMenuItem";
            оплатыToolStripMenuItem.Size = new Size(247, 26);
            оплатыToolStripMenuItem.Text = "Оплаты";
            оплатыToolStripMenuItem.Click += оплатыToolStripMenuItem_Click;
            // 
            // внутренниеЭкзаменыToolStripMenuItem
            // 
            внутренниеЭкзаменыToolStripMenuItem.Name = "внутренниеЭкзаменыToolStripMenuItem";
            внутренниеЭкзаменыToolStripMenuItem.Size = new Size(247, 26);
            внутренниеЭкзаменыToolStripMenuItem.Text = "Внутренние экзамены";
            внутренниеЭкзаменыToolStripMenuItem.Click += внутренниеЭкзаменыToolStripMenuItem_Click;
            // 
            // ведомостиГИБДДToolStripMenuItem
            // 
            ведомостиГИБДДToolStripMenuItem.Name = "ведомостиГИБДДToolStripMenuItem";
            ведомостиГИБДДToolStripMenuItem.Size = new Size(247, 26);
            ведомостиГИБДДToolStripMenuItem.Text = "Ведомости ГИБДД";
            ведомостиГИБДДToolStripMenuItem.Click += ведомостиГИБДДToolStripMenuItem_Click;
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(14, 24);
            // 
            // отчётыToolStripMenuItem
            // 
            отчётыToolStripMenuItem.Name = "отчётыToolStripMenuItem";
            отчётыToolStripMenuItem.Size = new Size(73, 24);
            отчётыToolStripMenuItem.Text = "Отчёты";
            // 
            // отчетПоСправочникамToolStripMenuItem
            // 
            отчетПоСправочникамToolStripMenuItem.Name = "отчетПоСправочникамToolStripMenuItem";
            отчетПоСправочникамToolStripMenuItem.Size = new Size(32, 19);
            // 
            // отчетПоОперациямToolStripMenuItem
            // 
            отчетПоОперациямToolStripMenuItem.Name = "отчетПоОперациямToolStripMenuItem";
            отчетПоОперациямToolStripMenuItem.Size = new Size(32, 19);
            // 
            // отчетСДиаграммойToolStripMenuItem
            // 
            отчетСДиаграммойToolStripMenuItem.Name = "отчетСДиаграммойToolStripMenuItem";
            отчетСДиаграммойToolStripMenuItem.Size = new Size(32, 19);
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.car;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Автошкола";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem курсантыToolStripMenuItem;
        private ToolStripMenuItem группыToolStripMenuItem;
        private ToolStripMenuItem инструкторыToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem оплатыToolStripMenuItem;
        private ToolStripMenuItem внутренниеЭкзаменыToolStripMenuItem;
        private ToolStripMenuItem ведомостиГИБДДToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        // ✅ Новые поля для подпунктов
        private ToolStripMenuItem отчетПоСправочникамToolStripMenuItem;
        private ToolStripMenuItem отчетПоОперациямToolStripMenuItem;
        private ToolStripMenuItem отчетСДиаграммойToolStripMenuItem;
        private ToolStripMenuItem отчётыToolStripMenuItem;
    }
}
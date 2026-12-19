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
            // ✅ Новые подпункты для отчетов
            отчетПоСправочникамToolStripMenuItem = new ToolStripMenuItem();
            отчетПоОперациямToolStripMenuItem = new ToolStripMenuItem();
            отчетСДиаграммойToolStripMenuItem = new ToolStripMenuItem();

            menuStrip1.SuspendLayout();
            SuspendLayout();

            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { курсантыToolStripMenuItem, группыToolStripMenuItem, инструкторыToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";

            курсантыToolStripMenuItem.Name = "курсантыToolStripMenuItem";
            курсантыToolStripMenuItem.Size = new Size(183, 26);
            курсантыToolStripMenuItem.Text = "Курсанты";
            курсантыToolStripMenuItem.Click += курсантыToolStripMenuItem_Click;

            группыToolStripMenuItem.Name = "группыToolStripMenuItem";
            группыToolStripMenuItem.Size = new Size(183, 26);
            группыToolStripMenuItem.Text = "Группы";
            группыToolStripMenuItem.Click += группыToolStripMenuItem_Click;

            инструкторыToolStripMenuItem.Name = "инструкторыToolStripMenuItem";
            инструкторыToolStripMenuItem.Size = new Size(183, 26);
            инструкторыToolStripMenuItem.Text = "Инструкторы";
            инструкторыToolStripMenuItem.Click += инструкторыToolStripMenuItem_Click;

            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оплатыToolStripMenuItem, внутренниеЭкзаменыToolStripMenuItem, ведомостиГИБДДToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(95, 24);
            операцииToolStripMenuItem.Text = "Операции";

            оплатыToolStripMenuItem.Name = "оплатыToolStripMenuItem";
            оплатыToolStripMenuItem.Size = new Size(237, 26);
            оплатыToolStripMenuItem.Text = "Оплаты";
            оплатыToolStripMenuItem.Click += оплатыToolStripMenuItem_Click;

            внутренниеЭкзаменыToolStripMenuItem.Name = "внутренниеЭкзаменыToolStripMenuItem";
            внутренниеЭкзаменыToolStripMenuItem.Size = new Size(237, 26);
            внутренниеЭкзаменыToolStripMenuItem.Text = "Внутренние экзамены";
            внутренниеЭкзаменыToolStripMenuItem.Click += внутренниеЭкзаменыToolStripMenuItem_Click;

            ведомостиГИБДДToolStripMenuItem.Name = "ведомостиГИБДДToolStripMenuItem";
            ведомостиГИБДДToolStripMenuItem.Size = new Size(237, 26);
            ведомостиГИБДДToolStripMenuItem.Text = "Ведомости ГИБДД";
            ведомостиГИБДДToolStripMenuItem.Click += ведомостиГИБДДToolStripMenuItem_Click;

            // ✅ Добавляем подпункты в меню "Отчеты"
            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                отчетПоСправочникамToolStripMenuItem,
                отчетПоОперациямToolStripMenuItem,
                отчетСДиаграммойToolStripMenuItem
            });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(73, 24);
            отчетыToolStripMenuItem.Text = "Отчеты";

            // ✅ Подпункт 1: Отчет по справочникам
            отчетПоСправочникамToolStripMenuItem.Name = "отчетПоСправочникамToolStripMenuItem";
            отчетПоСправочникамToolStripMenuItem.Size = new Size(250, 26);
            отчетПоСправочникамToolStripMenuItem.Text = "Отчет по справочникам (Word)";
            отчетПоСправочникамToolStripMenuItem.Click += отчетПоСправочникамToolStripMenuItem_Click;

            // ✅ Подпункт 2: Отчет по операциям
            отчетПоОперациямToolStripMenuItem.Name = "отчетПоОперациямToolStripMenuItem";
            отчетПоОперациямToolStripMenuItem.Size = new Size(250, 26);
            отчетПоОперациямToolStripMenuItem.Text = "Отчет по операциям (Excel)";
            отчетПоОперациямToolStripMenuItem.Click += отчетПоОперациямToolStripMenuItem_Click;

            // ✅ Подпункт 3: Отчет с диаграммой
            отчетСДиаграммойToolStripMenuItem.Name = "отчетСДиаграммойToolStripMenuItem";
            отчетСДиаграммойToolStripMenuItem.Size = new Size(250, 26);
            отчетСДиаграммойToolStripMenuItem.Text = "Отчет с диаграммой (PDF)";
            отчетСДиаграммойToolStripMenuItem.Click += отчетСДиаграммойToolStripMenuItem_Click;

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
    }
}
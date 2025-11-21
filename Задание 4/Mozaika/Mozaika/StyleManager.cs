using System.Drawing;
using System.Windows.Forms;

namespace MosaicCompany
{
    public static class StyleManager
    {
        // Цвета согласно руководству по стилю
        public static Color PrimaryBackground => Color.White;
        public static Color SecondaryBackground => Color.FromArgb(0xAB, 0xCF, 0xCE);
        public static Color AccentColor => Color.FromArgb(0x54, 0x6F, 0x94);

        // Шрифты
        public static Font MainFont => new Font("Comic Sans MS", 9);
        public static Font TitleFont => new Font("Comic Sans MS", 14, FontStyle.Bold);
        public static Font HeaderFont => new Font("Comic Sans MS", 12, FontStyle.Bold);

        // Применение стиля к форме
        public static void ApplyFormStyle(Form form)
        {
            form.BackColor = PrimaryBackground;
            form.Font = MainFont;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        // Стиль для панели заголовка
        public static void ApplyHeaderPanelStyle(Panel panel)
        {
            panel.BackColor = SecondaryBackground;
        }

        // Стиль для кнопок
        public static void ApplyButtonStyle(Button button, bool isPrimary = true)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = MainFont;

            if (isPrimary)
            {
                button.BackColor = AccentColor;
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = Color.LightGray;
                button.ForeColor = Color.Black;
            }
        }

        // Стиль для меток
        public static void ApplyLabelStyle(Label label, bool isTitle = false)
        {
            label.ForeColor = Color.Black;
            label.Font = isTitle ? TitleFont : MainFont;
        }

        // Стиль для текстовых полей
        public static void ApplyTextBoxStyle(TextBox textBox)
        {
            textBox.Font = MainFont;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        // Стиль для DataGridView
        public static void ApplyDataGridViewStyle(DataGridView dataGridView)
        {
            dataGridView.BackgroundColor = PrimaryBackground;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.Font = MainFont;
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = SecondaryBackground;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
        }
    }
}
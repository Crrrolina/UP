using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class AnalyticsForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public AnalyticsForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadSalesStatistics();
            LoadProductionStats();
            LoadPartnerStatistics();
        }

        private void ApplyStyle()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 9);
            this.Text = "Аналитика и отчеты";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            panelHeader.BackColor = Color.FromArgb(0xAB, 0xCF, 0xCE);
            lblTitle.Font = new Font("Comic Sans MS", 12, FontStyle.Bold);

            btnExportPDF.BackColor = Color.FromArgb(0x54, 0x6F, 0x94);
            btnExportPDF.ForeColor = Color.White;
            btnExportPDF.FlatStyle = FlatStyle.Flat;
            btnExportPDF.FlatAppearance.BorderSize = 0;

            btnClose.BackColor = Color.LightGray;
            btnClose.ForeColor = Color.Black;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
        }

        private void LoadSalesStatistics()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        MONTH(z.[ДатаСоздания]) as [Месяц],
                        COUNT(*) as [КоличествоЗаявок],
                        SUM(pz.[Количество] * pz.[Цена]) as [ОбщаяСумма],
                        AVG(pz.[Количество] * pz.[Цена]) as [СреднийЧек]
                    FROM [Заявки] z
                    INNER JOIN [Позиции_Заявки] pz ON z.[КодЗаявки] = pz.[КодЗаявки]
                    WHERE z.[Статус] = 'Выполнено'
                    GROUP BY MONTH(z.[ДатаСоздания])
                    ORDER BY [Месяц]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewSales.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики продаж: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductionStats()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        pr.[Тип],
                        COUNT(*) as [КоличествоПроизведено],
                        SUM(pz.[Количество]) as [ОбщееКоличество],
                        AVG(pr.[ВремяИзготовленияМинута]) as [СреднееВремяПроизводства]
                    FROM [Продукция] pr
                    INNER JOIN [Позиции_Заявки] pz ON pr.[КодПродукции] = pz.[КодПродукции]
                    INNER JOIN [Заявки] z ON pz.[КодЗаявки] = z.[КодЗаявки]
                    WHERE z.[Статус] = 'Выполнено'
                    GROUP BY pr.[Тип]
                    ORDER BY [КоличествоПроизведено] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewProduction.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики производства: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnerStatistics()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        p.[НаименованиеКомпании],
                        COUNT(z.[КодЗаявки]) as [КоличествоЗаказов],
                        SUM(pz.[Количество] * pz.[Цена]) as [ОбщаяСуммаЗаказов],
                        MAX(z.[ДатаСоздания]) as [ПоследнийЗаказ],
                        p.[Рейтинг]
                    FROM [Партнёры] p
                    LEFT JOIN [Заявки] z ON p.[КодПартнёра] = z.[КодПартнёра]
                    LEFT JOIN [Позиции_Заявки] pz ON z.[КодЗаявки] = pz.[КодЗаявки]
                    GROUP BY p.[НаименованиеКомпании], p.[Рейтинг]
                    ORDER BY [ОбщаяСуммаЗаказов] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewPartners.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики партнёров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            // В реальной системе здесь был бы экспорт в PDF
            MessageBox.Show("Функция экспорта в PDF будет реализована в следующей версии", "Информация",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class ArchiveForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public ArchiveForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadArchiveData();
            SetupFilters();
        }

        private void ApplyStyle()
        {
            StyleManager.ApplyFormStyle(this);
        }

        private void LoadArchiveData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Используем правильные статусы
                    string query = @"SELECT 
                        z.[КодЗаявки],
                        p.[НаименованиеКомпании] as [Партнёр],
                        z.[ДатаСоздания],
                        z.[Статус],
                        SUM(pz.[Количество] * pz.[Цена]) as [ОбщаяСумма],
                        COUNT(pz.[КодПозиции]) as [КоличествоПозиций]
                    FROM [Заявки] z
                    INNER JOIN [Партнёры] p ON z.[КодПартнёра] = p.[КодПартнёра]
                    INNER JOIN [Позиции_Заявки] pz ON z.[КодЗаявки] = pz.[КодЗаявки]
                    WHERE z.[Статус] IN ('Готово', 'Отменена')  
                    GROUP BY z.[КодЗаявки], p.[НаименованиеКомпании], z.[ДатаСоздания], z.[Статус]
                    ORDER BY z.[ДатаСоздания] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewArchive.DataSource = dt;
                    lblTotalCount.Text = $"Всего завершённых заявок: {dt.Rows.Count}";

                    CalculateStatistics(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки архива: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupFilters()
        {
            // Заполняем фильтры
            cmbStatusFilter.Items.AddRange(new string[] { "Все", "Выполнено", "Отменено" });
            cmbStatusFilter.SelectedIndex = 0;

            // Заполняем годы
            int currentYear = DateTime.Now.Year;
            for (int year = currentYear; year >= currentYear - 5; year--)
            {
                cmbYearFilter.Items.Add(year.ToString());
            }
            cmbYearFilter.Items.Add("Все годы");
            cmbYearFilter.SelectedIndex = 0;
        }

        private void CalculateStatistics(DataTable data)
        {
            if (data.Rows.Count == 0) return;

            decimal totalRevenue = 0;
            int completedOrders = 0;
            int canceledOrders = 0;

            foreach (DataRow row in data.Rows)
            {
                if (row["Статус"].ToString() == "Выполнено")
                {
                    totalRevenue += Convert.ToDecimal(row["ОбщаяСумма"]);
                    completedOrders++;
                }
                else if (row["Статус"].ToString() == "Отменено")
                {
                    canceledOrders++;
                }
            }

            lblStatistics.Text = $"Статистика: Выполнено - {completedOrders}, " +
                               $"Отменено - {canceledOrders}, " +
                               $"Общий доход: {totalRevenue:C2}";
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            try
            {
                string statusFilter = cmbStatusFilter.SelectedItem.ToString();
                string yearFilter = cmbYearFilter.SelectedItem.ToString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                                z.[КодЗаявки],
                                p.[НаименованиеКомпании] as [Партнёр],
                                z.[ДатаСоздания],
                                z.[ДатаЗавершения],
                                z.[Статус],
                                SUM(pz.[Количество] * pz.[Цена]) as [ОбщаяСумма],
                                COUNT(pz.[КодПозиции]) as [КоличествоПозиций]
                            FROM [Заявки] z
                            INNER JOIN [Партнёры] p ON z.[КодПартнёра] = p.[КодПартнёра]
                            INNER JOIN [Позиции_Заявки] pz ON z.[КодЗаявки] = pz.[КодЗаявки]
                            WHERE 1=1";

                    if (statusFilter != "Все")
                    {
                        query += " AND z.[Статус] = @Status";
                    }

                    if (yearFilter != "Все годы")
                    {
                        query += " AND YEAR(z.[ДатаЗавершения]) = @Year";
                    }

                    query += " GROUP BY z.[КодЗаявки], p.[НаименованиеКомпании], z.[ДатаСоздания], " +
                            "z.[ДатаЗавершения], z.[Статус] " +
                            "ORDER BY z.[ДатаЗавершения] DESC";

                    SqlCommand command = new SqlCommand(query, connection);

                    if (statusFilter != "Все")
                    {
                        command.Parameters.AddWithValue("@Status", statusFilter);
                    }

                    if (yearFilter != "Все годы")
                    {
                        command.Parameters.AddWithValue("@Year", Convert.ToInt32(yearFilter));
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewArchive.DataSource = dt;
                    lblTotalCount.Text = $"Найдено заявок: {dt.Rows.Count}";
                    CalculateStatistics(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridViewArchive.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Экспорт архива";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Простой экспорт в CSV
                    if (saveFileDialog.FilterIndex == 1)
                    {
                        ExportToCsv(dataGridViewArchive, saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Данные экспортированы в: {saveFileDialog.FileName}", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(DataGridView dataGrid, string filename)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filename, false, System.Text.Encoding.UTF8))
            {
                // Заголовки
                for (int i = 0; i < dataGrid.Columns.Count; i++)
                {
                    writer.Write(dataGrid.Columns[i].HeaderText);
                    writer.Write(i < dataGrid.Columns.Count - 1 ? ";" : "");
                }
                writer.WriteLine();

                // Данные
                foreach (DataGridViewRow row in dataGrid.Rows)
                {
                    for (int i = 0; i < dataGrid.Columns.Count; i++)
                    {
                        writer.Write(row.Cells[i].Value?.ToString());
                        writer.Write(i < dataGrid.Columns.Count - 1 ? ";" : "");
                    }
                    writer.WriteLine();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewArchive_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewArchive.Columns[e.ColumnIndex].Name == "Статус" && e.Value != null)
            {
                if (e.Value.ToString() == "Выполнено")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                }
                else if (e.Value.ToString() == "Отменено")
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                }
            }
        }
    }
}
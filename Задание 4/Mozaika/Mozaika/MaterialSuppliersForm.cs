using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class MaterialSuppliersForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";
        private int materialId;
        private string materialName;

        public MaterialSuppliersForm(int materialId, string materialName)
        {
            InitializeComponent();
            this.materialId = materialId;
            this.materialName = materialName;
            ApplyStyle();
            LoadMaterialSuppliers();
        }

        private void ApplyStyle()
        {
            StyleManager.ApplyFormStyle(this);
        }

        private void LoadMaterialSuppliers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Модуль 4: Запрос с информацией о поставщиках материала
                    string query = @"SELECT 
                        p.[КодПоставщика],
                        p.[Наименование] as [Поставщик],
                        p.[ТипПоставщика] as [Тип],
                        p.[Рейтинг] as [Рейтинг],
                        p.[Телефон],
                        p.[Email],
                        MIN(ps.[ДатаПоставки]) as [НачалоСотрудничества]
                    FROM [Поставщики] p
                    INNER JOIN [Поставки] ps ON p.[КодПоставщика] = ps.[КодПоставщика]
                    INNER JOIN [МатериалыПоставки] mp ON ps.[КодПоставки] = mp.[КодПоставки]
                    WHERE mp.[КодМатериала] = @MaterialId
                    GROUP BY p.[КодПоставщика], p.[Наименование], p.[ТипПоставщика], 
                             p.[Рейтинг], p.[Телефон], p.[Email]
                    ORDER BY p.[Рейтинг] DESC";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MaterialId", materialId);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewSuppliers.DataSource = dt;
                    lblTitle.Text = $"Поставщики материала: {materialName}";
                    lblSuppliersCount.Text = $"Найдено поставщиков: {dt.Rows.Count}";

                    if (dt.Rows.Count == 0)
                    {
                        // Альтернативная загрузка - все поставщики, которые поставляют материалы
                        LoadAllMaterialSuppliers();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Message.Contains("Недопустимое имя объекта"))
                {
                    // Если таблицы не существуют, загружаем всех поставщиков
                    LoadAllSuppliers();
                }
                else
                {
                    MessageBox.Show($"Ошибка загрузки поставщиков: {sqlEx.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllMaterialSuppliers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        p.[КодПоставщика],
                        p.[Наименование] as [Поставщик],
                        p.[ТипПоставщика] as [Тип],
                        p.[Рейтинг] as [Рейтинг],
                        p.[Телефон],
                        p.[Email]
                    FROM [Поставщики] p
                    ORDER BY p.[Рейтинг] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewSuppliers.DataSource = dt;
                    lblTitle.Text = $"Все поставщики (материал: {materialName})";
                    lblSuppliersCount.Text = $"Всего поставщиков: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllSuppliers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        [КодПоставщика],
                        [Наименование] as [Поставщик],
                        [ТипПоставщика] as [Тип],
                        [Рейтинг],
                        [Телефон],
                        [Email]
                    FROM [Поставщики]
                    ORDER BY [Рейтинг] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewSuppliers.DataSource = dt;
                    lblTitle.Text = $"Поставщики (базовый список)";
                    lblSuppliersCount.Text = $"Всего поставщиков: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки базового списка поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewSuppliers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewSuppliers.Columns[e.ColumnIndex].Name == "Рейтинг" && e.Value != null)
            {
                decimal rating = Convert.ToDecimal(e.Value);
                if (rating >= 4.5m)
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (rating >= 3.5m)
                {
                    e.CellStyle.BackColor = Color.LightYellow;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (rating < 2.5m)
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }
    }
}
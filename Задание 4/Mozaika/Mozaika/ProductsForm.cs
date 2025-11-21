using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class ProductsForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public ProductsForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadProducts();
        }

        private void ApplyStyle()
        {
            StyleManager.ApplyFormStyle(this);
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                                [КодПродукции], 
                                [Артикул], 
                                [Наименование], 
                                [Тип],
                                [МинимальнаяЦенаПартнёра], 
                                [Себестоимость], 
                                [ВремяИзготовленияМинута]
                         FROM [Продукция]
                         ORDER BY [Наименование]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewProducts.DataSource = dt;
                    lblCount.Text = $"Всего продукции: {dt.Rows.Count}";

                    // Форматирование столбцов
                    FormatDataGridViewColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridViewColumns()
        {
            if (dataGridViewProducts.Columns.Contains("МинимальнаяЦенаПартнёра"))
            {
                dataGridViewProducts.Columns["МинимальнаяЦенаПартнёра"].DefaultCellStyle.Format = "C2";
                dataGridViewProducts.Columns["МинимальнаяЦенаПартнёра"].HeaderText = "Цена партнёра";
            }

            if (dataGridViewProducts.Columns.Contains("Себестоимость"))
            {
                dataGridViewProducts.Columns["Себестоимость"].DefaultCellStyle.Format = "C2";
            }

            if (dataGridViewProducts.Columns.Contains("ВремяИзготовленияМинута"))
            {
                dataGridViewProducts.Columns["ВремяИзготовленияМинута"].HeaderText = "Время изготовления (мин)";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Подсветка выгодных позиций
            if (dataGridViewProducts.Columns[e.ColumnIndex].Name == "Себестоимость" && e.Value != null)
            {
                decimal cost = Convert.ToDecimal(e.Value);
                if (cost < 1000)
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                }
            }
        }
    }
}
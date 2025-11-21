using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class CalculationForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public CalculationForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadProductsAndMaterials();
        }

        private void ApplyStyle()
        {
            StyleManager.ApplyFormStyle(this);
        }

        private void LoadProductsAndMaterials()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Загрузка типов продукции
                    string productsQuery = @"SELECT [КодПродукции], [Наименование] FROM [Продукция]";
                    SqlDataAdapter productsAdapter = new SqlDataAdapter(productsQuery, connection);
                    DataTable productsTable = new DataTable();
                    productsAdapter.Fill(productsTable);

                    cmbProductType.DataSource = productsTable;
                    cmbProductType.DisplayMember = "Наименование";
                    cmbProductType.ValueMember = "КодПродукции";

                    // Загрузка типов материалов
                    string materialsQuery = @"SELECT [КодМатериала], [Наименование] FROM [Материалы]";
                    SqlDataAdapter materialsAdapter = new SqlDataAdapter(materialsQuery, connection);
                    DataTable materialsTable = new DataTable();
                    materialsAdapter.Fill(materialsTable);

                    cmbMaterialType.DataSource = materialsTable;
                    cmbMaterialType.DisplayMember = "Наименование";
                    cmbMaterialType.ValueMember = "КодМатериала";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Реальный расчет на основе данных из базы
        public int CalculateProductQuantity(int productTypeId, int materialTypeId, int rawMaterialAmount,
                                  double materialLossPercentage)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Пробуем получить данные из базы
                    string query = @"
                SELECT 
                    ISNULL(p.[ПлощадьМ2], 0.1) as ProductArea,
                    ISNULL(p.[КоэффициентСложности], 1.0) as ComplexityCoefficient,
                    ISNULL(m.[ПлотностьГраммНаМ2], 1000) as MaterialDensity,
                    ISNULL(sp.[КоличествоМатериала], 0.5) as MaterialRequired
                FROM [Продукция] p
                CROSS JOIN [Материалы] m
                LEFT JOIN [Состав_Продукции] sp ON p.[КодПродукции] = sp.[КодПродукции] AND m.[КодМатериала] = sp.[КодМатериала]
                WHERE p.[КодПродукции] = @ProductId AND m.[КодМатериала] = @MaterialId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ProductId", productTypeId);
                    command.Parameters.AddWithValue("@MaterialId", materialTypeId);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        double productArea = Convert.ToDouble(reader["ProductArea"]);
                        double complexityCoefficient = Convert.ToDouble(reader["ComplexityCoefficient"]);
                        double materialDensity = Convert.ToDouble(reader["MaterialDensity"]);
                        double materialRequired = Convert.ToDouble(reader["MaterialRequired"]);

                        // Расчет материала на одну единицу продукции
                        double materialPerUnit = (productArea * materialDensity / 1000 * complexityCoefficient + materialRequired)
                                               * (1 + materialLossPercentage / 100);

                        // Расчет количества продукции
                        int productQuantity = (int)(rawMaterialAmount / materialPerUnit);

                        return productQuantity > 0 ? productQuantity : 0;
                    }
                    else
                    {
                        // Если данных нет, используем упрощенный расчет
                        double materialPerUnit = 1.0 * (1 + materialLossPercentage / 100);
                        return (int)(rawMaterialAmount / materialPerUnit);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета: {ex.Message}\nИспользуется упрощенный расчет.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Упрощенный расчет при ошибке
                double materialPerUnit = 1.0 * (1 + materialLossPercentage / 100);
                return (int)(rawMaterialAmount / materialPerUnit);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProductType.SelectedValue == null || cmbMaterialType.SelectedValue == null)
                {
                    MessageBox.Show("Выберите тип продукции и материал", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Получение данных из формы
                int productTypeId;
                int materialTypeId;

                // Безопасное приведение типов
                if (cmbProductType.SelectedValue is int)
                    productTypeId = (int)cmbProductType.SelectedValue;
                else
                    productTypeId = Convert.ToInt32(cmbProductType.SelectedValue);

                if (cmbMaterialType.SelectedValue is int)
                    materialTypeId = (int)cmbMaterialType.SelectedValue;
                else
                    materialTypeId = Convert.ToInt32(cmbMaterialType.SelectedValue);

                int rawMaterialAmount = (int)numRawMaterialAmount.Value;
                double lossPercentage = (double)numLossPercentage.Value;

                // Упрощенный расчет
                double materialPerUnit = 20.0; // 20 единиц на изделие
                double totalMaterialNeeded = materialPerUnit * (1 + lossPercentage / 100);
                int result = (int)(rawMaterialAmount / totalMaterialNeeded);

                // Вывод результата
                if (result <= 0)
                {
                    lblResult.Text = "Недостаточно сырья для производства";
                    lblResult.ForeColor = Color.Orange;
                }
                else
                {
                    lblResult.Text = $"Можно произвести: {result} единиц продукции";
                    lblResult.ForeColor = Color.Green;
                    lblDetails.Text = $"Расход материала: {totalMaterialNeeded:F2} ед. на изделие";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ДОБАВЛЕННЫЕ МЕТОДЫ ДЛЯ ОБРАБОТКИ СОБЫТИЙ:

        private void cmbProductType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCalculationPreview();
        }

        private void cmbMaterialType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCalculationPreview();
        }

        private void numRawMaterialAmount_ValueChanged(object sender, EventArgs e)
        {
            UpdateCalculationPreview();
        }

        private void UpdateCalculationPreview()
        {
            if (cmbProductType.SelectedValue != null && cmbMaterialType.SelectedValue != null)
            {
                lblPreview.Text = "";
                lblPreview.ForeColor = Color.Blue;
            }
        }
    }
}
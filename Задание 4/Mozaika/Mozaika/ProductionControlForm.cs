using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class ProductionControlForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public ProductionControlForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadProductionOrders();
            LoadMaterialsStock();
        }

        private void ApplyStyle()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 9);
            this.Text = "Управление производством";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            panelHeader.BackColor = Color.FromArgb(0xAB, 0xCF, 0xCE);
            lblTitle.Font = new Font("Comic Sans MS", 12, FontStyle.Bold);

            btnStartProduction.BackColor = Color.FromArgb(0x54, 0x6F, 0x94);
            btnStartProduction.ForeColor = Color.White;
            btnStartProduction.FlatStyle = FlatStyle.Flat;
            btnStartProduction.FlatAppearance.BorderSize = 0;

            btnCompleteProduction.BackColor = Color.LightGreen;
            btnCompleteProduction.ForeColor = Color.Black;
            btnCompleteProduction.FlatStyle = FlatStyle.Flat;
            btnCompleteProduction.FlatAppearance.BorderSize = 0;

            btnClose.BackColor = Color.LightGray;
            btnClose.ForeColor = Color.Black;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
        }

        private void LoadProductionOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        z.[КодЗаявки],
                        p.[НаименованиеКомпании] as [Партнёр],
                        pr.[Наименование] as [Продукция],
                        pz.[Количество],
                        z.[ДатаСоздания],
                        z.[Статус]
                    FROM [Заявки] z
                    INNER JOIN [Партнёры] p ON z.[КодПартнёра] = p.[КодПартнёра]
                    INNER JOIN [Позиции_Заявки] pz ON z.[КодЗаявки] = pz.[КодЗаявки]
                    INNER JOIN [Продукция] pr ON pz.[КодПродукции] = pr.[КодПродукции]
                    WHERE z.[Статус] IN ('Ожидает подтверждения', 'В производстве')
                    ORDER BY z.[ДатаСоздания]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewProduction.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterialsStock()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        m.[Наименование],
                        m.[Тип],
                        om.[Количество] as [НаСкладе],
                        m.[МинимальноеКоличество]
                    FROM [Материалы] m
                    LEFT JOIN [Остатки_Материалов] om ON m.[КодМатериала] = om.[КодМатериала]
                    ORDER BY m.[Наименование]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewMaterials.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartProduction_Click(object sender, EventArgs e)
        {
            if (dataGridViewProduction.CurrentRow != null)
            {
                int orderId = Convert.ToInt32(dataGridViewProduction.CurrentRow.Cells["КодЗаявки"].Value);
                string status = dataGridViewProduction.CurrentRow.Cells["Статус"].Value.ToString();

                if (status == "Ожидает подтверждения")
                {
                    if (CheckMaterialsAvailability(orderId))
                    {
                        UpdateOrderStatus(orderId, "В производстве");
                        ReserveMaterials(orderId);
                        MessageBox.Show("Производство запущено!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProductionOrders();
                        LoadMaterialsStock();
                    }
                    else
                    {
                        MessageBox.Show("Недостаточно материалов для производства", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Заявка уже в производстве", "Информация",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для запуска производства", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool CheckMaterialsAvailability(int orderId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        sp.[КодМатериала],
                        sp.[Количество] as [Требуется],
                        ISNULL(om.[Количество], 0) as [НаСкладе]
                    FROM [Состав_Продукции] sp
                    INNER JOIN [Позиции_Заявки] pz ON sp.[КодПродукции] = pz.[КодПродукции]
                    INNER JOIN [Заявки] z ON pz.[КодЗаявки] = z.[КодЗаявки]
                    LEFT JOIN [Остатки_Материалов] om ON sp.[КодМатериала] = om.[КодМатериала]
                    WHERE z.[КодЗаявки] = @OrderId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        int required = Convert.ToInt32(reader["Требуется"]);
                        int available = Convert.ToInt32(reader["НаСкладе"]);

                        if (available < required)
                        {
                            reader.Close();
                            return false;
                        }
                    }
                    reader.Close();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private void ReserveMaterials(int orderId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        string query = @"UPDATE om
                                SET om.[Количество] = om.[Количество] - sp.[Количество]
                                FROM [Остатки_Материалов] om
                                INNER JOIN [Состав_Продукции] sp ON om.[КодМатериала] = sp.[КодМатериала]
                                INNER JOIN [Позиции_Заявки] pz ON sp.[КодПродукции] = pz.[КодПродукции]
                                WHERE pz.[КодЗаявки] = @OrderId";

                        SqlCommand command = new SqlCommand(query, connection, transaction);
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка резервирования материалов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE [Заявки] SET [Статус] = @Status WHERE [КодЗаявки] = @OrderId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статуса: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompleteProduction_Click(object sender, EventArgs e)
        {
            if (dataGridViewProduction.CurrentRow != null)
            {
                int orderId = Convert.ToInt32(dataGridViewProduction.CurrentRow.Cells["КодЗаявки"].Value);
                UpdateOrderStatus(orderId, "Готово к отгрузке");
                MessageBox.Show("Производство завершено!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductionOrders();
            }
            else
            {
                MessageBox.Show("Выберите заявку для завершения", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewMaterials_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewMaterials.Columns[e.ColumnIndex].Name == "НаСкладе" && e.Value != null)
            {
                int stock = Convert.ToInt32(e.Value);
                int minStock = Convert.ToInt32(dataGridViewMaterials.Rows[e.RowIndex].Cells["МинимальноеКоличество"].Value);

                if (stock < minStock)
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                }
                else if (stock < minStock * 2)
                {
                    e.CellStyle.BackColor = Color.LightYellow;
                }
            }
        }
    }
}
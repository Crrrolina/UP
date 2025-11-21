using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class DeliveryForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public DeliveryForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadReadyOrders();
            LoadDeliveryMethods();
        }

        private void ApplyStyle()
        {
            StyleManager.ApplyFormStyle(this);
        }

        private void LoadReadyOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Используем правильные статусы
                    string query = @"SELECT 
                        z.[КодЗаявки],
                        p.[НаименованиеКомпании] as [Партнёр],
                        p.[Телефон],
                        z.[ДатаСоздания],
                        SUM(pz.[Количество] * pz.[Цена]) as [Сумма],
                        z.[Статус]
                    FROM [Заявки] z
                    INNER JOIN [Партнёры] p ON z.[КодПартнёра] = p.[КодПартнёра]
                    INNER JOIN [Позиции_Заявки] pz ON z.[КодЗаявки] = pz.[КодЗаявки]
                    WHERE z.[Статус] IN ('Готово', 'В производстве')  
                    GROUP BY z.[КодЗаявки], p.[НаименованиеКомпании], p.[Телефон], 
                             z.[ДатаСоздания], z.[Статус]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewDeliveries.DataSource = dt;
                    lblOrdersCount.Text = $"Заказов готово к отгрузке: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDeliveryMethods()
        {
            cmbDeliveryMethod.Items.AddRange(new string[] {
                "Самовывоз",
                "Курьерская доставка",
                "Транспортная компания",
                "Почта России"
            });
            cmbDeliveryMethod.SelectedIndex = 0;
        }

        private void btnOrganizeDelivery_Click(object sender, EventArgs e)
        {
            if (dataGridViewDeliveries.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для организации доставки", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int orderId = Convert.ToInt32(dataGridViewDeliveries.CurrentRow.Cells["КодЗаявки"].Value);
                string deliveryMethod = cmbDeliveryMethod.Text;
                DateTime plannedDate = dtpDeliveryDate.Value;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO [Доставки] ([КодЗаявки], [МетодДоставки], [ПланируемаяДата], [Статус])
                        VALUES (@OrderId, @Method, @PlannedDate, 'Запланирована');
                        
                        UPDATE [Заявки] SET [Статус] = 'В доставке' 
                        WHERE [КодЗаявки] = @OrderId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    command.Parameters.AddWithValue("@Method", deliveryMethod);
                    command.Parameters.AddWithValue("@PlannedDate", plannedDate);

                    connection.Open();
                    command.ExecuteNonQuery();

                    MessageBox.Show($"Доставка для заказа №{orderId} организована!\n" +
                                  $"Метод: {deliveryMethod}\n" +
                                  $"Дата: {plannedDate:dd.MM.yyyy}", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadReadyOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка организации доставки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompleteDelivery_Click(object sender, EventArgs e)
        {
            if (dataGridViewDeliveries.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для завершения доставки", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int orderId = Convert.ToInt32(dataGridViewDeliveries.CurrentRow.Cells["КодЗаявки"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE [Доставки] SET [Статус] = 'Завершена', [ФактическаяДата] = @ActualDate
                        WHERE [КодЗаявки] = @OrderId;
                        
                        UPDATE [Заявки] SET [Статус] = 'Выполнено' 
                        WHERE [КодЗаявки] = @OrderId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    command.Parameters.AddWithValue("@ActualDate", DateTime.Now);

                    connection.Open();
                    command.ExecuteNonQuery();

                    MessageBox.Show($"Доставка заказа №{orderId} завершена!", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadReadyOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка завершения доставки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewDeliveries_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dataGridViewDeliveries.CurrentRow != null;
            btnOrganizeDelivery.Enabled = hasSelection;
            btnCompleteDelivery.Enabled = hasSelection;
        }
    }
}
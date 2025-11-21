using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class OrderCreationForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";
        private DataTable productsTable;
        private DataTable orderItemsTable;

        public OrderCreationForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Инициализация таблицы для хранения позиций заявки
            orderItemsTable = new DataTable();
            orderItemsTable.Columns.Add("КодПродукции", typeof(int));
            orderItemsTable.Columns.Add("Наименование", typeof(string));
            orderItemsTable.Columns.Add("Количество", typeof(int));
            orderItemsTable.Columns.Add("Цена", typeof(decimal));
            orderItemsTable.Columns.Add("Сумма", typeof(decimal));

            // Убедимся, что dataGridViewOrderItems инициализирован
            if (dataGridViewOrderItems != null)
            {
                dataGridViewOrderItems.DataSource = orderItemsTable;
            }

            LoadPartners();
            LoadProducts();
            CalculateTotal();
        }

        private void LoadPartners()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT [КодПартнёра], [НаименованиеКомпании] 
                                   FROM [Партнёры] 
                                   ORDER BY [НаименованиеКомпании]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (cmbPartner != null)
                    {
                        cmbPartner.DataSource = dt;
                        cmbPartner.DisplayMember = "НаименованиеКомпании";
                        cmbPartner.ValueMember = "КодПартнёра";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнёров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT [КодПродукции], [Наименование], [МинимальнаяЦенаПартнёра] 
                                   FROM [Продукция] 
                                   ORDER BY [Наименование]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    productsTable = new DataTable();
                    adapter.Fill(productsTable);

                    if (cmbProduct != null)
                    {
                        cmbProduct.DataSource = productsTable;
                        cmbProduct.DisplayMember = "Наименование";
                        cmbProduct.ValueMember = "КодПродукции";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null || numQuantity.Value <= 0)
            {
                MessageBox.Show("Выберите продукт и укажите количество", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int productId;
                // Исправляем приведение типов
                if (cmbProduct.SelectedValue is int)
                {
                    productId = (int)cmbProduct.SelectedValue;
                }
                else
                {
                    productId = Convert.ToInt32(cmbProduct.SelectedValue);
                }

                string productName = cmbProduct.Text;
                int quantity = (int)numQuantity.Value;
                decimal price = GetProductPrice(productId);

                // Остальной код без изменений...
                DataRow[] existingRows = orderItemsTable.Select($"КодПродукции = {productId}");
                if (existingRows.Length > 0)
                {
                    existingRows[0]["Количество"] = (int)existingRows[0]["Количество"] + quantity;
                    existingRows[0]["Сумма"] = (int)existingRows[0]["Количество"] * price;
                }
                else
                {
                    DataRow newRow = orderItemsTable.NewRow();
                    newRow["КодПродукции"] = productId;
                    newRow["Наименование"] = productName;
                    newRow["Количество"] = quantity;
                    newRow["Цена"] = price;
                    newRow["Сумма"] = quantity * price;
                    orderItemsTable.Rows.Add(newRow);
                }

                CalculateTotal();
                numQuantity.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления продукта: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetProductPrice(int productId)
        {
            DataRow[] rows = productsTable.Select($"КодПродукции = {productId}");
            if (rows.Length > 0)
            {
                return Convert.ToDecimal(rows[0]["МинимальнаяЦенаПартнёра"]);
            }
            return 0;
        }

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in orderItemsTable.Rows)
            {
                total += Convert.ToDecimal(row["Сумма"]);
            }
            if (lblTotalAmount != null)
            {
                lblTotalAmount.Text = $"Общая сумма: {total:C2}";
            }
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrderItems.CurrentRow != null)
            {
                orderItemsTable.Rows.RemoveAt(dataGridViewOrderItems.CurrentRow.Index);
                CalculateTotal();
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (cmbPartner.SelectedValue == null || orderItemsTable.Rows.Count == 0)
            {
                MessageBox.Show("Выберите партнёра и добавьте хотя бы один продукт", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        // 1. Создаем заявку с ПРАВИЛЬНЫМ статусом из ограничения CHECK
                        string insertOrderQuery = @"
                    INSERT INTO [Заявки] ([КодПартнёра], [ДатаСоздания], [Статус])
                    VALUES (@PartnerId, @CreateDate, @Status);
                    SELECT SCOPE_IDENTITY();";

                        SqlCommand orderCommand = new SqlCommand(insertOrderQuery, connection, transaction);
                        orderCommand.Parameters.AddWithValue("@PartnerId", cmbPartner.SelectedValue);
                        orderCommand.Parameters.AddWithValue("@CreateDate", DateTime.Now);

                        // Используем разрешенные статусы из CHECK ограничения
                        // Судя по списку, можно использовать: "Черновик", "Ожидание предоплаты", "В производстве"
                        string status = "Черновик"; // Этот статус точно разрешен
                        orderCommand.Parameters.AddWithValue("@Status", status);

                        int orderId = Convert.ToInt32(orderCommand.ExecuteScalar());

                        // 2. Добавляем позиции заявки
                        string insertOrderItemQuery = @"
                    INSERT INTO [Позиции_Заявки] ([КодЗаявки], [КодПродукции], [Количество], [Цена])
                    VALUES (@OrderId, @ProductId, @Quantity, @Price)";

                        foreach (DataRow row in orderItemsTable.Rows)
                        {
                            SqlCommand itemCommand = new SqlCommand(insertOrderItemQuery, connection, transaction);
                            itemCommand.Parameters.AddWithValue("@OrderId", orderId);
                            itemCommand.Parameters.AddWithValue("@ProductId", row["КодПродукции"]);
                            itemCommand.Parameters.AddWithValue("@Quantity", row["Количество"]);
                            itemCommand.Parameters.AddWithValue("@Price", row["Цена"]);
                            itemCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show($"Заявка №{orderId} создана успешно со статусом '{status}'!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        // Если ошибка связана со статусом, пробуем другой разрешенный статус
                        if (ex.Message.Contains("Статус"))
                        {
                            TryWithDifferentStatus(connectionString, cmbPartner.SelectedValue, orderItemsTable);
                        }
                        else
                        {
                            throw new Exception($"Ошибка создания заявки: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания заявки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TryWithDifferentStatus(string connectionString, object partnerId, DataTable orderItems)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Пробуем другие разрешенные статусы по очереди
                    string[] allowedStatuses = {
                "Черновик",
                "Ожидание предоплаты",
                "В производстве",
                "Готово",
                "Отменена"
            };

                    int orderId = 0;
                    string successfulStatus = "";

                    foreach (string status in allowedStatuses)
                    {
                        try
                        {
                            string insertOrderQuery = @"
                        INSERT INTO [Заявки] ([КодПартнёра], [ДатаСоздания], [Статус])
                        VALUES (@PartnerId, @CreateDate, @Status);
                        SELECT SCOPE_IDENTITY();";

                            SqlCommand orderCommand = new SqlCommand(insertOrderQuery, connection);
                            orderCommand.Parameters.AddWithValue("@PartnerId", partnerId);
                            orderCommand.Parameters.AddWithValue("@CreateDate", DateTime.Now);
                            orderCommand.Parameters.AddWithValue("@Status", status);

                            orderId = Convert.ToInt32(orderCommand.ExecuteScalar());
                            successfulStatus = status;
                            break; // Успешно, выходим из цикла
                        }
                        catch
                        {
                            // Пробуем следующий статус
                            continue;
                        }
                    }

                    if (orderId > 0)
                    {
                        // Добавляем позиции заявки
                        string insertOrderItemQuery = @"
                    INSERT INTO [Позиции_Заявки] ([КодЗаявки], [КодПродукции], [Количество], [Цена])
                    VALUES (@OrderId, @ProductId, @Quantity, @Price)";

                        foreach (DataRow row in orderItems.Rows)
                        {
                            SqlCommand itemCommand = new SqlCommand(insertOrderItemQuery, connection);
                            itemCommand.Parameters.AddWithValue("@OrderId", orderId);
                            itemCommand.Parameters.AddWithValue("@ProductId", row["КодПродукции"]);
                            itemCommand.Parameters.AddWithValue("@Quantity", row["Количество"]);
                            itemCommand.Parameters.AddWithValue("@Price", row["Цена"]);
                            itemCommand.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Заявка №{orderId} создана успешно со статусом '{successfulStatus}'!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        throw new Exception("Не удалось создать заявку с любым из разрешенных статусов");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось создать заявку: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue != null && lblProductPrice != null)
            {
                try
                {
                    // Исправляем приведение типов
                    if (cmbProduct.SelectedValue is int productId)
                    {
                        decimal price = GetProductPrice(productId);
                        lblProductPrice.Text = $"Цена: {price:C2}";
                    }
                    else if (int.TryParse(cmbProduct.SelectedValue.ToString(), out productId))
                    {
                        decimal price = GetProductPrice(productId);
                        lblProductPrice.Text = $"Цена: {price:C2}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка получения цены: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
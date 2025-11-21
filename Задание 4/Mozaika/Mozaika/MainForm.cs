using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class MainForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";
        private string currentUserRole;
        private string currentUserName;
        private int currentUserId;

        public MainForm()
        {
            InitializeComponent();
            ShowLoginForm();
        }

        private void ShowLoginForm()
        {
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                currentUserRole = loginForm.UserRole;
                currentUserName = loginForm.UserName;
                currentUserId = loginForm.UserId;
                InitializeMainInterface();
            }
            else
            {
                Application.Exit();
            }
        }

        private void InitializeMainInterface()
        {
            LoadMaterials();
            LoadRecentOrders();
            UpdateUserInfo();
            SetupRoleBasedAccess();
        }

        private void UpdateUserInfo()
        {
            lblUserInfo.Text = $"{currentUserName} ({currentUserRole})";
            lblTitle.Text = $"Компания «Мозаика» - {currentUserRole}";
        }

        private void SetupRoleBasedAccess()
        {
            // Скрываем/показываем элементы согласно схеме ролей
            btnPartners.Visible = currentUserRole == "Менеджер" || currentUserRole == "Администратор";
            btnProducts.Visible = currentUserRole == "Менеджер" || currentUserRole == "Партнёр" || currentUserRole == "Мастер" || currentUserRole == "Администратор" || currentUserRole == "Аналитик";
            btnCalculate.Visible = currentUserRole == "Менеджер" || currentUserRole == "Мастер" || currentUserRole == "Сотрудник склада" || currentUserRole == "Администратор";
            btnSuppliers.Visible = currentUserRole == "Менеджер" || currentUserRole == "Мастер" || currentUserRole == "Сотрудник склада" || currentUserRole == "Администратор";
            btnCreateOrder.Visible = currentUserRole == "Партнёр" || currentUserRole == "Менеджер" || currentUserRole == "Администратор";
            btnProduction.Visible = currentUserRole == "Мастер" || currentUserRole == "Администратор";
            btnAnalytics.Visible = currentUserRole == "Аналитик" || currentUserRole == "Администратор";

            // Новые кнопки
            if (btnManageEmployees != null)
                btnManageEmployees.Visible = currentUserRole == "Администратор";
            if (btnDelivery != null)
                btnDelivery.Visible = currentUserRole == "Менеджер" || currentUserRole == "Администратор";
            if (btnArchiveOrders != null)
                btnArchiveOrders.Visible = currentUserRole == "Менеджер" || currentUserRole == "Администратор";

            // Управление вкладками
            if (currentUserRole == "Партнёр")
            {
                tabControl.TabPages.Remove(tabMaterials);
            }
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT [КодМатериала], [Наименование], [Тип], 
                                   [ЕдиницаИзмерения], [Стоимость], [КоличествоНаСкладе]
                            FROM [Материалы] 
                            ORDER BY [Наименование]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewMaterials.DataSource = dt;
                    lblMaterialsCount.Text = $"Всего материалов: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT TOP 10 
                        z.[КодЗаявки],
                        p.[НаименованиеКомпании] as [Партнёр],
                        z.[ДатаСоздания],
                        z.[Статус]
                    FROM [Заявки] z
                    LEFT JOIN [Партнёры] p ON z.[КодПартнёра] = p.[КодПартнёра]
                    ORDER BY z.[ДатаСоздания] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewOrders.DataSource = dt;
                    lblOrdersCount.Text = $"Последние заявки: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ОБРАБОТЧИКИ СОБЫТИЙ - ТОЛЬКО ОДИН РАЗ КАЖДЫЙ

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.CurrentRow != null)
            {
                int materialId = Convert.ToInt32(dataGridViewMaterials.CurrentRow.Cells["КодМатериала"].Value);
                string materialName = dataGridViewMaterials.CurrentRow.Cells["Наименование"].Value.ToString();
                MaterialSuppliersForm suppliersForm = new MaterialSuppliersForm(materialId, materialName);
                suppliersForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите материал из списка", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculationForm calcForm = new CalculationForm();
            calcForm.ShowDialog();
        }

        private void btnPartners_Click(object sender, EventArgs e)
        {
            PartnersForm partnersForm = new PartnersForm();
            partnersForm.ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductsForm productsForm = new ProductsForm();
            productsForm.ShowDialog();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            OrderCreationForm orderForm = new OrderCreationForm();
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                LoadRecentOrders();
            }
        }

        private void btnProduction_Click(object sender, EventArgs e)
        {
            ProductionControlForm productionForm = new ProductionControlForm();
            productionForm.ShowDialog();
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            AnalyticsForm analyticsForm = new AnalyticsForm();
            analyticsForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ShowLoginForm();
            }
        }

        // НОВЫЕ ОБРАБОТЧИКИ - ЕСЛИ ЕЩЕ НЕТ
        private void btnManageEmployees_Click(object sender, EventArgs e)
        {
            EmployeesForm employeesForm = new EmployeesForm();
            employeesForm.ShowDialog();
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            DeliveryForm deliveryForm = new DeliveryForm();
            deliveryForm.ShowDialog();
        }

        private void btnArchiveOrders_Click(object sender, EventArgs e)
        {
            ArchiveForm archiveForm = new ArchiveForm();
            archiveForm.ShowDialog();
        }

        private void dataGridViewMaterials_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewMaterials.Columns[e.ColumnIndex].Name == "КоличествоНаСкладе" && e.Value != null)
            {
                if (Convert.ToDecimal(e.Value) < 50)
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void dataGridViewMaterials_SelectionChanged(object sender, EventArgs e)
        {
            btnSuppliers.Enabled = dataGridViewMaterials.CurrentRow != null;
        }
    }
}
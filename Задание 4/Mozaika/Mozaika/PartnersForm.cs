using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace MosaicCompany
{
    public partial class PartnersForm : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Мозаика_Шиманская;Integrated Security=True";

        public PartnersForm()
        {
            InitializeComponent();
            ApplyStyle();
            LoadPartners();
        }

        private void ApplyStyle()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 9);
            this.Text = "Партнёры компании";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            panelHeader.BackColor = Color.FromArgb(0xAB, 0xCF, 0xCE);
            lblTitle.Font = new Font("Comic Sans MS", 12, FontStyle.Bold);

            btnClose.BackColor = Color.FromArgb(0x54, 0x6F, 0x94);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
        }

        private void LoadPartners()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT [КодПартнёра], [НаименованиеКомпании], [ТипПартнёра], 
                                   [Телефон], [Email], [Рейтинг]
                            FROM [Партнёры]
                            ORDER BY [Рейтинг] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewPartners.DataSource = dt;
                    lblCount.Text = $"Всего партнёров: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнёров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
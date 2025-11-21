namespace MosaicCompany
{
    partial class AnalyticsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dataGridViewSales;
        private System.Windows.Forms.DataGridView dataGridViewProduction;
        private System.Windows.Forms.DataGridView dataGridViewPartners;
        private System.Windows.Forms.Button btnExportPDF;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControlAnalytics;
        private System.Windows.Forms.TabPage tabPageSales;
        private System.Windows.Forms.TabPage tabPageProduction;
        private System.Windows.Forms.TabPage tabPagePartners;
        private System.Windows.Forms.Label lblSalesStats;
        private System.Windows.Forms.Label lblProductionStats;
        private System.Windows.Forms.Label lblPartnerStats;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Text = "Аналитика и отчеты";

            // Panel Header
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(0xAB, 0xCF, 0xCE);

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "Аналитика и отчеты";
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 12, System.Drawing.FontStyle.Bold);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = System.Drawing.Color.Black;

            this.panelHeader.Controls.Add(this.lblTitle);

            // Tab Control
            this.tabControlAnalytics = new System.Windows.Forms.TabControl();
            this.tabControlAnalytics.Location = new System.Drawing.Point(20, 90);
            this.tabControlAnalytics.Size = new System.Drawing.Size(960, 500);
            this.tabControlAnalytics.Font = new System.Drawing.Font("Comic Sans MS", 9);

            // Tab 1: Статистика продаж
            this.tabPageSales = new System.Windows.Forms.TabPage();
            this.tabPageSales.Text = "💰 Статистика продаж";
            this.tabPageSales.BackColor = System.Drawing.Color.White;

            this.lblSalesStats = new System.Windows.Forms.Label();
            this.lblSalesStats.Text = "Статистика продаж по месяцам:";
            this.lblSalesStats.Location = new System.Drawing.Point(20, 20);
            this.lblSalesStats.Size = new System.Drawing.Size(400, 25);
            this.lblSalesStats.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.lblSalesStats.ForeColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);

            this.dataGridViewSales = new System.Windows.Forms.DataGridView();
            this.dataGridViewSales.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewSales.Size = new System.Drawing.Size(900, 400);
            this.dataGridViewSales.ReadOnly = true;
            this.dataGridViewSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSales.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSales.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewSales.Font = new System.Drawing.Font("Comic Sans MS", 8);

            this.tabPageSales.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSalesStats,
                this.dataGridViewSales
            });

            // Tab 2: Статистика производства
            this.tabPageProduction = new System.Windows.Forms.TabPage();
            this.tabPageProduction.Text = "🏭 Статистика производства";
            this.tabPageProduction.BackColor = System.Drawing.Color.White;

            this.lblProductionStats = new System.Windows.Forms.Label();
            this.lblProductionStats.Text = "Статистика производства по типам продукции:";
            this.lblProductionStats.Location = new System.Drawing.Point(20, 20);
            this.lblProductionStats.Size = new System.Drawing.Size(400, 25);
            this.lblProductionStats.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.lblProductionStats.ForeColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);

            this.dataGridViewProduction = new System.Windows.Forms.DataGridView();
            this.dataGridViewProduction.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewProduction.Size = new System.Drawing.Size(900, 400);
            this.dataGridViewProduction.ReadOnly = true;
            this.dataGridViewProduction.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProduction.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProduction.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewProduction.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewProduction.Font = new System.Drawing.Font("Comic Sans MS", 8);

            this.tabPageProduction.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblProductionStats,
                this.dataGridViewProduction
            });

            // Tab 3: Статистика партнеров
            this.tabPagePartners = new System.Windows.Forms.TabPage();
            this.tabPagePartners.Text = "🤝 Статистика партнеров";
            this.tabPagePartners.BackColor = System.Drawing.Color.White;

            this.lblPartnerStats = new System.Windows.Forms.Label();
            this.lblPartnerStats.Text = "Статистика по партнерам:";
            this.lblPartnerStats.Location = new System.Drawing.Point(20, 20);
            this.lblPartnerStats.Size = new System.Drawing.Size(400, 25);
            this.lblPartnerStats.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.lblPartnerStats.ForeColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);

            this.dataGridViewPartners = new System.Windows.Forms.DataGridView();
            this.dataGridViewPartners.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewPartners.Size = new System.Drawing.Size(900, 400);
            this.dataGridViewPartners.ReadOnly = true;
            this.dataGridViewPartners.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPartners.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPartners.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewPartners.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewPartners.Font = new System.Drawing.Font("Comic Sans MS", 8);

            this.tabPagePartners.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPartnerStats,
                this.dataGridViewPartners
            });

            this.tabControlAnalytics.TabPages.Add(this.tabPageSales);
            this.tabControlAnalytics.TabPages.Add(this.tabPageProduction);
            this.tabControlAnalytics.TabPages.Add(this.tabPagePartners);

            // Кнопки
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.btnExportPDF.Text = "📄 Экспорт в PDF";
            this.btnExportPDF.Location = new System.Drawing.Point(20, 610);
            this.btnExportPDF.Size = new System.Drawing.Size(180, 40);
            this.btnExportPDF.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);

            this.btnClose = new System.Windows.Forms.Button();
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(800, 610);
            this.btnClose.Size = new System.Drawing.Size(150, 40);
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);

            // Добавление контролов на форму
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.panelHeader,
                this.tabControlAnalytics,
                this.btnExportPDF,
                this.btnClose
            });

            // Подписка на события
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
        }
    }
}
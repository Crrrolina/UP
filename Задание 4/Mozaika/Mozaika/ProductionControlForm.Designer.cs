namespace MosaicCompany
{
    partial class ProductionControlForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dataGridViewProduction;
        private System.Windows.Forms.DataGridView dataGridViewMaterials;
        private System.Windows.Forms.Button btnStartProduction;
        private System.Windows.Forms.Button btnCompleteProduction;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControlProduction;
        private System.Windows.Forms.TabPage tabPageProduction;
        private System.Windows.Forms.TabPage tabPageMaterials;
        private System.Windows.Forms.Label lblProductionOrders;
        private System.Windows.Forms.Label lblMaterialsStock;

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
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Text = "Управление производством";

            // Panel Header
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(0xAB, 0xCF, 0xCE);

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "Управление производством";
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 12, System.Drawing.FontStyle.Bold);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = System.Drawing.Color.Black;

            this.panelHeader.Controls.Add(this.lblTitle);

            // Tab Control
            this.tabControlProduction = new System.Windows.Forms.TabControl();
            this.tabControlProduction.Location = new System.Drawing.Point(20, 90);
            this.tabControlProduction.Size = new System.Drawing.Size(960, 400);
            this.tabControlProduction.Font = new System.Drawing.Font("Comic Sans MS", 9);

            // Tab 1: Производственные заказы
            this.tabPageProduction = new System.Windows.Forms.TabPage();
            this.tabPageProduction.Text = "🏭 Производственные заказы";
            this.tabPageProduction.BackColor = System.Drawing.Color.White;

            this.lblProductionOrders = new System.Windows.Forms.Label();
            this.lblProductionOrders.Text = "Заказы в работе:";
            this.lblProductionOrders.Location = new System.Drawing.Point(20, 20);
            this.lblProductionOrders.Size = new System.Drawing.Size(300, 25);
            this.lblProductionOrders.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.lblProductionOrders.ForeColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);

            this.dataGridViewProduction = new System.Windows.Forms.DataGridView();
            this.dataGridViewProduction.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewProduction.Size = new System.Drawing.Size(900, 280);
            this.dataGridViewProduction.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProduction.ReadOnly = true;
            this.dataGridViewProduction.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProduction.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewProduction.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewProduction.Font = new System.Drawing.Font("Comic Sans MS", 8);

            this.tabPageProduction.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblProductionOrders,
                this.dataGridViewProduction
            });

            // Tab 2: Склад материалов
            this.tabPageMaterials = new System.Windows.Forms.TabPage();
            this.tabPageMaterials.Text = "📦 Склад материалов";
            this.tabPageMaterials.BackColor = System.Drawing.Color.White;

            this.lblMaterialsStock = new System.Windows.Forms.Label();
            this.lblMaterialsStock.Text = "Остатки материалов:";
            this.lblMaterialsStock.Location = new System.Drawing.Point(20, 20);
            this.lblMaterialsStock.Size = new System.Drawing.Size(300, 25);
            this.lblMaterialsStock.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.lblMaterialsStock.ForeColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);

            this.dataGridViewMaterials = new System.Windows.Forms.DataGridView();
            this.dataGridViewMaterials.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewMaterials.Size = new System.Drawing.Size(900, 280);
            this.dataGridViewMaterials.ReadOnly = true;
            this.dataGridViewMaterials.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMaterials.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMaterials.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewMaterials.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewMaterials.Font = new System.Drawing.Font("Comic Sans MS", 8);

            this.tabPageMaterials.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMaterialsStock,
                this.dataGridViewMaterials
            });

            this.tabControlProduction.TabPages.Add(this.tabPageProduction);
            this.tabControlProduction.TabPages.Add(this.tabPageMaterials);

            // Кнопки управления
            this.btnStartProduction = new System.Windows.Forms.Button();
            this.btnStartProduction.Text = "▶️ Запустить производство";
            this.btnStartProduction.Location = new System.Drawing.Point(20, 510);
            this.btnStartProduction.Size = new System.Drawing.Size(200, 40);
            this.btnStartProduction.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);

            this.btnCompleteProduction = new System.Windows.Forms.Button();
            this.btnCompleteProduction.Text = "✅ Завершить производство";
            this.btnCompleteProduction.Location = new System.Drawing.Point(240, 510);
            this.btnCompleteProduction.Size = new System.Drawing.Size(200, 40);
            this.btnCompleteProduction.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);

            this.btnClose = new System.Windows.Forms.Button();
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(800, 510);
            this.btnClose.Size = new System.Drawing.Size(150, 40);
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);

            // Добавление контролов на форму
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.panelHeader,
                this.tabControlProduction,
                this.btnStartProduction,
                this.btnCompleteProduction,
                this.btnClose
            });

            // Подписка на события
            this.btnStartProduction.Click += new System.EventHandler(this.btnStartProduction_Click);
            this.btnCompleteProduction.Click += new System.EventHandler(this.btnCompleteProduction_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.dataGridViewMaterials.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridViewMaterials_CellFormatting);
        }
    }
}
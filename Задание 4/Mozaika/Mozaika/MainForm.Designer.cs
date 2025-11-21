namespace MosaicCompany
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabMaterials;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.DataGridView dataGridViewMaterials;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnPartners;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Button btnProduction;
        private System.Windows.Forms.Button btnAnalytics;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblMaterialsCount;
        private System.Windows.Forms.Label lblOrdersCount;
        private System.Windows.Forms.Button btnManageEmployees;
        private System.Windows.Forms.Button btnDelivery;
        private System.Windows.Forms.Button btnArchiveOrders;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMaterials = new System.Windows.Forms.TabPage();
            this.dataGridViewMaterials = new System.Windows.Forms.DataGridView();
            this.lblMaterialsCount = new System.Windows.Forms.Label();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.lblOrdersCount = new System.Windows.Forms.Label();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnPartners = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.btnProduction = new System.Windows.Forms.Button();
            this.btnAnalytics = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabMaterials.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMaterials)).BeginInit();
            this.tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = StyleManager.SecondaryBackground;
            this.panelHeader.Controls.Add(this.lblUserInfo);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 80);
            this.panelHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.Font = StyleManager.TitleFont;
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Компания «Мозаика»";

            // lblUserInfo
            this.lblUserInfo.Font = StyleManager.MainFont;
            this.lblUserInfo.ForeColor = System.Drawing.Color.Black;
            this.lblUserInfo.Location = new System.Drawing.Point(650, 25);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(330, 20);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // tabControl
            this.tabControl.Controls.Add(this.tabMaterials);
            this.tabControl.Controls.Add(this.tabOrders);
            this.tabControl.Location = new System.Drawing.Point(20, 100);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(700, 400);
            this.tabControl.TabIndex = 1;

            // tabMaterials
            this.tabMaterials.Controls.Add(this.dataGridViewMaterials);
            this.tabMaterials.Controls.Add(this.lblMaterialsCount);
            this.tabMaterials.Location = new System.Drawing.Point(4, 26);
            this.tabMaterials.Name = "tabMaterials";
            this.tabMaterials.Padding = new System.Windows.Forms.Padding(3);
            this.tabMaterials.Size = new System.Drawing.Size(692, 370);
            this.tabMaterials.TabIndex = 0;
            this.tabMaterials.Text = "Материалы";
            this.tabMaterials.UseVisualStyleBackColor = true;

            // dataGridViewMaterials
            this.dataGridViewMaterials.Location = new System.Drawing.Point(10, 40);
            this.dataGridViewMaterials.Name = "dataGridViewMaterials";
            this.dataGridViewMaterials.Size = new System.Drawing.Size(672, 320);
            this.dataGridViewMaterials.TabIndex = 1;
            StyleManager.ApplyDataGridViewStyle(this.dataGridViewMaterials);

            // lblMaterialsCount
            this.lblMaterialsCount.AutoSize = true;
            this.lblMaterialsCount.Font = StyleManager.MainFont;
            this.lblMaterialsCount.Location = new System.Drawing.Point(10, 10);
            this.lblMaterialsCount.Name = "lblMaterialsCount";
            this.lblMaterialsCount.Size = new System.Drawing.Size(110, 17);
            this.lblMaterialsCount.TabIndex = 0;
            this.lblMaterialsCount.Text = "Всего материалов:";

            // tabOrders
            this.tabOrders.Controls.Add(this.dataGridViewOrders);
            this.tabOrders.Controls.Add(this.lblOrdersCount);
            this.tabOrders.Location = new System.Drawing.Point(4, 26);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Padding = new System.Windows.Forms.Padding(3);
            this.tabOrders.Size = new System.Drawing.Size(692, 370);
            this.tabOrders.TabIndex = 1;
            this.tabOrders.Text = "Последние заявки";
            this.tabOrders.UseVisualStyleBackColor = true;

            // dataGridViewOrders
            this.dataGridViewOrders.Location = new System.Drawing.Point(10, 40);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.Size = new System.Drawing.Size(672, 320);
            this.dataGridViewOrders.TabIndex = 1;
            StyleManager.ApplyDataGridViewStyle(this.dataGridViewOrders);

            // lblOrdersCount
            this.lblOrdersCount.AutoSize = true;
            this.lblOrdersCount.Font = StyleManager.MainFont;
            this.lblOrdersCount.Location = new System.Drawing.Point(10, 10);
            this.lblOrdersCount.Name = "lblOrdersCount";
            this.lblOrdersCount.Size = new System.Drawing.Size(120, 17);
            this.lblOrdersCount.TabIndex = 0;
            this.lblOrdersCount.Text = "Последние заявки:";

            // Кнопки действий
            this.btnSuppliers.Location = new System.Drawing.Point(750, 120);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new System.Drawing.Size(200, 35);
            this.btnSuppliers.TabIndex = 2;
            this.btnSuppliers.Text = "Поставщики материала";
            StyleManager.ApplyButtonStyle(this.btnSuppliers);
            this.btnSuppliers.Click += new System.EventHandler(this.btnSuppliers_Click);

            this.btnCalculate.Location = new System.Drawing.Point(750, 170);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(200, 35);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Расчет продукции";
            StyleManager.ApplyButtonStyle(this.btnCalculate);
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            this.btnPartners.Location = new System.Drawing.Point(750, 220);
            this.btnPartners.Name = "btnPartners";
            this.btnPartners.Size = new System.Drawing.Size(200, 35);
            this.btnPartners.TabIndex = 4;
            this.btnPartners.Text = "Партнёры";
            StyleManager.ApplyButtonStyle(this.btnPartners);
            this.btnPartners.Click += new System.EventHandler(this.btnPartners_Click);

            this.btnProducts.Location = new System.Drawing.Point(750, 270);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(200, 35);
            this.btnProducts.TabIndex = 5;
            this.btnProducts.Text = "Продукция";
            StyleManager.ApplyButtonStyle(this.btnProducts);
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            this.btnCreateOrder.Location = new System.Drawing.Point(750, 320);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(200, 35);
            this.btnCreateOrder.TabIndex = 6;
            this.btnCreateOrder.Text = "Создать заявку";
            StyleManager.ApplyButtonStyle(this.btnCreateOrder);
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);

            this.btnProduction.Location = new System.Drawing.Point(750, 370);
            this.btnProduction.Name = "btnProduction";
            this.btnProduction.Size = new System.Drawing.Size(200, 35);
            this.btnProduction.TabIndex = 7;
            this.btnProduction.Text = "Контроль производства";
            StyleManager.ApplyButtonStyle(this.btnProduction);
            this.btnProduction.Click += new System.EventHandler(this.btnProduction_Click);

            this.btnAnalytics.Location = new System.Drawing.Point(750, 420);
            this.btnAnalytics.Name = "btnAnalytics";
            this.btnAnalytics.Size = new System.Drawing.Size(200, 35);
            this.btnAnalytics.TabIndex = 8;
            this.btnAnalytics.Text = "Аналитика";
            StyleManager.ApplyButtonStyle(this.btnAnalytics);
            this.btnAnalytics.Click += new System.EventHandler(this.btnAnalytics_Click);

            this.btnLogout.Location = new System.Drawing.Point(750, 470);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 35);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "Выход";
            StyleManager.ApplyButtonStyle(this.btnLogout, false);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = StyleManager.PrimaryBackground;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnAnalytics);
            this.Controls.Add(this.btnProduction);
            this.Controls.Add(this.btnCreateOrder);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnPartners);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnSuppliers);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(1016, 639);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Компания Мозаика - Управление производством";

            this.panelHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabMaterials.ResumeLayout(false);
            this.tabMaterials.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMaterials)).EndInit();
            this.tabOrders.ResumeLayout(false);
            this.tabOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            this.ResumeLayout(false);


            // btnManageEmployees
            this.btnManageEmployees = new System.Windows.Forms.Button();
            this.btnManageEmployees.Location = new System.Drawing.Point(750, 320);
            this.btnManageEmployees.Name = "btnManageEmployees";
            this.btnManageEmployees.Size = new System.Drawing.Size(200, 35);
            this.btnManageEmployees.TabIndex = 10;
            this.btnManageEmployees.Text = "Управление сотрудниками";
            StyleManager.ApplyButtonStyle(this.btnManageEmployees);
            this.btnManageEmployees.Click += new System.EventHandler(this.btnManageEmployees_Click);

            // btnDelivery
            this.btnDelivery = new System.Windows.Forms.Button();
            this.btnDelivery.Location = new System.Drawing.Point(750, 370);
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Size = new System.Drawing.Size(200, 35);
            this.btnDelivery.TabIndex = 11;
            this.btnDelivery.Text = "Организация доставки";
            StyleManager.ApplyButtonStyle(this.btnDelivery);
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);

            // btnArchiveOrders
            this.btnArchiveOrders = new System.Windows.Forms.Button();
            this.btnArchiveOrders.Location = new System.Drawing.Point(750, 420);
            this.btnArchiveOrders.Name = "btnArchiveOrders";
            this.btnArchiveOrders.Size = new System.Drawing.Size(200, 35);
            this.btnArchiveOrders.TabIndex = 12;
            this.btnArchiveOrders.Text = "Архив заявок";
            StyleManager.ApplyButtonStyle(this.btnArchiveOrders);
            this.btnArchiveOrders.Click += new System.EventHandler(this.btnArchiveOrders_Click);

            this.btnManageEmployees = new System.Windows.Forms.Button();
            this.btnManageEmployees.Location = new System.Drawing.Point(750, 320);
            this.btnManageEmployees.Name = "btnManageEmployees";
            this.btnManageEmployees.Size = new System.Drawing.Size(200, 35);
            this.btnManageEmployees.TabIndex = 10;
            this.btnManageEmployees.Text = "Управление сотрудниками";
            StyleManager.ApplyButtonStyle(this.btnManageEmployees);
            this.btnManageEmployees.Click += new System.EventHandler(this.btnManageEmployees_Click);
            // 
            // btnDelivery
            // 
            this.btnDelivery = new System.Windows.Forms.Button();
            this.btnDelivery.Location = new System.Drawing.Point(750, 370);
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Size = new System.Drawing.Size(200, 35);
            this.btnDelivery.TabIndex = 11;
            this.btnDelivery.Text = "Организация доставки";
            StyleManager.ApplyButtonStyle(this.btnDelivery);
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // btnArchiveOrders
            // 
            this.btnArchiveOrders = new System.Windows.Forms.Button();
            this.btnArchiveOrders.Location = new System.Drawing.Point(750, 420);
            this.btnArchiveOrders.Name = "btnArchiveOrders";
            this.btnArchiveOrders.Size = new System.Drawing.Size(200, 35);
            this.btnArchiveOrders.TabIndex = 12;
            this.btnArchiveOrders.Text = "Архив заявок";
            StyleManager.ApplyButtonStyle(this.btnArchiveOrders);
            this.btnArchiveOrders.Click += new System.EventHandler(this.btnArchiveOrders_Click);

            // Не забудьте добавить кнопки в Controls:
            this.Controls.Add(this.btnArchiveOrders);
            this.Controls.Add(this.btnDelivery);
            this.Controls.Add(this.btnManageEmployees);
        }
    }
}
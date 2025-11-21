namespace MosaicCompany
{
    partial class MaterialSuppliersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dataGridViewSuppliers;
        private System.Windows.Forms.Label lblSuppliersCount;
        private System.Windows.Forms.Button btnClose;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridViewSuppliers = new System.Windows.Forms.DataGridView();
            this.lblSuppliersCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSuppliers)).BeginInit();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = StyleManager.SecondaryBackground;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(800, 60);
            this.panelHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = StyleManager.HeaderFont;
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Поставщики материала";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // dataGridViewSuppliers
            this.dataGridViewSuppliers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewSuppliers.Location = new System.Drawing.Point(20, 100);
            this.dataGridViewSuppliers.Name = "dataGridViewSuppliers";
            this.dataGridViewSuppliers.Size = new System.Drawing.Size(760, 300);
            this.dataGridViewSuppliers.TabIndex = 1;
            StyleManager.ApplyDataGridViewStyle(this.dataGridViewSuppliers);

            // lblSuppliersCount
            this.lblSuppliersCount.AutoSize = true;
            this.lblSuppliersCount.Font = StyleManager.MainFont;
            this.lblSuppliersCount.Location = new System.Drawing.Point(20, 80);
            this.lblSuppliersCount.Name = "lblSuppliersCount";
            this.lblSuppliersCount.Size = new System.Drawing.Size(120, 17);
            this.lblSuppliersCount.TabIndex = 2;
            this.lblSuppliersCount.Text = "Найдено поставщиков:";

            // btnClose
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(680, 410);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Закрыть";
            StyleManager.ApplyButtonStyle(this.btnClose);

            // MaterialSuppliersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = StyleManager.PrimaryBackground;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblSuppliersCount);
            this.Controls.Add(this.dataGridViewSuppliers);
            this.Controls.Add(this.panelHeader);
            this.Name = "MaterialSuppliersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поставщики материала";

            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSuppliers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
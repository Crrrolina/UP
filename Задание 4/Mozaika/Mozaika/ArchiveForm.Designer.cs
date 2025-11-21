namespace MosaicCompany
{
    partial class ArchiveForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewArchive;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.ComboBox cmbYearFilter;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatistics;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;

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
            this.dataGridViewArchive = new System.Windows.Forms.DataGridView();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.cmbYearFilter = new System.Windows.Forms.ComboBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStatistics = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewArchive)).BeginInit();
            this.SuspendLayout();

            // dataGridViewArchive
            this.dataGridViewArchive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewArchive.Location = new System.Drawing.Point(20, 80);
            this.dataGridViewArchive.Name = "dataGridViewArchive";
            this.dataGridViewArchive.Size = new System.Drawing.Size(700, 300);
            this.dataGridViewArchive.TabIndex = 0;
            StyleManager.ApplyDataGridViewStyle(this.dataGridViewArchive);
            this.dataGridViewArchive.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridViewArchive_CellFormatting);

            // lblTotalCount
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.Location = new System.Drawing.Point(20, 20);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(177, 19);
            this.lblTotalCount.TabIndex = 1;
            this.lblTotalCount.Text = "Всего завершённых заявок:";

            // cmbStatusFilter
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(750, 80);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(150, 26);
            this.cmbStatusFilter.TabIndex = 2;

            // cmbYearFilter
            this.cmbYearFilter.FormattingEnabled = true;
            this.cmbYearFilter.Location = new System.Drawing.Point(750, 120);
            this.cmbYearFilter.Name = "cmbYearFilter";
            this.cmbYearFilter.Size = new System.Drawing.Size(150, 26);
            this.cmbYearFilter.TabIndex = 3;

            // btnApplyFilter
            this.btnApplyFilter.Location = new System.Drawing.Point(750, 160);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(150, 35);
            this.btnApplyFilter.TabIndex = 4;
            this.btnApplyFilter.Text = "Применить фильтр";
            StyleManager.ApplyButtonStyle(this.btnApplyFilter);
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);

            // btnExport
            this.btnExport.Location = new System.Drawing.Point(750, 210);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(150, 35);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Экспорт в CSV";
            StyleManager.ApplyButtonStyle(this.btnExport);
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(750, 345);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 35);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Закрыть";
            StyleManager.ApplyButtonStyle(this.btnClose, false);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // lblStatistics
            this.lblStatistics.AutoSize = true;
            this.lblStatistics.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatistics.Location = new System.Drawing.Point(20, 50);
            this.lblStatistics.Name = "lblStatistics";
            this.lblStatistics.Size = new System.Drawing.Size(86, 16);
            this.lblStatistics.TabIndex = 7;
            this.lblStatistics.Text = "Статистика:";

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(750, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 18);
            this.label1.TabIndex = 8;
            this.label1.Text = "Статус:";

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(750, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 18);
            this.label2.TabIndex = 9;
            this.label2.Text = "Год:";

            // label3
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 11F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(750, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 21);
            this.label3.TabIndex = 10;
            this.label3.Text = "Фильтры";

            // ArchiveForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 400);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblStatistics);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.cmbYearFilter);
            this.Controls.Add(this.cmbStatusFilter);
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.dataGridViewArchive);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.Name = "ArchiveForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Архив заявок";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewArchive)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
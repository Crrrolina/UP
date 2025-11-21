namespace MosaicCompany
{
    partial class DeliveryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewDeliveries;
        private System.Windows.Forms.Label lblOrdersCount;
        private System.Windows.Forms.ComboBox cmbDeliveryMethod;
        private System.Windows.Forms.DateTimePicker dtpDeliveryDate;
        private System.Windows.Forms.Button btnOrganizeDelivery;
        private System.Windows.Forms.Button btnCompleteDelivery;
        private System.Windows.Forms.Button btnClose;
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
            this.dataGridViewDeliveries = new System.Windows.Forms.DataGridView();
            this.lblOrdersCount = new System.Windows.Forms.Label();
            this.cmbDeliveryMethod = new System.Windows.Forms.ComboBox();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.btnOrganizeDelivery = new System.Windows.Forms.Button();
            this.btnCompleteDelivery = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDeliveries)).BeginInit();
            this.SuspendLayout();

            // dataGridViewDeliveries
            this.dataGridViewDeliveries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDeliveries.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewDeliveries.Name = "dataGridViewDeliveries";
            this.dataGridViewDeliveries.Size = new System.Drawing.Size(600, 250);
            this.dataGridViewDeliveries.TabIndex = 0;
            StyleManager.ApplyDataGridViewStyle(this.dataGridViewDeliveries);
            this.dataGridViewDeliveries.SelectionChanged += new System.EventHandler(this.dataGridViewDeliveries_SelectionChanged);

            // lblOrdersCount
            this.lblOrdersCount.AutoSize = true;
            this.lblOrdersCount.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrdersCount.Location = new System.Drawing.Point(20, 20);
            this.lblOrdersCount.Name = "lblOrdersCount";
            this.lblOrdersCount.Size = new System.Drawing.Size(195, 19);
            this.lblOrdersCount.TabIndex = 1;
            this.lblOrdersCount.Text = "Заказов готово к отгрузке:";

            // cmbDeliveryMethod
            this.cmbDeliveryMethod.FormattingEnabled = true;
            this.cmbDeliveryMethod.Location = new System.Drawing.Point(650, 50);
            this.cmbDeliveryMethod.Name = "cmbDeliveryMethod";
            this.cmbDeliveryMethod.Size = new System.Drawing.Size(200, 26);
            this.cmbDeliveryMethod.TabIndex = 2;

            // dtpDeliveryDate
            this.dtpDeliveryDate.Location = new System.Drawing.Point(650, 90);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.Size = new System.Drawing.Size(200, 26);
            this.dtpDeliveryDate.TabIndex = 3;

            // btnOrganizeDelivery
            this.btnOrganizeDelivery.Location = new System.Drawing.Point(650, 130);
            this.btnOrganizeDelivery.Name = "btnOrganizeDelivery";
            this.btnOrganizeDelivery.Size = new System.Drawing.Size(200, 35);
            this.btnOrganizeDelivery.TabIndex = 4;
            this.btnOrganizeDelivery.Text = "Организовать доставку";
            StyleManager.ApplyButtonStyle(this.btnOrganizeDelivery);
            this.btnOrganizeDelivery.Click += new System.EventHandler(this.btnOrganizeDelivery_Click);

            // btnCompleteDelivery
            this.btnCompleteDelivery.Location = new System.Drawing.Point(650, 175);
            this.btnCompleteDelivery.Name = "btnCompleteDelivery";
            this.btnCompleteDelivery.Size = new System.Drawing.Size(200, 35);
            this.btnCompleteDelivery.TabIndex = 5;
            this.btnCompleteDelivery.Text = "Завершить доставку";
            StyleManager.ApplyButtonStyle(this.btnCompleteDelivery);
            this.btnCompleteDelivery.Click += new System.EventHandler(this.btnCompleteDelivery_Click);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(650, 265);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(200, 35);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Закрыть";
            StyleManager.ApplyButtonStyle(this.btnClose, false);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(650, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 18);
            this.label1.TabIndex = 7;
            this.label1.Text = "Метод доставки:";

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(650, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Дата доставки:";

            // label3
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 11F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(20, 310);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 21);
            this.label3.TabIndex = 9;
            this.label3.Text = "Управление доставкой";

            // DeliveryForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 350);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCompleteDelivery);
            this.Controls.Add(this.btnOrganizeDelivery);
            this.Controls.Add(this.dtpDeliveryDate);
            this.Controls.Add(this.cmbDeliveryMethod);
            this.Controls.Add(this.lblOrdersCount);
            this.Controls.Add(this.dataGridViewDeliveries);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.Name = "DeliveryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Организация доставки";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDeliveries)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
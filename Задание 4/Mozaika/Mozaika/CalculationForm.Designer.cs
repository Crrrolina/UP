namespace MosaicCompany
{
    partial class CalculationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbProductType;
        private System.Windows.Forms.ComboBox cmbMaterialType;
        private System.Windows.Forms.NumericUpDown numRawMaterialAmount;
        private System.Windows.Forms.NumericUpDown numLossPercentage;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;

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
            this.cmbProductType = new System.Windows.Forms.ComboBox();
            this.cmbMaterialType = new System.Windows.Forms.ComboBox();
            this.numRawMaterialAmount = new System.Windows.Forms.NumericUpDown();
            this.numLossPercentage = new System.Windows.Forms.NumericUpDown();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblPreview = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numRawMaterialAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLossPercentage)).BeginInit();
            this.SuspendLayout();

            // cmbProductType
            this.cmbProductType.FormattingEnabled = true;
            this.cmbProductType.Location = new System.Drawing.Point(200, 30);
            this.cmbProductType.Name = "cmbProductType";
            this.cmbProductType.Size = new System.Drawing.Size(250, 26);
            this.cmbProductType.TabIndex = 0;
            this.cmbProductType.SelectedIndexChanged += new System.EventHandler(this.cmbProductType_SelectedIndexChanged);

            // cmbMaterialType
            this.cmbMaterialType.FormattingEnabled = true;
            this.cmbMaterialType.Location = new System.Drawing.Point(200, 70);
            this.cmbMaterialType.Name = "cmbMaterialType";
            this.cmbMaterialType.Size = new System.Drawing.Size(250, 26);
            this.cmbMaterialType.TabIndex = 1;
            this.cmbMaterialType.SelectedIndexChanged += new System.EventHandler(this.cmbMaterialType_SelectedIndexChanged);

            // numRawMaterialAmount
            this.numRawMaterialAmount.Location = new System.Drawing.Point(200, 110);
            this.numRawMaterialAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numRawMaterialAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRawMaterialAmount.Name = "numRawMaterialAmount";
            this.numRawMaterialAmount.Size = new System.Drawing.Size(120, 26);
            this.numRawMaterialAmount.TabIndex = 2;
            this.numRawMaterialAmount.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numRawMaterialAmount.ValueChanged += new System.EventHandler(this.numRawMaterialAmount_ValueChanged);

            // numLossPercentage
            this.numLossPercentage.DecimalPlaces = 2;
            this.numLossPercentage.Location = new System.Drawing.Point(200, 150);
            this.numLossPercentage.Name = "numLossPercentage";
            this.numLossPercentage.Size = new System.Drawing.Size(120, 26);
            this.numLossPercentage.TabIndex = 3;
            this.numLossPercentage.Value = new decimal(new int[] { 5, 0, 0, 0 });

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(200, 190);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(120, 35);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Рассчитать";
            StyleManager.ApplyButtonStyle(this.btnCalculate);
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(330, 190);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Закрыть";
            StyleManager.ApplyButtonStyle(this.btnClose, false);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(20, 240);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(84, 19);
            this.lblResult.TabIndex = 6;
            this.lblResult.Text = "Результат:";

            // lblDetails
            this.lblDetails.AutoSize = true;
            this.lblDetails.Location = new System.Drawing.Point(20, 270);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(0, 18);
            this.lblDetails.TabIndex = 7;

            // lblPreview
            this.lblPreview.AutoSize = true;
            this.lblPreview.Location = new System.Drawing.Point(200, 240);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(0, 18);
            this.lblPreview.TabIndex = 8;

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 18);
            this.label1.TabIndex = 9;
            this.label1.Text = "Тип продукции:";

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 18);
            this.label2.TabIndex = 10;
            this.label2.Text = "Тип материала:";

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 18);
            this.label3.TabIndex = 11;
            this.label3.Text = "Количество сырья (ед.):";

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(161, 18);
            this.label4.TabIndex = 12;
            this.label4.Text = "Процент потерь (%):";

            // CalculationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblPreview);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.numLossPercentage);
            this.Controls.Add(this.numRawMaterialAmount);
            this.Controls.Add(this.cmbMaterialType);
            this.Controls.Add(this.cmbProductType);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.Name = "CalculationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Расчет продукции";
            ((System.ComponentModel.ISupportInitialize)(this.numRawMaterialAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLossPercentage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
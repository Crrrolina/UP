namespace MosaicCompany
{
    partial class PartnersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dataGridViewPartners;
        private System.Windows.Forms.Label lblCount;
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);

            // panelHeader
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(0xAB, 0xCF, 0xCE);

            // lblTitle
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "Партнёры компании";
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 12, System.Drawing.FontStyle.Bold);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = System.Drawing.Color.Black;

            // lblCount
            this.lblCount = new System.Windows.Forms.Label();
            this.lblCount.Location = new System.Drawing.Point(20, 80);
            this.lblCount.Size = new System.Drawing.Size(300, 20);
            this.lblCount.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);

            // dataGridViewPartners
            this.dataGridViewPartners = new System.Windows.Forms.DataGridView();
            this.dataGridViewPartners.Location = new System.Drawing.Point(20, 110);
            this.dataGridViewPartners.Size = new System.Drawing.Size(740, 300);
            this.dataGridViewPartners.ReadOnly = true;
            this.dataGridViewPartners.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPartners.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPartners.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewPartners.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewPartners.Font = new System.Drawing.Font("Comic Sans MS", 8);

            // btnClose
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(330, 430);
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 9, System.Drawing.FontStyle.Bold);
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(0x54, 0x6F, 0x94);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;

            // Добавление контролов на панель
            this.panelHeader.Controls.Add(this.lblTitle);

            // Добавление контролов на форму
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.panelHeader,
                this.lblCount,
                this.dataGridViewPartners,
                this.btnClose
            });

            // Подписка на события
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
        }
    }
}
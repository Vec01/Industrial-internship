namespace ChudoObuvApp
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picImage;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.ComboBox cmbSizes;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblQtyTitle;
        private System.Windows.Forms.Button btnOrder;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picImage = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.cmbSizes = new System.Windows.Forms.ComboBox();
            this.lblSizeTitle = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQtyTitle = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();

            this.picImage.Location = new System.Drawing.Point(20, 20);
            this.picImage.Size = new System.Drawing.Size(250, 250);
            this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblName.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(290, 20);
            this.lblName.Size = new System.Drawing.Size(480, 60);

            this.lblPrice.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(112, 178, 175);
            this.lblPrice.Location = new System.Drawing.Point(290, 80);
            this.lblPrice.Size = new System.Drawing.Size(200, 30);

            this.lblInfo.Font = new System.Drawing.Font("Calibri", 11F);
            this.lblInfo.Location = new System.Drawing.Point(290, 120);
            this.lblInfo.Size = new System.Drawing.Size(480, 60);

            this.lblDesc.Font = new System.Drawing.Font("Calibri", 11F);
            this.lblDesc.Location = new System.Drawing.Point(290, 180);
            this.lblDesc.Size = new System.Drawing.Size(480, 90);

            this.lblSizeTitle.Location = new System.Drawing.Point(290, 280);
            this.lblSizeTitle.Size = new System.Drawing.Size(120, 20);
            this.lblSizeTitle.Text = "Выберите размер:";

            this.cmbSizes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSizes.Location = new System.Drawing.Point(420, 277);
            this.cmbSizes.Size = new System.Drawing.Size(100, 27);

            this.lblQtyTitle.Location = new System.Drawing.Point(290, 320);
            this.lblQtyTitle.Size = new System.Drawing.Size(120, 20);
            this.lblQtyTitle.Text = "Количество:";

            this.numQuantity.Location = new System.Drawing.Point(420, 318);
            this.numQuantity.Minimum = 1;
            this.numQuantity.Size = new System.Drawing.Size(100, 27);

            this.btnOrder.BackColor = System.Drawing.Color.FromArgb(112, 178, 175);
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrder.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.btnOrder.ForeColor = System.Drawing.Color.White;
            this.btnOrder.Location = new System.Drawing.Point(550, 277);
            this.btnOrder.Size = new System.Drawing.Size(220, 68);
            this.btnOrder.Text = "ОФОРМИТЬ ЗАКАЗ";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);

            this.ClientSize = new System.Drawing.Size(800, 400);
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Calibri", 12F);
            this.Controls.Add(this.picImage);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.lblSizeTitle);
            this.Controls.Add(this.cmbSizes);
            this.Controls.Add(this.lblQtyTitle);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.btnOrder);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Оформление заказа";

            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
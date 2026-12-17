namespace ChudoObuvApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnOrdersList;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelTop = new Panel();
            btnOrdersList = new Button();
            btnLogin = new Button();
            lblSort = new Label();
            cmbSort = new ComboBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            picLogo = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(210, 246, 231);
            panelTop.Controls.Add(btnOrdersList);
            panelTop.Controls.Add(btnLogin);
            panelTop.Controls.Add(lblSort);
            panelTop.Controls.Add(cmbSort);
            panelTop.Controls.Add(lblCategory);
            panelTop.Controls.Add(cmbCategory);
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(picLogo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1084, 100);
            panelTop.TabIndex = 0;
            // 
            // btnOrdersList
            // 
            btnOrdersList.BackColor = Color.FromArgb(112, 178, 175);
            btnOrdersList.FlatStyle = FlatStyle.Flat;
            btnOrdersList.Font = new Font("Calibri", 12F, FontStyle.Bold);
            btnOrdersList.ForeColor = Color.White;
            btnOrdersList.Location = new Point(760, 35);
            btnOrdersList.Name = "btnOrdersList";
            btnOrdersList.Size = new Size(120, 40);
            btnOrdersList.TabIndex = 8;
            btnOrdersList.Text = "Заказы";
            btnOrdersList.UseVisualStyleBackColor = false;
            btnOrdersList.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(112, 178, 175);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Calibri", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(920, 35);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 40);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Вход";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(540, 25);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(92, 19);
            lblSort.TabIndex = 6;
            lblSort.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "Без сортировки", "По возрастанию цены", "По убыванию цены" });
            cmbSort.Location = new Point(540, 50);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(180, 27);
            cmbSort.TabIndex = 5;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(340, 25);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(83, 19);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Категория:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(340, 50);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(180, 27);
            cmbCategory.TabIndex = 3;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(120, 25);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(134, 19);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Поиск (название):";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(120, 50);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(12, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(76, 76);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(0, 100);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(10);
            flowLayoutPanel1.Size = new Size(1084, 561);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1084, 661);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panelTop);
            Font = new Font("Calibri", 12F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Каталог товаров - Чудо Обувь";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }
    }
}
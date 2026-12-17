using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ChudoObuvApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadCategories();

            string logoPath = Path.Combine(Application.StartupPath, "Images", "Чудо Обувь.png");
            if (File.Exists(logoPath)) picLogo.Image = Image.FromFile(logoPath);

            btnLogin.Click += btnLogin_Click;
            btnOrdersList.Click += btnOrdersList_Click;
            txtSearch.TextChanged += (s, e) => { if (Session.UserId > 0) LoadProducts(); };
            cmbCategory.SelectedIndexChanged += (s, e) => { if (Session.UserId > 0) LoadProducts(); };
            cmbSort.SelectedIndexChanged += (s, e) => { if (Session.UserId > 0) LoadProducts(); };

            UpdateUI();
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Add("Все категории");
            cmbCategory.Items.Add("Детская обувь");
            cmbCategory.Items.Add("Женская обувь");
            cmbCategory.Items.Add("Мужская обувь");

            cmbCategory.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (Session.UserId == 0) // Вход
            {
                AuthForm authForm = new AuthForm();
                if (authForm.ShowDialog() == DialogResult.OK)
                {
                    UpdateUI();
                }
            }
            else // Выход
            {
                Session.UserId = 0;
                Session.FullName = "";
                Session.RoleId = 0;
                UpdateUI();
            }
        }

        private void btnOrdersList_Click(object sender, EventArgs e)
        {
            OrdersListForm ordersForm = new OrdersListForm();
            ordersForm.ShowDialog();

            LoadProducts();
        }

        private void UpdateUI()
        {
            this.Width = 1250;

            if (Session.UserId > 0)
            {
                btnLogin.Text = Session.FullName + " (Выход)";
                btnLogin.Width = 330;
                btnLogin.Left = this.ClientSize.Width - btnLogin.Width - 20;

                txtSearch.Enabled = true;
                cmbCategory.Enabled = true;
                cmbSort.Enabled = true;

                if (Session.RoleId == 1 || Session.RoleId == 2)
                {
                    btnOrdersList.Visible = true;
                    btnOrdersList.Left = btnLogin.Left - btnOrdersList.Width - 15;
                }
                else
                {
                    btnOrdersList.Visible = false;
                }
            }
            else
            {
                btnLogin.Text = "Вход";
                btnLogin.Width = 130;
                btnLogin.Left = this.ClientSize.Width - btnLogin.Width - 20;
                btnOrdersList.Visible = false;

                txtSearch.Enabled = false;
                cmbCategory.Enabled = false;
                cmbSort.Enabled = false;
                txtSearch.Text = "";
                cmbCategory.SelectedIndex = 0;
                cmbSort.SelectedIndex = 0;
            }

            LoadProducts();
        }

        public void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear();

            string searchText = txtSearch.Text.Trim().Replace("'", "''");
            string categoryFilter = cmbCategory.SelectedItem?.ToString();
            string whereClause = "WHERE 1=1 ";

            if (Session.UserId > 0)
            {
                if (!string.IsNullOrEmpty(searchText))
                    whereClause += $" AND (p.Name LIKE N'%{searchText}%' OR p.Description LIKE N'%{searchText}%') ";

                if (categoryFilter != "Все категории" && !string.IsNullOrEmpty(categoryFilter))
                    whereClause += $" AND p.Category = N'{categoryFilter}' ";
            }

            string orderByClause = " ORDER BY p.ProductId ";
            if (Session.UserId > 0)
            {
                if (cmbSort.SelectedIndex == 1) orderByClause = " ORDER BY DiscountedPrice ASC ";
                else if (cmbSort.SelectedIndex == 2) orderByClause = " ORDER BY DiscountedPrice DESC ";
            }

            string query = $@"
                SELECT 
                    p.ProductId, p.Name, p.Manufacturer, p.Category, p.ImageFile, p.BasePrice,
                    CASE 
                        WHEN LastMonthSales.TotalSales IS NULL THEN p.BasePrice * 0.75
                        ELSE p.BasePrice 
                    END AS DiscountedPrice,
                    ISNULL(Stock.TotalStock, 0) AS TotalStock,
                    CASE 
                        WHEN ISNULL(Stock.TotalStock, 0) > 5 THEN N'Много'
                        ELSE N'Мало'
                    END AS StockText
                FROM Products p
                LEFT JOIN (
                    SELECT ProductId, SUM(StockQuantity) AS TotalStock 
                    FROM ProductPositions 
                    GROUP BY ProductId
                ) AS Stock ON p.ProductId = Stock.ProductId
                LEFT JOIN (
                    SELECT DISTINCT pp.ProductId, 1 AS TotalSales
                    FROM OrderItems oi
                    JOIN Orders o ON oi.OrderId = o.OrderId
                    JOIN ProductPositions pp ON oi.PositionId = pp.PositionId
                    WHERE MONTH(o.OrderDate) = MONTH(DATEADD(MONTH, -1, GETDATE())) 
                      AND YEAR(o.OrderDate) = YEAR(DATEADD(MONTH, -1, GETDATE()))
                ) AS LastMonthSales ON p.ProductId = LastMonthSales.ProductId
                {whereClause}
                {orderByClause}";

            DataTable productsTable = DbHelper.ExecuteQuery(query);

            foreach (DataRow row in productsTable.Rows)
            {
                ProductCard card = new ProductCard();
                card.FillData(
                    id: Convert.ToInt32(row["ProductId"]),
                    name: row["Name"].ToString(),
                    price: Convert.ToDecimal(row["DiscountedPrice"]),
                    stockText: row["StockText"].ToString(),
                    stockCount: Convert.ToInt32(row["TotalStock"]),
                    imageFile: row["ImageFile"].ToString()
                );

                flowLayoutPanel1.Controls.Add(card);
            }
        }
    }
}
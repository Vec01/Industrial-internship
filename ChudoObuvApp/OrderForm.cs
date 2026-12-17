using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ChudoObuvApp
{
    public partial class OrderForm : Form
    {
        private int _productId;
        private decimal _currentPrice;

        public OrderForm(int productId)
        {
            InitializeComponent();
            _productId = productId;
            LoadProductInfo();
            LoadSizes();
        }

        private void LoadProductInfo()
        {
            string query = @"
                SELECT 
                    p.Name, p.Manufacturer, p.Category, p.Composition, p.Description, p.ImageFile,
                    CASE 
                        WHEN LastMonthSales.TotalSales IS NULL THEN p.BasePrice * 0.75
                        ELSE p.BasePrice 
                    END AS DiscountedPrice
                FROM Products p
                LEFT JOIN (
                    SELECT DISTINCT pp.ProductId, 1 AS TotalSales
                    FROM OrderItems oi
                    JOIN Orders o ON oi.OrderId = o.OrderId
                    JOIN ProductPositions pp ON oi.PositionId = pp.PositionId
                    WHERE MONTH(o.OrderDate) = MONTH(DATEADD(MONTH, -1, GETDATE())) 
                      AND YEAR(o.OrderDate) = YEAR(DATEADD(MONTH, -1, GETDATE()))
                ) AS LastMonthSales ON p.ProductId = LastMonthSales.ProductId
                WHERE p.ProductId = @id";

            SqlParameter[] p = { new SqlParameter("@id", _productId) };
            DataTable dt = DbHelper.ExecuteQuery(query, p);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblName.Text = row["Name"].ToString();
                _currentPrice = Convert.ToDecimal(row["DiscountedPrice"]);
                lblPrice.Text = _currentPrice.ToString("C2");

                lblInfo.Text = $"Производитель: {row["Manufacturer"]}\nКатегория: {row["Category"]}\nСостав: {row["Composition"]}";
                lblDesc.Text = $"Описание:\n{row["Description"]}";

                string imgFile = row["ImageFile"].ToString();
                string imgPath = Path.Combine(Application.StartupPath, "Images", imgFile);
                if (!string.IsNullOrEmpty(imgFile) && File.Exists(imgPath))
                    picImage.Image = Image.FromFile(imgPath);
                else
                {
                    string defPath = Path.Combine(Application.StartupPath, "Images", "picture.png");
                    if (File.Exists(defPath)) picImage.Image = Image.FromFile(defPath);
                }
            }
        }

        private void LoadSizes()
        {
            string query = @"
                SELECT pp.PositionId, s.SizeValue + N' (Ост: ' + CAST(pp.StockQuantity AS NVARCHAR) + N')' AS DisplaySize 
                FROM ProductPositions pp
                JOIN Sizes s ON pp.SizeId = s.SizeId
                WHERE pp.ProductId = @id AND pp.StockQuantity > 0";

            SqlParameter[] p = { new SqlParameter("@id", _productId) };
            DataTable dt = DbHelper.ExecuteQuery(query, p);

            cmbSizes.DataSource = dt;
            cmbSizes.DisplayMember = "DisplaySize";
            cmbSizes.ValueMember = "PositionId";
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cmbSizes.SelectedValue == null)
            {
                MessageBox.Show("Нет доступных размеров для заказа!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int positionId = Convert.ToInt32(cmbSizes.SelectedValue);
            int quantity = (int)numQuantity.Value;

            string checkQuery = "SELECT StockQuantity FROM ProductPositions WHERE PositionId = @posId";
            DataTable dtCheck = DbHelper.ExecuteQuery(checkQuery, new SqlParameter[] { new SqlParameter("@posId", positionId) });

            if (dtCheck.Rows.Count > 0)
            {
                int currentStock = Convert.ToInt32(dtCheck.Rows[0]["StockQuantity"]);
                if (quantity > currentStock)
                {
                    MessageBox.Show($"Недостаточно товара на складе! Доступно: {currentStock}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // ОФОРМЛЕНИЕ ЗАКАЗА
            try
            {
                string insertOrder = "INSERT INTO Orders (OrderDate, UserId) VALUES (GETDATE(), @uid); SELECT SCOPE_IDENTITY() AS NewOrderId;";
                DataTable dtOrder = DbHelper.ExecuteQuery(insertOrder, new SqlParameter[] { new SqlParameter("@uid", Session.UserId) });
                int newOrderId = Convert.ToInt32(dtOrder.Rows[0]["NewOrderId"]);

                string insertItem = "INSERT INTO OrderItems (OrderId, PositionId, Quantity, Price) VALUES (@oid, @pos, @qty, @price)";
                SqlParameter[] pItem = new SqlParameter[] {
                    new SqlParameter("@oid", newOrderId),
                    new SqlParameter("@pos", positionId),
                    new SqlParameter("@qty", quantity),
                    new SqlParameter("@price", _currentPrice)
                };
                DbHelper.ExecuteNonQuery(insertItem, pItem);

                string updateStock = "UPDATE ProductPositions SET StockQuantity = StockQuantity - @qty WHERE PositionId = @pos";
                DbHelper.ExecuteNonQuery(updateStock, new SqlParameter[] {
                    new SqlParameter("@qty", quantity),
                    new SqlParameter("@pos", positionId)
                });

                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Даем сигнал, что был заказ
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
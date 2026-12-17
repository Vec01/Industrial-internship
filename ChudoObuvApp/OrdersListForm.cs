using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ChudoObuvApp
{
    public partial class OrdersListForm : Form
    {
        public OrdersListForm()
        {
            InitializeComponent();
            LoadOrders();

            if (Session.RoleId == 2)
            {
                btnDelete.Visible = false;
            }
        }

        private void LoadOrders()
        {
            string query = @"
                SELECT 
                    o.OrderId AS [Номер заказа],
                    o.OrderDate AS [Дата],
                    u.FullName AS [Клиент],
                    p.Name AS [Модель],
                    s.SizeValue AS [Размер],
                    oi.Quantity AS [Кол-во],
                    oi.Price AS [Цена],
                    (oi.Quantity * oi.Price) AS [Итого]
                FROM Orders o
                JOIN Users u ON o.UserId = u.UserId
                JOIN OrderItems oi ON o.OrderId = oi.OrderId
                JOIN ProductPositions pp ON oi.PositionId = pp.PositionId
                JOIN Products p ON pp.ProductId = p.ProductId
                JOIN Sizes s ON pp.SizeId = s.SizeId
                ORDER BY o.OrderId DESC";

            DataTable dt = DbHelper.ExecuteQuery(query);
            dgvOrders.DataSource = dt;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Номер заказа"].Value);

            DialogResult res = MessageBox.Show("Вы уверены, что хотите удалить заказ? Остатки будут восстановлены.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                string restoreQuery = @"
                    UPDATE pp 
                    SET pp.StockQuantity = pp.StockQuantity + oi.Quantity
                    FROM ProductPositions pp
                    JOIN OrderItems oi ON pp.PositionId = oi.PositionId
                    WHERE oi.OrderId = @oid";
                DbHelper.ExecuteNonQuery(restoreQuery, new SqlParameter[] { new SqlParameter("@oid", orderId) });

                string deleteQuery = "DELETE FROM Orders WHERE OrderId = @oid";
                DbHelper.ExecuteNonQuery(deleteQuery, new SqlParameter[] { new SqlParameter("@oid", orderId) });

                MessageBox.Show("Заказ удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders();
            }
        }
    }
}
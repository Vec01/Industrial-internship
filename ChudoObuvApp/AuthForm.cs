using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ChudoObuvApp
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ищем пользователя в БД
            string query = "SELECT UserId, FullName, RoleId FROM Users WHERE Login = @login";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@login", login) };
            DataTable dt = DbHelper.ExecuteQuery(query, p);

            if (dt.Rows.Count > 0)
            {
                // Успешный вход! Запоминаем данные в глобальный класс Session
                Session.UserId = Convert.ToInt32(dt.Rows[0]["UserId"]);
                Session.FullName = dt.Rows[0]["FullName"].ToString();
                Session.RoleId = Convert.ToInt32(dt.Rows[0]["RoleId"]);

                this.DialogResult = DialogResult.OK; // Даем сигнал, что всё супер
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким логином не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
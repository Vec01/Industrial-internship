using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ChudoObuvApp
{
    public partial class ProductCard : UserControl
    {
        // Делаем переменную приватной, чтобы визуальный конструктор не пытался её сломать
        private int _productId;

        public ProductCard()
        {
            InitializeComponent();

            // Привязываем клик по любому месту карточки к одному событию
            this.Click += Card_Click;
            picImage.Click += Card_Click;
            lblName.Click += Card_Click;
            lblPrice.Click += Card_Click;
            lblStock.Click += Card_Click;
        }

        public void FillData(int id, string name, decimal price, string stockText, int stockCount, string imageFile)
        {
            _productId = id; // Сохраняем ID внутрь карточки

            lblName.Text = name;
            lblPrice.Text = price.ToString("C2");
            lblStock.Text = "Наличие: " + stockText;

            if (stockCount <= 3) this.BackColor = Color.FromArgb(255, 128, 128);
            else this.BackColor = Color.White;

            string imgPath = Path.Combine(Application.StartupPath, "Images", imageFile);
            if (!string.IsNullOrEmpty(imageFile) && File.Exists(imgPath)) picImage.Image = Image.FromFile(imgPath);
            else
            {
                string defaultPath = Path.Combine(Application.StartupPath, "Images", "picture.png");
                if (File.Exists(defaultPath)) picImage.Image = Image.FromFile(defaultPath);
            }
        }

        private void Card_Click(object sender, EventArgs e)
        {
            if (Session.UserId == 0)
            {
                MessageBox.Show("Для оформления заказа необходимо авторизоваться!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Передаем сохраненный ID в форму заказа
            OrderForm orderForm = new OrderForm(_productId);
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                // Находим главную форму и заставляем её обновить товары!
                Form parentForm = this.FindForm();
                if (parentForm is Form1 mainForm)
                {
                    mainForm.LoadProducts();
                }
            }
        }
    }
}
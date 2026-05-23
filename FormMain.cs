using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShop
{
    public partial class FormMain : Form
    {
        
        private Button currentBtn = null;

        public FormMain()
        {
            InitializeComponent();

            // Gán hover + click cho menu
            AddHover(btnDashboard);
            AddHover(btnProduct);
            AddHover(btnInvoice);
            AddHover(btnCustomer);
            AddHover(btnLogout);

            // Load mặc định trang chủ
            LoadForm(new FormDashboard());
        }

        // ===== LOAD FORM VÀO PANEL =====
        private void LoadForm(Form f)
        {
            panel3.Controls.Clear();   // dùng đúng panel của bạn
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            panel3.Controls.Add(f);
            f.Show();
        }

        // ===== HOVER + CLICK =====
        private void AddHover(Button btn)
        {
            Color normal = Color.FromArgb(30, 30, 47);
            Color hover = Color.FromArgb(60, 60, 100);
            Color active = Color.FromArgb(0, 150, 255);

            btn.BackColor = normal;

            btn.MouseEnter += (s, e) =>
            {
                if (btn != currentBtn)
                    btn.BackColor = hover;
            };

            btn.MouseLeave += (s, e) =>
            {
                if (btn != currentBtn)
                    btn.BackColor = normal;
            };

            btn.Click += (s, e) =>
            {
                if (currentBtn != null)
                    currentBtn.BackColor = normal;

                currentBtn = btn;
                btn.BackColor = active;
            };
        }

        // ===== CLICK MENU =====
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new FormDashboard());
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            LoadForm(new FormProduct());
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chưa làm form hóa đơn");
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chưa làm form khách hàng");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnProduct_Click_1(object sender, EventArgs e)
        {
            LoadForm(new FormProduct());
        }

        private void btnInvoice_Click_1(object sender, EventArgs e)
        {
            LoadForm(new FormInvoice());
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            LoadForm(new FormDashboard());
        }

        private void btnCustomer_Click_1(object sender, EventArgs e)
        {
            LoadForm(new FormCustomerHistory());
        }
    }
}
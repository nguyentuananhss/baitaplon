using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyShop
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                using (SqlConnection conn = DBConnect.GetConnection())
                {
                    conn.Open();

                    // ===== Doanh thu =====
                    string sql1 = "SELECT ISNULL(SUM(total),0) FROM invoices";
                    SqlCommand cmd1 = new SqlCommand(sql1, conn);
                double revenue = Convert.ToDouble(cmd1.ExecuteScalar());
                lblRevenue.Text = "Doanh thu: " + revenue.ToString("N0");

                // ===== Sản phẩm =====
                string sql2 = "SELECT COUNT(*) FROM products";
                SqlCommand cmd2 = new SqlCommand(sql2, conn);
                int product = Convert.ToInt32(cmd2.ExecuteScalar());
                lblProduct.Text = "Sản phẩm: " + product;

                // ===== Hóa đơn =====
                string sql3 = "SELECT COUNT(*) FROM invoices";
                SqlCommand cmd3 = new SqlCommand(sql3, conn);
                int invoice = Convert.ToInt32(cmd3.ExecuteScalar());
                lblInvoice.Text = "Hóa đơn: " + invoice;
                conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void lblInvoice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
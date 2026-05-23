using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyShop
{
    public partial class FormCustomerHistory : Form
    {
        public FormCustomerHistory()
        {
            InitializeComponent();
        }

        // Khi mở form
        private void FormCustomerHistory_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // Click nút Load
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // Load danh sách khách hàng
        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = DBConnect.GetConnection())
                {
                    string query = @"
                        SELECT 
                            customer_id,
                            customer_name,
                            phone,
                            address
                        FROM customers";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, conn);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi load khách hàng: " + ex.Message);
            }
        }

        // Click vào khách hàng
        private void dgvCustomers_CellClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int customerId =
                    Convert.ToInt32(
                        dgvCustomers.Rows[e.RowIndex]
                        .Cells["customer_id"].Value);

                LoadProducts(customerId);
            }
        }

        // Load danh sách sản phẩm khách hàng đã mua
        private void LoadProducts(int customerId)
        {
            try
            {
                using (SqlConnection conn = DBConnect.GetConnection())
                {
                    string query = @"
                        SELECT 
                            i.id AS InvoiceID,
                            p.name,
                            d.quantity,
                            d.price
                        FROM invoices i
                        JOIN invoice_details d
                            ON i.id = d.invoice_id
                        JOIN products p
                            ON d.product_id = p.id
                        WHERE i.customer_id = @customerId";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@customerId",
                        customerId);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dgvProducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi load sản phẩm: " + ex.Message);
            }
        }
    }
}
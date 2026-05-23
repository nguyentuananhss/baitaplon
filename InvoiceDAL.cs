using System;
using System.Data.SqlClient;

namespace QuanLyShop.DAL
{
    public class InvoiceDAL
    {
        // ===== THÊM HÓA ĐƠN =====
        public int InsertInvoice(double total, int customerId)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO invoices(customer_id, date, total) VALUES(@customer_id, @date, @total); SELECT CAST(SCOPE_IDENTITY() AS int);";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@customer_id", customerId);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.Parameters.AddWithValue("@total", total);

                return (int)cmd.ExecuteScalar();
            }
        }

        // ===== THÊM CHI TIẾT HÓA ĐƠN =====
        public void InsertDetail(int invoiceId, int productId, int qty, double price)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO invoice_details(invoice_id, product_id, quantity, price) VALUES(@invoice_id, @product_id, @qty, @price)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@invoice_id", invoiceId);
                cmd.Parameters.AddWithValue("@product_id", productId);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@price", price);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
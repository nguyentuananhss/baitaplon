using System;
using System.Data.SqlClient;

namespace QuanLyShop.DAL
{
    public class CustomerDAL
    {
        // ===== THÊM KHÁCH =====
        public int Insert(string name, string phone)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO customers(customer_name, phone) VALUES(@name, @phone); SELECT CAST(SCOPE_IDENTITY() AS int);";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", name.Trim());
                cmd.Parameters.AddWithValue("@phone", phone.Trim());

                return (int)cmd.ExecuteScalar();
            }
        }

        // ===== TÌM HOẶC TẠO =====
        public int GetOrCreate(string name, string phone)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                conn.Open();

                name = name.Trim();

                // 🔥 CHỈ tìm theo tên (tránh lệch phone)
                string sql = "SELECT TOP 1 customer_id FROM customers WHERE customer_name=@name";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name);

                var result = cmd.ExecuteScalar();

                // 👉 nếu đã tồn tại → dùng lại ID
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }

                // 👉 chưa có → tạo mới
                string insert = "INSERT INTO customers(customer_name, phone) VALUES(@name, @phone); SELECT CAST(SCOPE_IDENTITY() AS int);";
                SqlCommand cmdInsert = new SqlCommand(insert, conn);

                cmdInsert.Parameters.AddWithValue("@name", name);
                cmdInsert.Parameters.AddWithValue("@phone", phone.Trim());

                return (int)cmdInsert.ExecuteScalar();
            }
        }
    }
}
using System.Data;
using System.Data.SqlClient;

namespace QuanLyShop.DAL
{
    public class ProductDAL
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT * FROM products";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }

        public void Insert(string name, double price, int qty)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sql = "INSERT INTO products(name, price, quantity) VALUES(@name, @price, @qty)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@qty", qty);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Update(int id, string name, double price, int qty)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sql = "UPDATE products SET name=@name, price=@price, quantity=@qty WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@qty", qty);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sql = "DELETE FROM products WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

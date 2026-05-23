using System.Configuration;
using System.Data.SqlClient;

class DBConnect
{
    public static SqlConnection GetConnection()
    {
        string connStr = ConfigurationManager.ConnectionStrings["SqlServerConnection"]?.ConnectionString
            ?? "Server=.\\SQLEXPRESS;Database=shopdb;Trusted_Connection=True;";
        return new SqlConnection(connStr);
    }
}
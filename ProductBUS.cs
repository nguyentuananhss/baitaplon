using System.Data;
using QuanLyShop.DAL;

namespace QuanLyShop.BUS
{
    public class ProductBUS
    {
        ProductDAL dal = new ProductDAL();

        public DataTable GetProducts()
        {
            return dal.GetAll();
        }

        public void AddProduct(string name, double price, int qty)
        {
            dal.Insert(name, price, qty);
        }
    
    public void UpdateProduct(int id, string name, double price, int qty)
        {
            dal.Update(id, name, price, qty);
        }

        public void DeleteProduct(int id)
        {
            dal.Delete(id);
        }
    } }
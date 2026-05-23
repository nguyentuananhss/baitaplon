using QuanLyShop.DAL;

namespace QuanLyShop.BUS
{
    public class CustomerBUS
    {
        CustomerDAL dal = new CustomerDAL();

        public int AddCustomer(string name, string phone)
        {
            return dal.Insert(name, phone);
        }

        public int GetOrCreateCustomer(string name, string phone)
        {
            return dal.GetOrCreate(name, phone);
        }
    }
}
using System.Data;
using QuanLyShop.DAL;

namespace QuanLyShop.BUS
{
    public class InvoiceBUS
    {
        InvoiceDAL dal = new InvoiceDAL();

        public void Checkout(DataTable cartTable, int customerId)
        {
            double total = 0;

            // ===== TÍNH TỔNG TIỀN =====
            foreach (DataRow row in cartTable.Rows)
            {
                total += double.Parse(row["total"].ToString());
            }

            // 🔥 SỬA Ở ĐÂY (TRUYỀN customerId)
            int invoiceId = dal.InsertInvoice(total, customerId);

            // ===== LƯU CHI TIẾT HÓA ĐƠN =====
            foreach (DataRow row in cartTable.Rows)
            {
                dal.InsertDetail(
                    invoiceId,
                    int.Parse(row["id"].ToString()),
                    int.Parse(row["quantity"].ToString()),
                    double.Parse(row["price"].ToString())
                );
            }
        }
    }
}
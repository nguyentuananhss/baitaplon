using System;
using System.Data;
using System.Windows.Forms;
using QuanLyShop.BUS;

namespace QuanLyShop
{
    public partial class FormInvoice : Form
    {
        DataTable cartTable = new DataTable();

        InvoiceBUS bus = new InvoiceBUS();
        CustomerBUS customerBUS = new CustomerBUS();

        int currentCustomerId = -1; // 🔥 lưu khách hiện tại

        public FormInvoice()
        {
            InitializeComponent();
            LoadProducts();

            // ===== GIỎ HÀNG =====
            cartTable.Columns.Add("id");
            cartTable.Columns.Add("name");
            cartTable.Columns.Add("price");
            cartTable.Columns.Add("quantity");
            cartTable.Columns.Add("total");

            dataGridViewCart.DataSource = cartTable;
        }

        // ===== LOAD SẢN PHẨM =====
        private void LoadProducts()
        {
            try
            {
                ProductBUS productBUS = new ProductBUS();
                dataGridView1.DataSource = productBUS.GetProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== TÍNH TỔNG =====
        private void UpdateTotal()
        {
            double sum = 0;

            foreach (DataRow row in cartTable.Rows)
            {
                sum += Convert.ToDouble(row["total"]);
            }

            lblTotal.Text = sum.ToString("N0");
        }

        // ===== THÊM VÀO GIỎ =====
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
                string name = dataGridView1.CurrentRow.Cells["name"].Value.ToString();
                double price = Convert.ToDouble(dataGridView1.CurrentRow.Cells["price"].Value);
                int qty = int.Parse(txtQty.Text);

                double total = price * qty;

                cartTable.Rows.Add(id, name, price, qty, total);
                UpdateTotal();

                txtQty.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== THÊM KHÁCH HÀNG =====
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCustomerName.Text == "")
                {
                    MessageBox.Show("Nhập tên khách!");
                    return;
                }

                currentCustomerId = customerBUS.GetOrCreateCustomer(
                 txtCustomerName.Text,
                 txtPhone.Text
             );

                MessageBox.Show("Thêm khách hàng thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== THANH TOÁN =====
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                if (cartTable.Rows.Count == 0)
                {
                    MessageBox.Show("Giỏ hàng trống!");
                    return;
                }

                if (currentCustomerId == -1)
                {
                    MessageBox.Show("Vui lòng thêm khách hàng trước!");
                    return;
                }
                MessageBox.Show("CustomerID đang dùng: " + currentCustomerId);

                bus.Checkout(cartTable, currentCustomerId);

                MessageBox.Show("Thanh toán thành công!");

                cartTable.Rows.Clear();
                UpdateTotal();

                currentCustomerId = -1;
                txtCustomerName.Clear();
                txtPhone.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
    }

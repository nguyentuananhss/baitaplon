using System;
using System.Data;
using System.Windows.Forms;
using QuanLyShop.BUS;

namespace QuanLyShop
{
    public partial class FormProduct : Form
    {
        int selectedId = -1;
        ProductBUS bus = new ProductBUS(); // 🔥 dùng BUS

        public FormProduct()
        {
            InitializeComponent();
            LoadData();
        }

        // ===== LOAD =====
        private void LoadData()
        {
            try
            {
                dataGridView1.DataSource = bus.GetProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // ===== THÊM =====
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                bus.AddProduct(
                    txtName.Text,
                    double.Parse(txtPrice.Text),
                    int.Parse(txtQty.Text)
                );

                MessageBox.Show("Thêm thành công!");

                LoadData();

                txtName.Clear();
                txtPrice.Clear();
                txtQty.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== CLICK ROW =====
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["id"].Value);

            txtName.Text = row.Cells["name"].Value.ToString();
            txtPrice.Text = row.Cells["price"].Value.ToString();
            txtQty.Text = row.Cells["quantity"].Value.ToString();
        }

        // ===== UPDATE =====
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId == -1)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!");
                    return;
                }

                bus.UpdateProduct(
                    selectedId,
                    txtName.Text,
                    double.Parse(txtPrice.Text),
                    int.Parse(txtQty.Text)
                );

                MessageBox.Show("Cập nhật thành công!");

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== DELETE =====
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId == -1)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn xóa không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    bus.DeleteProduct(selectedId);

                    MessageBox.Show("Xóa thành công!");

                    LoadData();

                    selectedId = -1;
                    txtName.Clear();
                    txtPrice.Clear();
                    txtQty.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== SEARCH =====
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtSearch.Text == "")
                {
                    LoadData();
                    return;
                }

                // 🔥 tạm thời vẫn dùng SQL (có thể đưa vào BUS sau)
                var dt = bus.GetProducts();
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"name LIKE '%{txtSearch.Text}%'";
                dataGridView1.DataSource = dv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
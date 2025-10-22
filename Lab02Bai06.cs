using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Lab02MainForm
{
    public partial class Lab02Bai06 : Form
    {
        private DataTable dtMonAn;
        private string dataPath;

        public Lab02Bai06()
        {
            InitializeComponent();
        }

        private void Lab02Bai06_Load(object sender, EventArgs e)
        {
            // Xác định đường dẫn file dữ liệu nằm cùng thư mục với file .exe
            dataPath = Path.Combine(Application.StartupPath, "monan.csv");

            // Khởi tạo bảng dữ liệu mới
            dtMonAn = new DataTable();
            dtMonAn.Columns.Add("TenMonAn", typeof(string));
            dtMonAn.Columns.Add("HinhAnh", typeof(string));
            dtMonAn.Columns.Add("NguoiDongGop", typeof(string));

            // Đọc dữ liệu từ file (nếu có)
            if (File.Exists(dataPath))
            {
                string[] lines = File.ReadAllLines(dataPath);
                bool fileLoi = false;

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Split(',');

                    // Nếu số lượng cột khác 3 => đánh dấu lỗi
                    if (parts.Length != 3)
                    {
                        fileLoi = true;
                        break;
                    }

                    dtMonAn.Rows.Add(parts[0], parts[1], parts[2]);
                }

                // Nếu file cũ bị lỗi thì xóa để tạo lại
                if (fileLoi)
                {
                    MessageBox.Show("File dữ liệu cũ không đúng định dạng, hệ thống sẽ tạo lại file mới.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    File.Delete(dataPath);
                    dtMonAn.Rows.Clear();
                }
            }

            CapNhatListView();

            // Thêm danh sách người đóng góp mẫu
            cbNguoiDung.Items.Clear();
            cbNguoiDung.Items.AddRange(new string[]
            {
                "Nguyễn Văn A",
                "Trần Thị B",
                "Lê Văn C",
                "Phạm Thị D"
            });
            cbNguoiDung.SelectedIndex = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenMon.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên món ăn!", "Thông báo");
                    return;
                }

                string ten = txtTenMon.Text.Trim();
                string anh = txtHinhAnh.Text.Trim();
                string nguoi = cbNguoiDung.SelectedItem?.ToString() ?? "Không rõ";

                // Kiểm tra trùng tên món ăn
                foreach (DataRow row in dtMonAn.Rows)
                {
                    if (row["TenMonAn"].ToString().Equals(ten, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Món ăn này đã tồn tại!", "Thông báo");
                        return;
                    }
                }

                dtMonAn.Rows.Add(ten, anh, nguoi);
                CapNhatListView();
                LuuFile();

                txtTenMon.Clear();
                txtHinhAnh.Clear();
                pbHinh.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm món: " + ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvMonAn.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món để xóa!", "Thông báo");
                return;
            }

            string tenXoa = lvMonAn.SelectedItems[0].SubItems[0].Text;

            foreach (DataRow row in dtMonAn.Rows)
            {
                if (row["TenMonAn"].ToString() == tenXoa)
                {
                    row.Delete();
                    break;
                }
            }

            dtMonAn.AcceptChanges();
            CapNhatListView();
            LuuFile();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png|Tất cả (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtHinhAnh.Text = ofd.FileName;
                pbHinh.ImageLocation = ofd.FileName;
            }
        }

        private void btnNgauNhien_Click(object sender, EventArgs e)
        {
            if (dtMonAn.Rows.Count == 0)
            {
                MessageBox.Show("Danh sách món ăn trống!", "Thông báo");
                return;
            }

            Random rnd = new Random();
            int index = rnd.Next(dtMonAn.Rows.Count);

            string ten = dtMonAn.Rows[index]["TenMonAn"].ToString();
            string anh = dtMonAn.Rows[index]["HinhAnh"].ToString();
            string nguoi = dtMonAn.Rows[index]["NguoiDongGop"].ToString();

            lblKetQua.Text = $"Món ăn hôm nay là: {ten}";
            lblNguoiDongGop.Text = $"Người đóng góp: {nguoi}";

            if (File.Exists(anh))
                pbHinh.ImageLocation = anh;
            else
                pbHinh.Image = null;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CapNhatListView()
        {
            lvMonAn.Items.Clear();
            foreach (DataRow row in dtMonAn.Rows)
            {
                ListViewItem item = new ListViewItem(row["TenMonAn"].ToString());
                item.SubItems.Add(row["NguoiDongGop"].ToString());
                lvMonAn.Items.Add(item);
            }
        }

        private void LuuFile()
        {
            using (StreamWriter sw = new StreamWriter(dataPath))
            {
                foreach (DataRow row in dtMonAn.Rows)
                {
                    sw.WriteLine($"{row["TenMonAn"]},{row["HinhAnh"]},{row["NguoiDongGop"]}");
                }
            }
        }
    }
}

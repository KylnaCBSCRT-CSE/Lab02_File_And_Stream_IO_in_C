using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab02MainForm
{
    public partial class Lab02Bai01 : Form
    {
        public Lab02Bai01()
        {
            InitializeComponent();
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            try
            {
                // Đường dẫn tới file input (nằm cùng thư mục với .exe)
                string path = Path.Combine(Application.StartupPath, "input1.txt");

                if (!File.Exists(path))
                {
                    MessageBox.Show("Không tìm thấy file input1.txt tại:\n" + path,
                                    "Lỗi đọc file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Dùng FileStream + StreamReader để đọc toàn bộ nội dung
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    rtbNoiDung.Text = sr.ReadToEnd();
                }

                MessageBox.Show("Đọc file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            try
            {
                // Đường dẫn tới file output (ghi trong cùng thư mục)
                string path = Path.Combine(Application.StartupPath, "output1.txt");

                // Lấy nội dung và chuyển sang in hoa
                string content = rtbNoiDung.Text.ToUpper();

                // Ghi file bằng FileStream + StreamWriter
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    sw.Write(content);
                }

                MessageBox.Show("Ghi file thành công!\nĐã lưu tại: " + path,
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }

        private void Lab02Bai01_Load(object sender, EventArgs e)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02MainForm
{
    public partial class Lab02Bai05 : Form
    {
        
        public class Movie
        {
            public string TenPhim { get; set; }
            public double GiaVeChuan { get; set; }
            public int SoVeBanRa { get; set; }
            public int SoVeTon { get; set; }
            public double DoanhThu => SoVeBanRa * GiaVeChuan;
            public string PhongChieu { get; set; }
            public double TyLeBanRa => (SoVeBanRa + SoVeTon) == 0 ? 0 : Math.Round((double)SoVeBanRa / (SoVeBanRa + SoVeTon) * 100, 2);
        }

        private List<Movie> movies = new List<Movie>();
        private string inputFilePath = string.Empty;

        public Lab02Bai05()
        {
            InitializeComponent();

            
            btnBrowse.Click += BtnBrowse_Click;
            btnLoad.Click += BtnLoad_Click;
            btnProcess.Click += BtnProcess_Click;
        }

        private void Lab02Bai05_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Trạng thái: Chưa xử lý";
        }

       
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                inputFilePath = ofd.FileName;
                txtInputFile.Text = inputFilePath;
                lblStatus.Text = "Đã chọn file đầu vào.";
            }
        }

        
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inputFilePath))
            {
                MessageBox.Show("Vui lòng chọn file input5.txt trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                movies.Clear();
                string[] lines = File.ReadAllLines(inputFilePath);
                progressBar1.Value = 0;
                progressBar1.Maximum = lines.Length;

                for (int i = 0; i < lines.Length; i += 4)
                {
                    string tenPhim = lines[i].Trim();
                    double giaVeChuan = double.Parse(lines[i + 1]);
                    string phongChieu = lines[i + 2].Trim();
                    int soVeBan = int.Parse(lines[i + 3]);
                    int soVeTon = new Random().Next(20, 50); // giả lập số vé tồn

                    movies.Add(new Movie
                    {
                        TenPhim = tenPhim,
                        GiaVeChuan = giaVeChuan,
                        SoVeBanRa = soVeBan,
                        SoVeTon = soVeTon,
                        PhongChieu = phongChieu
                    });

                    progressBar1.Value = Math.Min(progressBar1.Value + 4, progressBar1.Maximum);
                }

             
                dgvMovies.DataSource = null;
                dgvMovies.DataSource = movies;

                lblStatus.Text = $"Đã đọc {movies.Count} phim từ file.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (movies.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất. Hãy đọc file trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string outputFilePath = Path.Combine(Application.StartupPath, "output5.txt");

                
                var rankedMovies = movies.OrderByDescending(m => m.DoanhThu).ToList();

                using (StreamWriter writer = new StreamWriter(outputFilePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("=== BÁO CÁO DOANH THU PHIM ===");
                    writer.WriteLine($"Ngày xuất: {DateTime.Now}");
                    writer.WriteLine("--------------------------------------------");

                    int rank = 1;
                    foreach (var m in rankedMovies)
                    {
                        writer.WriteLine($"Hạng {rank++}: {m.TenPhim}");
                        writer.WriteLine($"  Phòng chiếu: {m.PhongChieu}");
                        writer.WriteLine($"  Vé bán ra: {m.SoVeBanRa}");
                        writer.WriteLine($"  Vé tồn: {m.SoVeTon}");
                        writer.WriteLine($"  Tỉ lệ bán: {m.TyLeBanRa}%");
                        writer.WriteLine($"  Doanh thu: {m.DoanhThu:N0} VNĐ");
                        writer.WriteLine("--------------------------------------------");
                    }
                }

                progressBar1.Value = progressBar1.Maximum;
                lblStatus.Text = "Đã xuất file output5.txt thành công!";
                MessageBox.Show("Đã xuất file output5.txt thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}

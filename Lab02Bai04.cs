using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Lab02MainForm
{
    public partial class Lab02Bai04 : Form
    {
        private List<Student> students = new List<Student>();
        private int currentPage = 0;
        private const string inputFile = "input4.bin";
        private const string outputFile = "output4.bin";

        public Lab02Bai04()
        {
            InitializeComponent();

            btnAdd.Click += BtnAdd_Click;
            btnWrite.Click += BtnWrite_Click;
            btnRead.Click += BtnRead_Click;
            btnNext.Click += BtnNext_Click;
            btnBack.Click += BtnBack_Click;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidInput(out string error))
                {
                    MessageBox.Show(error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Student s = new Student
                {
                    Name = txtName.Text,
                    ID = int.Parse(txtID.Text),
                    Phone = txtPhone.Text,
                    Course1 = float.Parse(txtCourse1.Text),
                    Course2 = float.Parse(txtCourse2.Text),
                    Course3 = float.Parse(txtCourse3.Text),
                    Average = 0
                };

                students.Add(s);
                UpdateRichTextBox();

                txtName.Clear();
                txtID.Clear();
                txtPhone.Clear();
                txtCourse1.Clear();
                txtCourse2.Clear();
                txtCourse3.Clear();

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sinh viên: " + ex.Message);
            }
        }

        // ✅ Ghi danh sách sinh viên xuống file nhị phân
        private void BtnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                if (students.Count == 0)
                {
                    MessageBox.Show("Danh sách sinh viên trống!");
                    return;
                }

                using (FileStream fs = new FileStream(inputFile, FileMode.Create, FileAccess.Write))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(students.Count);
                    foreach (var s in students)
                    {
                        bw.Write(s.Name ?? "");
                        bw.Write(s.ID);
                        bw.Write(s.Phone ?? "");
                        bw.Write(s.Course1);
                        bw.Write(s.Course2);
                        bw.Write(s.Course3);
                    }
                }

                MessageBox.Show("Đã ghi danh sách xuống file nhị phân (input4.bin)!", "Thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }

        // ✅ Đọc file nhị phân, tính điểm trung bình, và ghi output
        private void BtnRead_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(inputFile))
                {
                    MessageBox.Show("Không tìm thấy file input4.bin!", "Lỗi");
                    return;
                }

                List<Student> temp = new List<Student>();

                using (FileStream fs = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    int count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string name = br.ReadString();
                        int id = br.ReadInt32();
                        string phone = br.ReadString();
                        float c1 = br.ReadSingle();
                        float c2 = br.ReadSingle();
                        float c3 = br.ReadSingle();

                        float avg = (c1 + c2 + c3) / 3f;

                        temp.Add(new Student
                        {
                            Name = name,
                            ID = id,
                            Phone = phone,
                            Course1 = c1,
                            Course2 = c2,
                            Course3 = c3,
                            Average = avg
                        });
                    }
                }

                students = temp;

                // Ghi output file (có điểm trung bình)
                using (FileStream fs = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(students.Count);
                    foreach (var s in students)
                    {
                        bw.Write(s.Name ?? "");
                        bw.Write(s.ID);
                        bw.Write(s.Phone ?? "");
                        bw.Write(s.Course1);
                        bw.Write(s.Course2);
                        bw.Write(s.Course3);
                        bw.Write(s.Average);
                    }
                }

                currentPage = 0;
                DisplayStudent(currentPage);
                UpdateRichTextBox();

                MessageBox.Show("Đọc file, tính điểm TB và ghi output thành công!", "Thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void DisplayStudent(int index)
        {
            if (students.Count == 0 || index < 0 || index >= students.Count)
                return;

            Student s = students[index];
            txtNameR.Text = s.Name;
            txtIDR.Text = s.ID.ToString();
            txtPhoneR.Text = s.Phone;
            txtCourse1R.Text = s.Course1.ToString();
            txtCourse2R.Text = s.Course2.ToString();
            txtCourse3R.Text = s.Course3.ToString();
            txtAverageR.Text = s.Average.ToString("0.00");

            lblPage.Text = $"{index + 1}/{students.Count}";
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (students.Count == 0) return;
            currentPage = (currentPage + 1) % students.Count;
            DisplayStudent(currentPage);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (students.Count == 0) return;
            currentPage = (currentPage - 1 + students.Count) % students.Count;
            DisplayStudent(currentPage);
        }

        private void UpdateRichTextBox()
        {
            richTextBox1.Clear();
            foreach (var s in students)
            {
                richTextBox1.AppendText($"{s.Name} - {s.ID} - {s.Phone} - " +
                    $"{s.Course1}, {s.Course2}, {s.Course3} => TB: {s.Average:F2}\n");
            }
        }

        private bool IsValidInput(out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                error = "Tên không được để trống";
                return false;
            }

            if (!int.TryParse(txtID.Text, out int id) || txtID.Text.Length != 8)
            {
                error = "Mã số sinh viên phải là số có 8 chữ số.";
                return false;
            }

            if (!txtPhone.Text.StartsWith("0") || txtPhone.Text.Length != 10)
            {
                error = "Số điện thoại phải bắt đầu bằng 0 và có 10 chữ số.";
                return false;
            }

            bool ok1 = float.TryParse(txtCourse1.Text, out float c1);
            bool ok2 = float.TryParse(txtCourse2.Text, out float c2);
            bool ok3 = float.TryParse(txtCourse3.Text, out float c3);

            if (!ok1 || !ok2 || !ok3 ||
                c1 < 0 || c1 > 10 ||
                c2 < 0 || c2 > 10 ||
                c3 < 0 || c3 > 10)
            {
                error = "Điểm các môn phải là số thực trong khoảng 0 đến 10.";
                return false;
            }

            return true;
        }
    }
}

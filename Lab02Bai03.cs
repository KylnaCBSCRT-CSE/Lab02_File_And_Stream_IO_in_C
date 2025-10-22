using System;
using System.IO;
using System.Windows.Forms;

namespace Lab02MainForm
{
    public partial class Lab02Bai03 : Form
    {
        public Lab02Bai03()
        {
            InitializeComponent();
        }

        // --- Nút Đọc File ---
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                ofd.Title = "Chọn file input3.txt";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = File.ReadAllLines(ofd.FileName);
                    rtbInput.Lines = lines;
                    MessageBox.Show("Đọc file thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        // --- Hàm tính toán biểu thức ---
        private double Evaluate(string expr)
        {
            expr = expr.Replace(" ", "");

            // Xử lý ngoặc trước
            while (expr.Contains("("))
            {
                int close = expr.IndexOf(')');
                int open = expr.LastIndexOf('(', close);
                string inner = expr.Substring(open + 1, close - open - 1);
                double val = Evaluate(inner);
                expr = expr.Substring(0, open) + val.ToString() + expr.Substring(close + 1);
            }

            // Xử lý nhân chia
            List<double> nums = new List<double>();
            List<char> ops = new List<char>();

            string num = "";
            foreach (char c in expr)
            {
                if ("+-*/".Contains(c))
                {
                    nums.Add(double.Parse(num));
                    ops.Add(c);
                    num = "";
                }
                else
                {
                    num += c;
                }
            }
            nums.Add(double.Parse(num));

            // Thực hiện nhân/chia trước
            for (int i = 0; i < ops.Count;)
            {
                if (ops[i] == '*' || ops[i] == '/')
                {
                    double res = (ops[i] == '*') ? nums[i] * nums[i + 1] : nums[i] / nums[i + 1];
                    nums[i] = res;
                    nums.RemoveAt(i + 1);
                    ops.RemoveAt(i);
                }
                else i++;
            }

            // Thực hiện cộng/trừ
            double result = nums[0];
            for (int i = 0; i < ops.Count; i++)
            {
                result = (ops[i] == '+') ? result + nums[i + 1] : result - nums[i + 1];
            }

            return result;
        }

        // --- Nút Ghi File ---
        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Text Files (*.txt)|*.txt";
                sfd.Title = "Lưu file output3.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = rtbInput.Lines;
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        foreach (string line in lines)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                double result = Evaluate(line);
                                sw.WriteLine($"{line} = {result}");
                            }
                        }
                    }

                    rtbOutput.Text = File.ReadAllText(sfd.FileName);
                    MessageBox.Show("Ghi file thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

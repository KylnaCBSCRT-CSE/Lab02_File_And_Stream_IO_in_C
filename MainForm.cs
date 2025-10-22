using Lab02;

namespace Lab02MainForm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lab02Bai01 f = new Lab02Bai01(); ;
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Lab02Bai02 f = new Lab02Bai02();
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Lab02Bai03 f = new Lab02Bai03();
            f.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Lab02Bai04 f = new Lab02Bai04();
            f.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Lab02Bai05 f = new Lab02Bai05();
            f.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Lab02Bai06 f = new Lab02Bai06();
            f.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var another = new Lab02Bai07();
            another.ShowDialog();
        }
    }
}

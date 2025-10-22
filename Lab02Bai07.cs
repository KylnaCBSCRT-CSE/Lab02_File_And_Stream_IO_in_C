using System;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab02
{
    public partial class Lab02Bai07 : Form
    {
        public Lab02Bai07()
        {
            InitializeComponent();
            LoadDrives();
        }

        private void LoadDrives()
        {
            try
            {
                treeView1.Nodes.Clear();
                DriveInfo[] drives = DriveInfo.GetDrives();
                foreach (DriveInfo drive in drives)
                {
                    TreeNode node = new TreeNode(drive.Name);
                    node.Tag = drive.Name;
                    node.Nodes.Add("Loading..."); // lazy load
                    treeView1.Nodes.Add(node);
                }
            }
            catch (Exception)
            {
                // ignore (e.g. insufficient permissions)
            }
        }

        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            try
            {
                if (e.Node == null) return;
                if (e.Node.Nodes.Count > 0 && e.Node.Nodes[0].Text == "Loading...")
                {
                    e.Node.Nodes.Clear();
                    string path = e.Node.Tag?.ToString() ?? string.Empty;
                    if (string.IsNullOrEmpty(path)) return;

                    // directories
                    string[] dirs = Array.Empty<string>();
                    try { dirs = Directory.GetDirectories(path); } catch { /* ignore locked */ }
                    foreach (string dir in dirs)
                    {
                        TreeNode node = new TreeNode(Path.GetFileName(dir));
                        node.Tag = dir;
                        node.Nodes.Add("Loading...");
                        e.Node.Nodes.Add(node);
                    }

                    // files
                    string[] files = Array.Empty<string>();
                    try { files = Directory.GetFiles(path); } catch { /* ignore locked */ }
                    foreach (string file in files)
                    {
                        TreeNode node = new TreeNode(Path.GetFileName(file));
                        node.Tag = file;
                        e.Node.Nodes.Add(node);
                    }
                }
            }
            catch { /* ignore */ }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (e.Node?.Tag == null) return;
                string path = e.Node.Tag.ToString();
                if (File.Exists(path))
                    PreviewFile(path);
                else
                {
                    // If a folder selected we can clear preview
                    pictureBoxPreview.Image = null;
                    pictureBoxPreview.Visible = false;
                    richTextBoxPreview.Clear();
                    richTextBoxPreview.Visible = false;
                }
            }
            catch { }
        }

        private void PreviewFile(string path)
        {
            try
            {
                string ext = Path.GetExtension(path).ToLowerInvariant();

                // hide both first
                pictureBoxPreview.Visible = false;
                richTextBoxPreview.Visible = false;
                pictureBoxPreview.Image = null;

                if (ext == ".jpg" || ext == ".png" || ext == ".jpeg" || ext == ".bmp" || ext == ".gif")
                {
                    // Use FileStream to avoid file lock or handle exceptions gracefully
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        pictureBoxPreview.Image = System.Drawing.Image.FromStream(fs);
                    }
                    pictureBoxPreview.Visible = true;
                }
                else if (ext == ".txt" || ext == ".cs" || ext == ".json" || ext == ".xml" || ext == ".log")
                {
                    string txt = File.ReadAllText(path);
                    richTextBoxPreview.Text = txt;
                    richTextBoxPreview.Visible = true;
                }
                else
                {
                    MessageBox.Show("Không hỗ trợ xem trước loại file này!", "Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể mở file này do bị khóa hoặc lỗi.", "Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

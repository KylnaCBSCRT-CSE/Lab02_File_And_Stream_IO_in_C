namespace Lab02
{
    partial class Lab02Bai07
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.RichTextBox richTextBoxPreview;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
                pictureBoxPreview?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            treeView1 = new TreeView();
            pictureBoxPreview = new PictureBox();
            richTextBoxPreview = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            SuspendLayout();
            // 
            // treeView1
            // 
            treeView1.Dock = DockStyle.Left;
            treeView1.HideSelection = false;
            treeView1.Location = new Point(0, 0);
            treeView1.Margin = new Padding(4, 5, 4, 5);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(374, 728);
            treeView1.TabIndex = 0;
            treeView1.BeforeExpand += treeView1_BeforeExpand;
            treeView1.AfterSelect += treeView1_AfterSelect;
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.Dock = DockStyle.Fill;
            pictureBoxPreview.Location = new Point(374, 0);
            pictureBoxPreview.Margin = new Padding(4, 5, 4, 5);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new Size(725, 728);
            pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPreview.TabIndex = 1;
            pictureBoxPreview.TabStop = false;
            pictureBoxPreview.Visible = false;
            // 
            // richTextBoxPreview
            // 
            richTextBoxPreview.Dock = DockStyle.Fill;
            richTextBoxPreview.Font = new Font("Consolas", 11F);
            richTextBoxPreview.Location = new Point(374, 0);
            richTextBoxPreview.Margin = new Padding(4, 5, 4, 5);
            richTextBoxPreview.Name = "richTextBoxPreview";
            richTextBoxPreview.ReadOnly = true;
            richTextBoxPreview.Size = new Size(725, 728);
            richTextBoxPreview.TabIndex = 2;
            richTextBoxPreview.Text = "";
            richTextBoxPreview.Visible = false;
            // 
            // Lab02Bai07
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1099, 728);
            Controls.Add(richTextBoxPreview);
            Controls.Add(pictureBoxPreview);
            Controls.Add(treeView1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Lab02Bai07";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab02 - Bài 07 - File Explorer";
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}

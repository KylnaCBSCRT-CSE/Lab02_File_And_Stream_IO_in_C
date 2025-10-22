namespace Lab02MainForm
{
    partial class Lab02Bai01
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnDoc = new Button();
            btnGhi = new Button();
            rtbNoiDung = new RichTextBox();
            SuspendLayout();
            // 
            // btnDoc
            // 
            btnDoc.Font = new Font("Segoe UI", 13F);
            btnDoc.Location = new Point(22, 73);
            btnDoc.Name = "btnDoc";
            btnDoc.Size = new Size(166, 65);
            btnDoc.TabIndex = 0;
            btnDoc.Text = "Đọc File ";
            btnDoc.UseVisualStyleBackColor = true;
            btnDoc.Click += btnDoc_Click;
            // 
            // btnGhi
            // 
            btnGhi.Font = new Font("Segoe UI", 13F);
            btnGhi.Location = new Point(22, 204);
            btnGhi.Name = "btnGhi";
            btnGhi.Size = new Size(166, 74);
            btnGhi.TabIndex = 1;
            btnGhi.Text = "Ghi File";
            btnGhi.UseVisualStyleBackColor = true;
            btnGhi.Click += btnGhi_Click;
            // 
            // rtbNoiDung
            // 
            rtbNoiDung.Location = new Point(354, 43);
            rtbNoiDung.Name = "rtbNoiDung";
            rtbNoiDung.Size = new Size(392, 314);
            rtbNoiDung.TabIndex = 2;
            rtbNoiDung.Text = "";
            // 
            // Lab02Bai01
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbNoiDung);
            Controls.Add(btnGhi);
            Controls.Add(btnDoc);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Lab02Bai01";
            Text = "Lab02Bai01";
            Load += Lab02Bai01_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnDoc;
        private Button btnGhi;
        private RichTextBox rtbNoiDung;
    }
}
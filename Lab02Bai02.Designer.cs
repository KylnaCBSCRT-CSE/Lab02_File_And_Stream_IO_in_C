namespace Lab02MainForm
{
    partial class Lab02Bai02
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
            btnRead = new Button();
            btnExit = new Button();
            lblFileName = new Label();
            lblSize = new Label();
            lblURL = new Label();
            lblLineCount = new Label();
            lblWordCount = new Label();
            lblCharCount = new Label();
            txtFileName = new TextBox();
            txtSize = new TextBox();
            txtURL = new TextBox();
            txtLineCount = new TextBox();
            txtWordCount = new TextBox();
            txtCharCount = new TextBox();
            rtbContent = new RichTextBox();
            SuspendLayout();
            // 
            // btnRead
            // 
            btnRead.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRead.Location = new Point(29, 15);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(259, 60);
            btnRead.TabIndex = 0;
            btnRead.Text = "Read from File";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(29, 468);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(259, 62);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit ";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFileName.Location = new Point(12, 105);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(103, 28);
            lblFileName.TabIndex = 2;
            lblFileName.Text = "File name";
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSize.Location = new Point(12, 158);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(50, 28);
            lblSize.TabIndex = 3;
            lblSize.Text = "Size";
            // 
            // lblURL
            // 
            lblURL.AutoSize = true;
            lblURL.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblURL.Location = new Point(12, 215);
            lblURL.Name = "lblURL";
            lblURL.Size = new Size(55, 28);
            lblURL.TabIndex = 4;
            lblURL.Text = "URL ";
            // 
            // lblLineCount
            // 
            lblLineCount.AutoSize = true;
            lblLineCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLineCount.Location = new Point(12, 273);
            lblLineCount.Name = "lblLineCount";
            lblLineCount.Size = new Size(117, 28);
            lblLineCount.TabIndex = 5;
            lblLineCount.Text = "Line count ";
            // 
            // lblWordCount
            // 
            lblWordCount.AutoSize = true;
            lblWordCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWordCount.Location = new Point(12, 335);
            lblWordCount.Name = "lblWordCount";
            lblWordCount.Size = new Size(132, 28);
            lblWordCount.TabIndex = 6;
            lblWordCount.Text = "Words count";
            // 
            // lblCharCount
            // 
            lblCharCount.AutoSize = true;
            lblCharCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCharCount.Location = new Point(12, 396);
            lblCharCount.Name = "lblCharCount";
            lblCharCount.Size = new Size(163, 28);
            lblCharCount.TabIndex = 7;
            lblCharCount.Text = "Character count";
            // 
            // txtFileName
            // 
            txtFileName.Location = new Point(200, 105);
            txtFileName.Name = "txtFileName";
            txtFileName.Size = new Size(246, 31);
            txtFileName.TabIndex = 8;
            // 
            // txtSize
            // 
            txtSize.Location = new Point(200, 158);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(246, 31);
            txtSize.TabIndex = 9;
            // 
            // txtURL
            // 
            txtURL.Location = new Point(200, 212);
            txtURL.Name = "txtURL";
            txtURL.Size = new Size(246, 31);
            txtURL.TabIndex = 10;
            // 
            // txtLineCount
            // 
            txtLineCount.Location = new Point(200, 270);
            txtLineCount.Name = "txtLineCount";
            txtLineCount.Size = new Size(246, 31);
            txtLineCount.TabIndex = 11;
            // 
            // txtWordCount
            // 
            txtWordCount.Location = new Point(200, 332);
            txtWordCount.Name = "txtWordCount";
            txtWordCount.Size = new Size(246, 31);
            txtWordCount.TabIndex = 12;
            // 
            // txtCharCount
            // 
            txtCharCount.Location = new Point(200, 393);
            txtCharCount.Name = "txtCharCount";
            txtCharCount.Size = new Size(246, 31);
            txtCharCount.TabIndex = 13;
            // 
            // rtbContent
            // 
            rtbContent.Location = new Point(470, 15);
            rtbContent.Name = "rtbContent";
            rtbContent.Size = new Size(318, 515);
            rtbContent.TabIndex = 14;
            rtbContent.Text = "";
            // 
            // Lab02Bai02
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 556);
            Controls.Add(rtbContent);
            Controls.Add(txtCharCount);
            Controls.Add(txtWordCount);
            Controls.Add(txtLineCount);
            Controls.Add(txtURL);
            Controls.Add(txtSize);
            Controls.Add(txtFileName);
            Controls.Add(lblCharCount);
            Controls.Add(lblWordCount);
            Controls.Add(lblLineCount);
            Controls.Add(lblURL);
            Controls.Add(lblSize);
            Controls.Add(lblFileName);
            Controls.Add(btnExit);
            Controls.Add(btnRead);
            Name = "Lab02Bai02";
            Text = "Lab02Bai02";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRead;
        private Button btnExit;
        private Label lblFileName;
        private Label lblSize;
        private Label lblURL;
        private Label lblLineCount;
        private Label lblWordCount;
        private Label lblCharCount;
        private TextBox txtFileName;
        private TextBox txtSize;
        private TextBox txtURL;
        private TextBox txtLineCount;
        private TextBox txtWordCount;
        private TextBox txtCharCount;
        private RichTextBox rtbContent;
    }
}
namespace Lab02MainForm
{
    partial class Lab02Bai05
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblInput = new Label();
            lblStatus = new Label();
            btnBrowse = new Button();
            btnLoad = new Button();
            btnProcess = new Button();
            txtInputFile = new TextBox();
            dgvMovies = new DataGridView();
            progressBar1 = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)dgvMovies).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(200, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(332, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ VÉ PHIM";
            lblTitle.Click += label1_Click;
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInput.Location = new Point(36, 108);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(123, 32);
            lblInput.TabIndex = 1;
            lblInput.Text = "Chọn file:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(292, 388);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(281, 36);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Trạng thái: Chưa xử lý";
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBrowse.Location = new Point(616, 65);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(127, 56);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Duyệt ";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += BtnBrowse_Click;
            // 
            // btnLoad
            // 
            btnLoad.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(616, 202);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(127, 52);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Đọc";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += BtnLoad_Click;
            // 
            // btnProcess
            // 
            btnProcess.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProcess.Location = new Point(616, 327);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(127, 51);
            btnProcess.TabIndex = 5;
            btnProcess.Text = "Xuất";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += BtnProcess_Click;
            // 
            // txtInputFile
            // 
            txtInputFile.Location = new Point(188, 111);
            txtInputFile.Name = "txtInputFile";
            txtInputFile.Size = new Size(198, 31);
            txtInputFile.TabIndex = 6;
            // 
            // dgvMovies
            // 
            dgvMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovies.GridColor = SystemColors.Info;
            dgvMovies.Location = new Point(112, 167);
            dgvMovies.Name = "dgvMovies";
            dgvMovies.RowHeadersWidth = 62;
            dgvMovies.Size = new Size(420, 140);
            dgvMovies.TabIndex = 7;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(112, 327);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(420, 34);
            progressBar1.TabIndex = 8;
            // 
            // Lab02Bai05
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 476);
            Controls.Add(progressBar1);
            Controls.Add(dgvMovies);
            Controls.Add(txtInputFile);
            Controls.Add(btnProcess);
            Controls.Add(btnLoad);
            Controls.Add(btnBrowse);
            Controls.Add(lblStatus);
            Controls.Add(lblInput);
            Controls.Add(lblTitle);
            Name = "Lab02Bai05";
            Text = "Lab02Bai05";
            Load += Lab02Bai05_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMovies).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblInput;
        private Label lblStatus;
        private Button btnBrowse;
        private Button btnLoad;
        private Button btnProcess;
        private TextBox txtInputFile;
        private DataGridView dgvMovies;
        private ProgressBar progressBar1;
    }
}

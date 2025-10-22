namespace Lab02MainForm
{
    partial class Lab02Bai06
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
            lblTitle = new Label();
            lblTenMon = new Label();
            lblNguoiDung = new Label();
            lblKetQua = new Label();
            lblNguoiDongGop = new Label();
            txtTenMon = new TextBox();
            txtHinhAnh = new TextBox();
            btnChonAnh = new Button();
            btnThem = new Button();
            btnNgauNhien = new Button();
            btnXoa = new Button();
            cbNguoiDung = new ComboBox();
            lvMonAn = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            pbHinh = new PictureBox();
            btnThoat = new Button();
            lblAnhMon = new Label();
            ((System.ComponentModel.ISupportInitialize)pbHinh).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(252, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(317, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HÔM NAY ĂN GÌ?";
            // 
            // lblTenMon
            // 
            lblTenMon.AutoSize = true;
            lblTenMon.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenMon.Location = new Point(31, 78);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(183, 32);
            lblTenMon.TabIndex = 1;
            lblTenMon.Text = "Nhập món ăn: ";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNguoiDung.Location = new Point(31, 137);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(212, 32);
            lblNguoiDung.TabIndex = 2;
            lblNguoiDung.Text = "Người đóng góp:";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKetQua.Location = new Point(31, 555);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(242, 32);
            lblKetQua.TabIndex = 3;
            lblKetQua.Text = "Món ăn hôm nay là:";
            // 
            // lblNguoiDongGop
            // 
            lblNguoiDongGop.AutoSize = true;
            lblNguoiDongGop.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNguoiDongGop.Location = new Point(31, 631);
            lblNguoiDongGop.Name = "lblNguoiDongGop";
            lblNguoiDongGop.Size = new Size(212, 32);
            lblNguoiDongGop.TabIndex = 4;
            lblNguoiDongGop.Text = "Người đóng góp:";
            // 
            // txtTenMon
            // 
            txtTenMon.Location = new Point(319, 79);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(288, 31);
            txtTenMon.TabIndex = 5;
            // 
            // txtHinhAnh
            // 
            txtHinhAnh.Location = new Point(319, 213);
            txtHinhAnh.Name = "txtHinhAnh";
            txtHinhAnh.Size = new Size(288, 31);
            txtHinhAnh.TabIndex = 6;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChonAnh.Location = new Point(648, 206);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(140, 45);
            btnChonAnh.TabIndex = 7;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(9, 286);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(183, 53);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm món ăn";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnNgauNhien
            // 
            btnNgauNhien.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNgauNhien.Location = new Point(377, 286);
            btnNgauNhien.Name = "btnNgauNhien";
            btnNgauNhien.Size = new Size(230, 52);
            btnNgauNhien.TabIndex = 9;
            btnNgauNhien.Text = "Chọn ngẫu nhiên";
            btnNgauNhien.UseVisualStyleBackColor = true;
            btnNgauNhien.Click += btnNgauNhien_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(233, 286);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 53);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // cbNguoiDung
            // 
            cbNguoiDung.FormattingEnabled = true;
            cbNguoiDung.Location = new Point(319, 136);
            cbNguoiDung.Name = "cbNguoiDung";
            cbNguoiDung.Size = new Size(288, 33);
            cbNguoiDung.TabIndex = 11;
            // 
            // lvMonAn
            // 
            lvMonAn.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            lvMonAn.Location = new Point(60, 367);
            lvMonAn.Name = "lvMonAn";
            lvMonAn.Size = new Size(309, 163);
            lvMonAn.TabIndex = 12;
            lvMonAn.UseCompatibleStateImageBehavior = false;
            lvMonAn.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Tên món ăn";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Người đóng góp";
            columnHeader2.Width = 150;
            // 
            // pbHinh
            // 
            pbHinh.Location = new Point(463, 367);
            pbHinh.Name = "pbHinh";
            pbHinh.Size = new Size(230, 146);
            pbHinh.TabIndex = 13;
            pbHinh.TabStop = false;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(648, 286);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(127, 52);
            btnThoat.TabIndex = 14;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblAnhMon
            // 
            lblAnhMon.AutoSize = true;
            lblAnhMon.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnhMon.Location = new Point(31, 213);
            lblAnhMon.Name = "lblAnhMon";
            lblAnhMon.Size = new Size(161, 32);
            lblAnhMon.TabIndex = 15;
            lblAnhMon.Text = "Ảnh món ăn:";
            // 
            // Lab02Bai06
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(822, 725);
            Controls.Add(lblAnhMon);
            Controls.Add(btnThoat);
            Controls.Add(pbHinh);
            Controls.Add(lvMonAn);
            Controls.Add(cbNguoiDung);
            Controls.Add(btnXoa);
            Controls.Add(btnNgauNhien);
            Controls.Add(btnThem);
            Controls.Add(btnChonAnh);
            Controls.Add(txtHinhAnh);
            Controls.Add(txtTenMon);
            Controls.Add(lblNguoiDongGop);
            Controls.Add(lblKetQua);
            Controls.Add(lblNguoiDung);
            Controls.Add(lblTenMon);
            Controls.Add(lblTitle);
            Name = "Lab02Bai06";
            Text = "Lab02Bai06";
            Load += Lab02Bai06_Load;
            ((System.ComponentModel.ISupportInitialize)pbHinh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblTenMon;
        private Label lblNguoiDung;
        private Label lblKetQua;
        private Label lblNguoiDongGop;
        private TextBox txtTenMon;
        private TextBox txtHinhAnh;
        private Button btnChonAnh;
        private Button btnThem;
        private Button btnNgauNhien;
        private Button btnXoa;
        private ComboBox cbNguoiDung;
        private ListView lvMonAn;
        private PictureBox pbHinh;
        private Button btnThoat;
        private Label lblAnhMon;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
    }
}
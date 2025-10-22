namespace Lab02MainForm
{
    partial class Lab02Bai04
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
            btnWrite = new Button();
            btnAdd = new Button();
            btnRead = new Button();
            btnBack = new Button();
            btnNext = new Button();
            richTextBox1 = new RichTextBox();
            lblName = new Label();
            lblID = new Label();
            lblPhone = new Label();
            lblCourse1 = new Label();
            lblCourse2 = new Label();
            lblCourse3 = new Label();
            lblAverage = new Label();
            lblNameR = new Label();
            lblIDR = new Label();
            lblPhoneR = new Label();
            lblCourse1R = new Label();
            lblCourse2R = new Label();
            lblAverageR = new Label();
            lblCourse3R = new Label();
            lblPage = new Label();
            txtIDR = new TextBox();
            txtCourse1R = new TextBox();
            txtPhoneR = new TextBox();
            txtName = new TextBox();
            txtAverage = new TextBox();
            txtCourse1 = new TextBox();
            txtCourse3R = new TextBox();
            txtAverageR = new TextBox();
            txtCourse2 = new TextBox();
            txtPhone = new TextBox();
            txtCourse3 = new TextBox();
            txtCourse2R = new TextBox();
            txtID = new TextBox();
            txtNameR = new TextBox();
            SuspendLayout();
            // 
            // btnWrite
            // 
            btnWrite.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWrite.Location = new Point(29, 30);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(346, 47);
            btnWrite.TabIndex = 0;
            btnWrite.Text = "Write to a File ";
            btnWrite.UseVisualStyleBackColor = true;
            btnWrite.Click += BtnWrite_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(131, 502);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(116, 55);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnRead
            // 
            btnRead.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRead.Location = new Point(820, 30);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(356, 47);
            btnRead.TabIndex = 2;
            btnRead.Text = "Button to read a file";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += BtnRead_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(820, 502);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(113, 55);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += BtnBack_Click;
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(1047, 504);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(119, 53);
            btnNext.TabIndex = 4;
            btnNext.Text = "Next ";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += BtnNext_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(418, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(371, 605);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(307, 100);
            lblName.Name = "lblName";
            lblName.Size = new Size(68, 28);
            lblName.TabIndex = 6;
            lblName.Text = "Name";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblID.Location = new Point(342, 148);
            lblID.Name = "lblID";
            lblID.Size = new Size(33, 28);
            lblID.TabIndex = 7;
            lblID.Text = "ID";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(304, 208);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(71, 28);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "Phone";
            // 
            // lblCourse1
            // 
            lblCourse1.AutoSize = true;
            lblCourse1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse1.Location = new Point(281, 256);
            lblCourse1.Name = "lblCourse1";
            lblCourse1.Size = new Size(94, 28);
            lblCourse1.TabIndex = 9;
            lblCourse1.Text = "Course 1";
            // 
            // lblCourse2
            // 
            lblCourse2.AutoSize = true;
            lblCourse2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse2.Location = new Point(281, 304);
            lblCourse2.Name = "lblCourse2";
            lblCourse2.Size = new Size(94, 28);
            lblCourse2.TabIndex = 10;
            lblCourse2.Text = "Course 2";
            // 
            // lblCourse3
            // 
            lblCourse3.AutoSize = true;
            lblCourse3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse3.Location = new Point(281, 358);
            lblCourse3.Name = "lblCourse3";
            lblCourse3.Size = new Size(94, 28);
            lblCourse3.TabIndex = 11;
            lblCourse3.Text = "Course 3";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverage.Location = new Point(285, 410);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(90, 28);
            lblAverage.TabIndex = 12;
            lblAverage.Text = "Average";
            // 
            // lblNameR
            // 
            lblNameR.AutoSize = true;
            lblNameR.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNameR.Location = new Point(1102, 103);
            lblNameR.Name = "lblNameR";
            lblNameR.Size = new Size(74, 28);
            lblNameR.TabIndex = 13;
            lblNameR.Text = "Name ";
            // 
            // lblIDR
            // 
            lblIDR.AutoSize = true;
            lblIDR.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIDR.Location = new Point(1133, 151);
            lblIDR.Name = "lblIDR";
            lblIDR.Size = new Size(33, 28);
            lblIDR.TabIndex = 14;
            lblIDR.Text = "ID";
            // 
            // lblPhoneR
            // 
            lblPhoneR.AutoSize = true;
            lblPhoneR.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneR.Location = new Point(1102, 205);
            lblPhoneR.Name = "lblPhoneR";
            lblPhoneR.Size = new Size(71, 28);
            lblPhoneR.TabIndex = 15;
            lblPhoneR.Text = "Phone";
            // 
            // lblCourse1R
            // 
            lblCourse1R.AutoSize = true;
            lblCourse1R.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse1R.Location = new Point(1082, 252);
            lblCourse1R.Name = "lblCourse1R";
            lblCourse1R.Size = new Size(94, 28);
            lblCourse1R.TabIndex = 16;
            lblCourse1R.Text = "Course 1";
            // 
            // lblCourse2R
            // 
            lblCourse2R.AutoSize = true;
            lblCourse2R.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse2R.Location = new Point(1082, 304);
            lblCourse2R.Name = "lblCourse2R";
            lblCourse2R.Size = new Size(94, 28);
            lblCourse2R.TabIndex = 17;
            lblCourse2R.Text = "Course 2";
            // 
            // lblAverageR
            // 
            lblAverageR.AutoSize = true;
            lblAverageR.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageR.Location = new Point(1076, 410);
            lblAverageR.Name = "lblAverageR";
            lblAverageR.Size = new Size(90, 28);
            lblAverageR.TabIndex = 18;
            lblAverageR.Text = "Average";
            // 
            // lblCourse3R
            // 
            lblCourse3R.AutoSize = true;
            lblCourse3R.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse3R.Location = new Point(1082, 358);
            lblCourse3R.Name = "lblCourse3R";
            lblCourse3R.Size = new Size(94, 28);
            lblCourse3R.TabIndex = 19;
            lblCourse3R.Text = "Course 3";
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 10F);
            lblPage.Location = new Point(978, 516);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(23, 28);
            lblPage.TabIndex = 20;
            lblPage.Text = "1";
            // 
            // txtIDR
            // 
            txtIDR.Location = new Point(820, 148);
            txtIDR.Name = "txtIDR";
            txtIDR.Size = new Size(226, 31);
            txtIDR.TabIndex = 21;
            // 
            // txtCourse1R
            // 
            txtCourse1R.Location = new Point(820, 256);
            txtCourse1R.Name = "txtCourse1R";
            txtCourse1R.Size = new Size(226, 31);
            txtCourse1R.TabIndex = 22;
            // 
            // txtPhoneR
            // 
            txtPhoneR.Location = new Point(820, 205);
            txtPhoneR.Name = "txtPhoneR";
            txtPhoneR.Size = new Size(226, 31);
            txtPhoneR.TabIndex = 23;
            // 
            // txtName
            // 
            txtName.Location = new Point(29, 100);
            txtName.Name = "txtName";
            txtName.Size = new Size(198, 31);
            txtName.TabIndex = 24;
            // 
            // txtAverage
            // 
            txtAverage.Location = new Point(29, 407);
            txtAverage.Name = "txtAverage";
            txtAverage.Size = new Size(198, 31);
            txtAverage.TabIndex = 25;
            // 
            // txtCourse1
            // 
            txtCourse1.Location = new Point(29, 256);
            txtCourse1.Name = "txtCourse1";
            txtCourse1.Size = new Size(198, 31);
            txtCourse1.TabIndex = 26;
            // 
            // txtCourse3R
            // 
            txtCourse3R.Location = new Point(820, 358);
            txtCourse3R.Name = "txtCourse3R";
            txtCourse3R.Size = new Size(226, 31);
            txtCourse3R.TabIndex = 27;
            // 
            // txtAverageR
            // 
            txtAverageR.Location = new Point(820, 407);
            txtAverageR.Name = "txtAverageR";
            txtAverageR.Size = new Size(226, 31);
            txtAverageR.TabIndex = 28;
            // 
            // txtCourse2
            // 
            txtCourse2.Location = new Point(29, 304);
            txtCourse2.Name = "txtCourse2";
            txtCourse2.Size = new Size(198, 31);
            txtCourse2.TabIndex = 29;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(29, 205);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(198, 31);
            txtPhone.TabIndex = 30;
            // 
            // txtCourse3
            // 
            txtCourse3.Location = new Point(29, 358);
            txtCourse3.Name = "txtCourse3";
            txtCourse3.Size = new Size(198, 31);
            txtCourse3.TabIndex = 31;
            // 
            // txtCourse2R
            // 
            txtCourse2R.Location = new Point(820, 304);
            txtCourse2R.Name = "txtCourse2R";
            txtCourse2R.Size = new Size(226, 31);
            txtCourse2R.TabIndex = 32;
            // 
            // txtID
            // 
            txtID.Location = new Point(29, 148);
            txtID.Name = "txtID";
            txtID.Size = new Size(198, 31);
            txtID.TabIndex = 33;
            // 
            // txtNameR
            // 
            txtNameR.Location = new Point(820, 100);
            txtNameR.Name = "txtNameR";
            txtNameR.Size = new Size(226, 31);
            txtNameR.TabIndex = 34;
            // 
            // Lab02Bai04
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1227, 699);
            Controls.Add(txtNameR);
            Controls.Add(txtID);
            Controls.Add(txtCourse2R);
            Controls.Add(txtCourse3);
            Controls.Add(txtPhone);
            Controls.Add(txtCourse2);
            Controls.Add(txtAverageR);
            Controls.Add(txtCourse3R);
            Controls.Add(txtCourse1);
            Controls.Add(txtAverage);
            Controls.Add(txtName);
            Controls.Add(txtPhoneR);
            Controls.Add(txtCourse1R);
            Controls.Add(txtIDR);
            Controls.Add(lblPage);
            Controls.Add(lblCourse3R);
            Controls.Add(lblAverageR);
            Controls.Add(lblCourse2R);
            Controls.Add(lblCourse1R);
            Controls.Add(lblPhoneR);
            Controls.Add(lblIDR);
            Controls.Add(lblNameR);
            Controls.Add(lblAverage);
            Controls.Add(lblCourse3);
            Controls.Add(lblCourse2);
            Controls.Add(lblCourse1);
            Controls.Add(lblPhone);
            Controls.Add(lblID);
            Controls.Add(lblName);
            Controls.Add(richTextBox1);
            Controls.Add(btnNext);
            Controls.Add(btnBack);
            Controls.Add(btnRead);
            Controls.Add(btnAdd);
            Controls.Add(btnWrite);
            Name = "Lab02Bai04";
            Text = "Lab02Bai04";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnWrite;
        private Button btnAdd;
        private Button btnRead;
        private Button btnBack;
        private Button btnNext;
        private RichTextBox richTextBox1;
        private Label lblName;
        private Label lblID;
        private Label lblPhone;
        private Label lblCourse1;
        private Label lblCourse2;
        private Label lblCourse3;
        private Label lblAverage;
        private Label lblNameR;
        private Label lblIDR;
        private Label lblPhoneR;
        private Label lblCourse1R;
        private Label lblCourse2R;
        private Label lblAverageR;
        private Label lblCourse3R;
        private Label lblPage;
        private TextBox txtIDR;
        private TextBox txtCourse1R;
        private TextBox txtPhoneR;
        private TextBox txtName;
        private TextBox txtAverage;
        private TextBox txtCourse1;
        private TextBox txtCourse3R;
        private TextBox txtAverageR;
        private TextBox txtCourse2;
        private TextBox txtPhone;
        private TextBox txtCourse3;
        private TextBox txtCourse2R;
        private TextBox txtID;
        private TextBox txtNameR;
    }
}
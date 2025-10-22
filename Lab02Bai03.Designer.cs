namespace Lab02MainForm
{
    partial class Lab02Bai03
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
            btnWrite = new Button();
            btnExit = new Button();
            rtbInput = new RichTextBox();
            rtbOutput = new RichTextBox();
            lblInput = new Label();
            lblOutput = new Label();
            SuspendLayout();
            // 
            // btnRead
            // 
            btnRead.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRead.Location = new Point(29, 317);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(161, 48);
            btnRead.TabIndex = 0;
            btnRead.Text = "Đọc File ";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnWrite
            // 
            btnWrite.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWrite.Location = new Point(316, 317);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(153, 48);
            btnWrite.TabIndex = 1;
            btnWrite.Text = "Ghi File";
            btnWrite.UseVisualStyleBackColor = true;
            btnWrite.Click += btnWrite_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(587, 317);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(156, 48);
            btnExit.TabIndex = 2;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // rtbInput
            // 
            rtbInput.Location = new Point(68, 51);
            rtbInput.Name = "rtbInput";
            rtbInput.Size = new Size(223, 178);
            rtbInput.TabIndex = 3;
            rtbInput.Text = "";
            // 
            // rtbOutput
            // 
            rtbOutput.Location = new Point(486, 51);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.Size = new Size(230, 178);
            rtbOutput.TabIndex = 4;
            rtbOutput.Text = "";
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInput.Location = new Point(79, 9);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(224, 32);
            lblInput.TabIndex = 5;
            lblInput.Text = "NỘI DUNG INPUT ";
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOutput.Location = new Point(486, 9);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(239, 32);
            lblOutput.TabIndex = 6;
            lblOutput.Text = "NỘI DUNG OUTPUT";
            // 
            // Lab02Bai03
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOutput);
            Controls.Add(lblInput);
            Controls.Add(rtbOutput);
            Controls.Add(rtbInput);
            Controls.Add(btnExit);
            Controls.Add(btnWrite);
            Controls.Add(btnRead);
            Name = "Lab02Bai03";
            Text = "Lab02Bai03";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRead;
        private Button btnWrite;
        private Button btnExit;
        private RichTextBox rtbInput;
        private RichTextBox rtbOutput;
        private Label lblInput;
        private Label lblOutput;
    }
}
namespace bin_diff
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFile1 = new TextBox();
            txtFile2 = new TextBox();
            btnBrowseFile1 = new Button();
            btnBrowseFile2 = new Button();
            btnCompare = new Button();
            txtResult = new RichTextBox();
            lblFile1 = new Label();
            lblFile2 = new Label();
            lblResult = new Label();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // txtFile1
            // 
            txtFile1.Location = new Point(80, 20);
            txtFile1.Name = "txtFile1";
            txtFile1.ReadOnly = true;
            txtFile1.Size = new Size(500, 23);
            txtFile1.TabIndex = 0;
            // 
            // txtFile2
            // 
            txtFile2.Location = new Point(80, 60);
            txtFile2.Name = "txtFile2";
            txtFile2.ReadOnly = true;
            txtFile2.Size = new Size(500, 23);
            txtFile2.TabIndex = 1;
            // 
            // btnBrowseFile1
            // 
            btnBrowseFile1.Location = new Point(600, 20);
            btnBrowseFile1.Name = "btnBrowseFile1";
            btnBrowseFile1.Size = new Size(75, 23);
            btnBrowseFile1.TabIndex = 2;
            btnBrowseFile1.Text = "浏览...";
            btnBrowseFile1.UseVisualStyleBackColor = true;
            btnBrowseFile1.Click += btnBrowseFile1_Click;
            // 
            // btnBrowseFile2
            // 
            btnBrowseFile2.Location = new Point(600, 60);
            btnBrowseFile2.Name = "btnBrowseFile2";
            btnBrowseFile2.Size = new Size(75, 23);
            btnBrowseFile2.TabIndex = 3;
            btnBrowseFile2.Text = "浏览...";
            btnBrowseFile2.UseVisualStyleBackColor = true;
            btnBrowseFile2.Click += btnBrowseFile2_Click;
            // 
            // btnCompare
            // 
            btnCompare.Location = new Point(300, 100);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(100, 30);
            btnCompare.TabIndex = 4;
            btnCompare.Text = "开始比较";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Consolas", 9F);
            txtResult.Location = new Point(20, 180);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(760, 300);
            txtResult.TabIndex = 5;
            txtResult.Text = "";
            // 
            // lblFile1
            // 
            lblFile1.AutoSize = true;
            lblFile1.Location = new Point(20, 23);
            lblFile1.Name = "lblFile1";
            lblFile1.Size = new Size(56, 15);
            lblFile1.TabIndex = 6;
            lblFile1.Text = "文件1：";
            // 
            // lblFile2
            // 
            lblFile2.AutoSize = true;
            lblFile2.Location = new Point(20, 63);
            lblFile2.Name = "lblFile2";
            lblFile2.Size = new Size(56, 15);
            lblFile2.TabIndex = 7;
            lblFile2.Text = "文件2：";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(20, 160);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(68, 15);
            lblResult.TabIndex = 8;
            lblResult.Text = "比较结果：";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(20, 140);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(760, 15);
            progressBar.TabIndex = 9;
            progressBar.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 490);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(32, 15);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "就绪";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 520);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(lblResult);
            Controls.Add(lblFile2);
            Controls.Add(lblFile1);
            Controls.Add(txtResult);
            Controls.Add(btnCompare);
            Controls.Add(btnBrowseFile2);
            Controls.Add(btnBrowseFile1);
            Controls.Add(txtFile2);
            Controls.Add(txtFile1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "二进制文件比较工具";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFile1;
        private TextBox txtFile2;
        private Button btnBrowseFile1;
        private Button btnBrowseFile2;
        private Button btnCompare;
        private RichTextBox txtResult;
        private Label lblFile1;
        private Label lblFile2;
        private Label lblResult;
        private ProgressBar progressBar;
        private Label lblStatus;
    }
}

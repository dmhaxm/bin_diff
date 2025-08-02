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
            btnFileSave = new Button();
            SuspendLayout();
            // 
            // txtFile1
            // 
            txtFile1.Location = new Point(103, 27);
            txtFile1.Margin = new Padding(4);
            txtFile1.Name = "txtFile1";
            txtFile1.ReadOnly = true;
            txtFile1.Size = new Size(152, 27);
            txtFile1.TabIndex = 0;
            // 
            // txtFile2
            // 
            txtFile2.Location = new Point(103, 74);
            txtFile2.Margin = new Padding(4);
            txtFile2.Name = "txtFile2";
            txtFile2.ReadOnly = true;
            txtFile2.Size = new Size(152, 27);
            txtFile2.TabIndex = 1;
            // 
            // btnBrowseFile1
            // 
            btnBrowseFile1.Location = new Point(271, 26);
            btnBrowseFile1.Margin = new Padding(4);
            btnBrowseFile1.Name = "btnBrowseFile1";
            btnBrowseFile1.Size = new Size(96, 31);
            btnBrowseFile1.TabIndex = 2;
            btnBrowseFile1.Text = "浏览...";
            btnBrowseFile1.UseVisualStyleBackColor = true;
            btnBrowseFile1.Click += btnBrowseFile1_Click;
            // 
            // btnBrowseFile2
            // 
            btnBrowseFile2.Location = new Point(271, 74);
            btnBrowseFile2.Margin = new Padding(4);
            btnBrowseFile2.Name = "btnBrowseFile2";
            btnBrowseFile2.Size = new Size(96, 31);
            btnBrowseFile2.TabIndex = 3;
            btnBrowseFile2.Text = "浏览...";
            btnBrowseFile2.UseVisualStyleBackColor = true;
            btnBrowseFile2.Click += btnBrowseFile2_Click;
            // 
            // btnCompare
            // 
            btnCompare.Location = new Point(80, 123);
            btnCompare.Margin = new Padding(4);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(82, 33);
            btnCompare.TabIndex = 4;
            btnCompare.Text = "开始比较";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Consolas", 9F);
            txtResult.Location = new Point(26, 237);
            txtResult.Margin = new Padding(4);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(341, 274);
            txtResult.TabIndex = 5;
            txtResult.Text = "";
            // 
            // lblFile1
            // 
            lblFile1.AutoSize = true;
            lblFile1.Location = new Point(26, 31);
            lblFile1.Margin = new Padding(4, 0, 4, 0);
            lblFile1.Name = "lblFile1";
            lblFile1.Size = new Size(63, 20);
            lblFile1.TabIndex = 6;
            lblFile1.Text = "文件1：";
            // 
            // lblFile2
            // 
            lblFile2.AutoSize = true;
            lblFile2.Location = new Point(26, 78);
            lblFile2.Margin = new Padding(4, 0, 4, 0);
            lblFile2.Name = "lblFile2";
            lblFile2.Size = new Size(63, 20);
            lblFile2.TabIndex = 7;
            lblFile2.Text = "文件2：";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(26, 213);
            lblResult.Margin = new Padding(4, 0, 4, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(84, 20);
            lblResult.TabIndex = 8;
            lblResult.Text = "比较结果：";
            // 
            // progressBar
            // 
            progressBar.BackColor = SystemColors.ButtonFace;
            progressBar.Location = new Point(26, 180);
            progressBar.Margin = new Padding(4);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(341, 20);
            progressBar.TabIndex = 9;
            progressBar.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(26, 515);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 20);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "就绪";
            // 
            // btnFileSave
            // 
            btnFileSave.Location = new Point(215, 123);
            btnFileSave.Margin = new Padding(4);
            btnFileSave.Name = "btnFileSave";
            btnFileSave.Size = new Size(82, 33);
            btnFileSave.TabIndex = 11;
            btnFileSave.Text = "保存结果";
            btnFileSave.UseVisualStyleBackColor = true;
            btnFileSave.Click += btnFileSave_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 557);
            Controls.Add(btnFileSave);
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
            Margin = new Padding(4);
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
        private Button btnFileSave;
    }
}

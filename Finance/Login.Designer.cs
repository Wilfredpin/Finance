namespace Finance
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label7 = new Label();
            label8 = new Label();
            UnameTb = new TextBox();
            label1 = new Label();
            PasswordTb = new TextBox();
            LoginBtn = new Button();
            pictureBox9 = new PictureBox();
            Register_btn = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Clash Display Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(145, 9);
            label7.Name = "label7";
            label7.Size = new Size(286, 39);
            label7.TabIndex = 80;
            label7.Text = "Company Name";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(142, 265);
            label8.Name = "label8";
            label8.Size = new Size(110, 25);
            label8.TabIndex = 81;
            label8.Text = "User Name";
            // 
            // UnameTb
            // 
            UnameTb.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UnameTb.Location = new Point(145, 299);
            UnameTb.Name = "UnameTb";
            UnameTb.Size = new Size(247, 30);
            UnameTb.TabIndex = 82;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(142, 363);
            label1.Name = "label1";
            label1.Size = new Size(99, 25);
            label1.TabIndex = 83;
            label1.Text = "Password";
            // 
            // PasswordTb
            // 
            PasswordTb.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTb.Location = new Point(145, 397);
            PasswordTb.Name = "PasswordTb";
            PasswordTb.Size = new Size(247, 30);
            PasswordTb.TabIndex = 84;
            // 
            // LoginBtn
            // 
            LoginBtn.BackColor = Color.DarkGoldenrod;
            LoginBtn.Font = new Font("DM Sans 14pt", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LoginBtn.ForeColor = Color.Black;
            LoginBtn.Location = new Point(142, 551);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(247, 44);
            LoginBtn.TabIndex = 85;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(538, 9);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(29, 37);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 86;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox9_Click;
            // 
            // Register_btn
            // 
            Register_btn.AutoSize = true;
            Register_btn.Font = new Font("DM Sans 14pt", 8.999999F, FontStyle.Underline, GraphicsUnit.Point, 0);
            Register_btn.ForeColor = SystemColors.ActiveCaptionText;
            Register_btn.Location = new Point(235, 604);
            Register_btn.Name = "Register_btn";
            Register_btn.Size = new Size(68, 20);
            Register_btn.TabIndex = 87;
            Register_btn.Text = "Register";
            Register_btn.Click += Register_btn_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(579, 779);
            Controls.Add(Register_btn);
            Controls.Add(pictureBox9);
            Controls.Add(LoginBtn);
            Controls.Add(label1);
            Controls.Add(PasswordTb);
            Controls.Add(label8);
            Controls.Add(UnameTb);
            Controls.Add(label7);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private Label label8;
        private TextBox UnameTb;
        private Label label1;
        private TextBox PasswordTb;
        private Button LoginBtn;
        private PictureBox pictureBox9;
        private Label Register_btn;
    }
}
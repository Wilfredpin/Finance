namespace Finance
{
    partial class Users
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Users));
            pictureBox9 = new PictureBox();
            Addbtn = new Button();
            label1 = new Label();
            PhoneTb = new TextBox();
            label8 = new Label();
            UnameTb = new TextBox();
            label7 = new Label();
            label2 = new Label();
            AddressTb = new TextBox();
            label3 = new Label();
            PasswordTb = new TextBox();
            label4 = new Label();
            DOB = new DateTimePicker();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            SuspendLayout();
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(531, 9);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(29, 37);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 93;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox9_Click;
            // 
            // Addbtn
            // 
            Addbtn.BackColor = Color.DarkGoldenrod;
            Addbtn.Font = new Font("DM Sans 14pt", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Addbtn.ForeColor = Color.Black;
            Addbtn.Location = new Point(135, 625);
            Addbtn.Name = "Addbtn";
            Addbtn.Size = new Size(247, 44);
            Addbtn.TabIndex = 92;
            Addbtn.Text = "Add";
            Addbtn.UseVisualStyleBackColor = false;
            Addbtn.Click += Addbtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(138, 241);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 90;
            label1.Text = "Phone";
            // 
            // PhoneTb
            // 
            PhoneTb.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PhoneTb.Location = new Point(141, 275);
            PhoneTb.Name = "PhoneTb";
            PhoneTb.Size = new Size(247, 30);
            PhoneTb.TabIndex = 91;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(135, 84);
            label8.Name = "label8";
            label8.Size = new Size(110, 25);
            label8.TabIndex = 88;
            label8.Text = "User Name";
            // 
            // UnameTb
            // 
            UnameTb.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UnameTb.Location = new Point(138, 118);
            UnameTb.Name = "UnameTb";
            UnameTb.Size = new Size(247, 30);
            UnameTb.TabIndex = 89;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Clash Display Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(202, 9);
            label7.Name = "label7";
            label7.Size = new Size(171, 39);
            label7.TabIndex = 87;
            label7.Text = "Add Text";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(138, 395);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 94;
            label2.Text = "Address";
            // 
            // AddressTb
            // 
            AddressTb.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddressTb.Location = new Point(141, 429);
            AddressTb.Multiline = true;
            AddressTb.Name = "AddressTb";
            AddressTb.Size = new Size(247, 86);
            AddressTb.TabIndex = 95;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(138, 317);
            label3.Name = "label3";
            label3.Size = new Size(99, 25);
            label3.TabIndex = 96;
            label3.Text = "Password";
            // 
            // PasswordTb
            // 
            PasswordTb.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTb.Location = new Point(141, 351);
            PasswordTb.Name = "PasswordTb";
            PasswordTb.Size = new Size(247, 30);
            PasswordTb.TabIndex = 97;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(135, 164);
            label4.Name = "label4";
            label4.Size = new Size(118, 25);
            label4.TabIndex = 99;
            label4.Text = "Date of Birh";
            // 
            // DOB
            // 
            DOB.Font = new Font("DM Sans 14pt", 10.1999989F);
            DOB.Format = DateTimePickerFormat.Short;
            DOB.Location = new Point(138, 192);
            DOB.Name = "DOB";
            DOB.Size = new Size(241, 30);
            DOB.TabIndex = 100;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt", 10.1999989F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(235, 685);
            label5.Name = "label5";
            label5.Size = new Size(48, 22);
            label5.TabIndex = 101;
            label5.Text = "Back";
            label5.Click += label5_Click;
            // 
            // Users
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(579, 779);
            Controls.Add(label5);
            Controls.Add(DOB);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(PasswordTb);
            Controls.Add(label2);
            Controls.Add(AddressTb);
            Controls.Add(pictureBox9);
            Controls.Add(Addbtn);
            Controls.Add(label1);
            Controls.Add(PhoneTb);
            Controls.Add(label8);
            Controls.Add(UnameTb);
            Controls.Add(label7);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Users";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users";
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox9;
        private Button Addbtn;
        private Label label1;
        private TextBox PhoneTb;
        private Label label8;
        private TextBox UnameTb;
        private Label label7;
        private Label label2;
        private TextBox AddressTb;
        private Label label3;
        private TextBox PasswordTb;
        private Label label4;
        private DateTimePicker DOB;
        private Label label5;
    }
}
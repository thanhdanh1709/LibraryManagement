namespace GUI
{
    partial class SinUp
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
            this.txt_nameAccount = new System.Windows.Forms.TextBox();
            this.txt_passAcount = new System.Windows.Forms.TextBox();
            this.txt_repeatAccount = new System.Windows.Forms.TextBox();
            this.txt_fullName = new System.Windows.Forms.TextBox();
            this.txt_class = new System.Windows.Forms.TextBox();
            this.txt_phoneNumber = new System.Windows.Forms.TextBox();
            this.btn_SingUp = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_exit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_nameAccount
            // 
            this.txt_nameAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nameAccount.Location = new System.Drawing.Point(429, 51);
            this.txt_nameAccount.Multiline = true;
            this.txt_nameAccount.Name = "txt_nameAccount";
            this.txt_nameAccount.Size = new System.Drawing.Size(255, 34);
            this.txt_nameAccount.TabIndex = 0;
            this.txt_nameAccount.Text = "Tên tài khoản";
            // 
            // txt_passAcount
            // 
            this.txt_passAcount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_passAcount.Location = new System.Drawing.Point(429, 91);
            this.txt_passAcount.Multiline = true;
            this.txt_passAcount.Name = "txt_passAcount";
            this.txt_passAcount.Size = new System.Drawing.Size(255, 34);
            this.txt_passAcount.TabIndex = 1;
            this.txt_passAcount.Text = "Mật khẩu";
            // 
            // txt_repeatAccount
            // 
            this.txt_repeatAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_repeatAccount.Location = new System.Drawing.Point(429, 131);
            this.txt_repeatAccount.Multiline = true;
            this.txt_repeatAccount.Name = "txt_repeatAccount";
            this.txt_repeatAccount.Size = new System.Drawing.Size(255, 34);
            this.txt_repeatAccount.TabIndex = 2;
            this.txt_repeatAccount.Text = "Nhập lại mật khẩu";
            // 
            // txt_fullName
            // 
            this.txt_fullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fullName.Location = new System.Drawing.Point(429, 171);
            this.txt_fullName.Multiline = true;
            this.txt_fullName.Name = "txt_fullName";
            this.txt_fullName.Size = new System.Drawing.Size(255, 34);
            this.txt_fullName.TabIndex = 3;
            this.txt_fullName.Text = "Họ và tên";
            // 
            // txt_class
            // 
            this.txt_class.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_class.Location = new System.Drawing.Point(429, 211);
            this.txt_class.Multiline = true;
            this.txt_class.Name = "txt_class";
            this.txt_class.Size = new System.Drawing.Size(255, 34);
            this.txt_class.TabIndex = 4;
            this.txt_class.Text = "Lớp hoặc chức vụ";
            // 
            // txt_phoneNumber
            // 
            this.txt_phoneNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_phoneNumber.Location = new System.Drawing.Point(429, 251);
            this.txt_phoneNumber.Multiline = true;
            this.txt_phoneNumber.Name = "txt_phoneNumber";
            this.txt_phoneNumber.Size = new System.Drawing.Size(255, 34);
            this.txt_phoneNumber.TabIndex = 5;
            this.txt_phoneNumber.Text = "Số điện thoại";
            this.txt_phoneNumber.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // btn_SingUp
            // 
            this.btn_SingUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_SingUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SingUp.Location = new System.Drawing.Point(472, 301);
            this.btn_SingUp.Name = "btn_SingUp";
            this.btn_SingUp.Size = new System.Drawing.Size(165, 40);
            this.btn_SingUp.TabIndex = 6;
            this.btn_SingUp.Text = "Đăng ký";
            this.btn_SingUp.UseVisualStyleBackColor = false;
            this.btn_SingUp.Click += new System.EventHandler(this.btn_SingUp_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GUI.Properties.Resources.istockphoto_1446976987_612x612;
            this.pictureBox1.Location = new System.Drawing.Point(22, 29);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(377, 409);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // btn_exit
            // 
            this.btn_exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_exit.Location = new System.Drawing.Point(472, 347);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(165, 40);
            this.btn_exit.TabIndex = 8;
            this.btn_exit.Text = "Thoát";
            this.btn_exit.UseVisualStyleBackColor = false;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // SinUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_SingUp);
            this.Controls.Add(this.txt_phoneNumber);
            this.Controls.Add(this.txt_class);
            this.Controls.Add(this.txt_fullName);
            this.Controls.Add(this.txt_repeatAccount);
            this.Controls.Add(this.txt_passAcount);
            this.Controls.Add(this.txt_nameAccount);
            this.Name = "SinUp";
            this.Text = "SinUp";
            this.Load += new System.EventHandler(this.SinUp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_nameAccount;
        private System.Windows.Forms.TextBox txt_passAcount;
        private System.Windows.Forms.TextBox txt_repeatAccount;
        private System.Windows.Forms.TextBox txt_fullName;
        private System.Windows.Forms.TextBox txt_class;
        private System.Windows.Forms.TextBox txt_phoneNumber;
        private System.Windows.Forms.Button btn_SingUp;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_exit;
    }
}
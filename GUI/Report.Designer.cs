namespace GUI
{
    partial class Report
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.btn_Report = new System.Windows.Forms.Button();
            this.btn_ToExcel = new System.Windows.Forms.Button();
            this.cb_BookReturn = new System.Windows.Forms.RadioButton();
            this.cb_Reader = new System.Windows.Forms.RadioButton();
            this.cb_BookLate = new System.Windows.Forms.RadioButton();
            this.cb_BorrowBook = new System.Windows.Forms.RadioButton();
            this.lv_Report = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Acc = new System.Windows.Forms.ListView();
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtBookName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GUI.Properties.Resources.download__4_1;
            this.pictureBox1.Location = new System.Drawing.Point(-6, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(808, 82);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(265, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(287, 38);
            this.label1.TabIndex = 1;
            this.label1.Text = "Báo cáo thống kê";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_Exit);
            this.groupBox1.Controls.Add(this.btn_Report);
            this.groupBox1.Controls.Add(this.btn_ToExcel);
            this.groupBox1.Controls.Add(this.cb_BookReturn);
            this.groupBox1.Controls.Add(this.cb_Reader);
            this.groupBox1.Controls.Add(this.cb_BookLate);
            this.groupBox1.Controls.Add(this.cb_BorrowBook);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(-6, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(808, 190);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tùy chọn thống kê";
            // 
            // btn_Exit
            // 
            this.btn_Exit.Location = new System.Drawing.Point(611, 103);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(134, 48);
            this.btn_Exit.TabIndex = 6;
            this.btn_Exit.Text = "Thoát";
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // btn_Report
            // 
            this.btn_Report.Location = new System.Drawing.Point(471, 103);
            this.btn_Report.Name = "btn_Report";
            this.btn_Report.Size = new System.Drawing.Size(134, 48);
            this.btn_Report.TabIndex = 5;
            this.btn_Report.Text = "Thống kê";
            this.btn_Report.UseVisualStyleBackColor = true;
            this.btn_Report.Click += new System.EventHandler(this.btn_Report_Click);
            // 
            // btn_ToExcel
            // 
            this.btn_ToExcel.Location = new System.Drawing.Point(501, 19);
            this.btn_ToExcel.Name = "btn_ToExcel";
            this.btn_ToExcel.Size = new System.Drawing.Size(216, 60);
            this.btn_ToExcel.TabIndex = 4;
            this.btn_ToExcel.Text = "Xuất File Excel";
            this.btn_ToExcel.UseVisualStyleBackColor = true;
            this.btn_ToExcel.Click += new System.EventHandler(this.btn_ToExcel_Click);
            // 
            // cb_BookReturn
            // 
            this.cb_BookReturn.AutoSize = true;
            this.cb_BookReturn.Location = new System.Drawing.Point(114, 118);
            this.cb_BookReturn.Name = "cb_BookReturn";
            this.cb_BookReturn.Size = new System.Drawing.Size(154, 33);
            this.cb_BookReturn.TabIndex = 3;
            this.cb_BookReturn.TabStop = true;
            this.cb_BookReturn.Text = "Sách đã trả";
            this.cb_BookReturn.UseVisualStyleBackColor = true;
            this.cb_BookReturn.CheckedChanged += new System.EventHandler(this.cb_BookReturn_CheckedChanged);
            // 
            // cb_Reader
            // 
            this.cb_Reader.AutoSize = true;
            this.cb_Reader.Location = new System.Drawing.Point(114, 164);
            this.cb_Reader.Name = "cb_Reader";
            this.cb_Reader.Size = new System.Drawing.Size(140, 33);
            this.cb_Reader.TabIndex = 2;
            this.cb_Reader.TabStop = true;
            this.cb_Reader.Text = "Tài khoản";
            this.cb_Reader.UseVisualStyleBackColor = true;
            // 
            // cb_BookLate
            // 
            this.cb_BookLate.AutoSize = true;
            this.cb_BookLate.Location = new System.Drawing.Point(114, 72);
            this.cb_BookLate.Name = "cb_BookLate";
            this.cb_BookLate.Size = new System.Drawing.Size(167, 33);
            this.cb_BookLate.TabIndex = 1;
            this.cb_BookLate.TabStop = true;
            this.cb_BookLate.Text = "Sách trễ hạn";
            this.cb_BookLate.UseVisualStyleBackColor = true;
            // 
            // cb_BorrowBook
            // 
            this.cb_BorrowBook.AutoSize = true;
            this.cb_BorrowBook.Location = new System.Drawing.Point(114, 33);
            this.cb_BorrowBook.Name = "cb_BorrowBook";
            this.cb_BorrowBook.Size = new System.Drawing.Size(232, 33);
            this.cb_BorrowBook.TabIndex = 0;
            this.cb_BorrowBook.TabStop = true;
            this.cb_BorrowBook.Text = "Sách đã cho mượn";
            this.cb_BorrowBook.UseVisualStyleBackColor = true;
            // 
            // lv_Report
            // 
            this.lv_Report.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7});
            this.lv_Report.HideSelection = false;
            this.lv_Report.Location = new System.Drawing.Point(-6, 325);
            this.lv_Report.Name = "lv_Report";
            this.lv_Report.Size = new System.Drawing.Size(808, 128);
            this.lv_Report.TabIndex = 3;
            this.lv_Report.UseCompatibleStateImageBehavior = false;
            this.lv_Report.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã Phiếu";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Tên Sách";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Mã Sách";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Thế loại";
            this.columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Ngày Mượn";
            this.columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Ngày trả ";
            this.columnHeader6.Width = 100;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Tình Trạng";
            this.columnHeader7.Width = 100;
            // 
            // lv_Acc
            // 
            this.lv_Acc.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader15,
            this.columnHeader16});
            this.lv_Acc.HideSelection = false;
            this.lv_Acc.Location = new System.Drawing.Point(-6, 325);
            this.lv_Acc.Name = "lv_Acc";
            this.lv_Acc.Size = new System.Drawing.Size(808, 128);
            this.lv_Acc.TabIndex = 4;
            this.lv_Acc.UseCompatibleStateImageBehavior = false;
            this.lv_Acc.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Tên tài khoản";
            this.columnHeader15.Width = 200;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "Mật khẩu";
            this.columnHeader16.Width = 200;
            // 
            // txtBookName
            // 
            this.txtBookName.Location = new System.Drawing.Point(338, 294);
            this.txtBookName.Multiline = true;
            this.txtBookName.Name = "txtBookName";
            this.txtBookName.Size = new System.Drawing.Size(261, 25);
            this.txtBookName.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(184, 287);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 29);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nhập tên file";
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBookName);
            this.Controls.Add(this.lv_Acc);
            this.Controls.Add(this.lv_Report);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Report";
            this.Text = "Report";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton cb_BorrowBook;
        private System.Windows.Forms.ListView lv_Report;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Button btn_Report;
        private System.Windows.Forms.Button btn_ToExcel;
        private System.Windows.Forms.RadioButton cb_BookReturn;
        private System.Windows.Forms.RadioButton cb_Reader;
        private System.Windows.Forms.RadioButton cb_BookLate;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ListView lv_Acc;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.TextBox txtBookName;
        private System.Windows.Forms.Label label2;
    }
}
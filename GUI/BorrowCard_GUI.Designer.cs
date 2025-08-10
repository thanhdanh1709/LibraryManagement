namespace GUI
{
    partial class BorrowCard_GUI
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_idcart2 = new System.Windows.Forms.Label();
            this.lbl_idcart3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.bntExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_BookStatus = new System.Windows.Forms.TextBox();
            this.txt_DateReturn = new System.Windows.Forms.TextBox();
            this.txt_DateBorrow = new System.Windows.Forms.TextBox();
            this.ccb_IDStaff = new System.Windows.Forms.ComboBox();
            this.ccb_IDReader = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lv_BorrowCard = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lbl_IDCard = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(421, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Phiếu Mượn";
            // 
            // lbl_idcart2
            // 
            this.lbl_idcart2.AutoSize = true;
            this.lbl_idcart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_idcart2.Location = new System.Drawing.Point(755, 38);
            this.lbl_idcart2.Name = "lbl_idcart2";
            this.lbl_idcart2.Size = new System.Drawing.Size(93, 25);
            this.lbl_idcart2.TabIndex = 1;
            this.lbl_idcart2.Text = "Mã phiếu";
            // 
            // lbl_idcart3
            // 
            this.lbl_idcart3.AutoSize = true;
            this.lbl_idcart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_idcart3.Location = new System.Drawing.Point(851, -28);
            this.lbl_idcart3.Name = "lbl_idcart3";
            this.lbl_idcart3.Size = new System.Drawing.Size(93, 25);
            this.lbl_idcart3.TabIndex = 2;
            this.lbl_idcart3.Text = "Mã phiếu";
            this.lbl_idcart3.Click += new System.EventHandler(this.lbl_IDCard_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.bntExit);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.lbl_idcart3);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnAddBook);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_BookStatus);
            this.groupBox1.Controls.Add(this.txt_DateReturn);
            this.groupBox1.Controls.Add(this.txt_DateBorrow);
            this.groupBox1.Controls.Add(this.ccb_IDStaff);
            this.groupBox1.Controls.Add(this.ccb_IDReader);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 66);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1039, 278);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin:";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // bntExit
            // 
            this.bntExit.Location = new System.Drawing.Point(848, 213);
            this.bntExit.Name = "bntExit";
            this.bntExit.Size = new System.Drawing.Size(106, 45);
            this.bntExit.TabIndex = 14;
            this.bntExit.Text = "Thoát";
            this.bntExit.UseVisualStyleBackColor = true;
            this.bntExit.Click += new System.EventHandler(this.bntExit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(639, 213);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(106, 45);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(337, 213);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(186, 45);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "Tạo phiếu mượn";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(77, 208);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(161, 55);
            this.btnAddBook.TabIndex = 10;
            this.btnAddBook.Text = "Thêm đầu sách";
            this.btnAddBook.UseVisualStyleBackColor = true;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(477, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(159, 25);
            this.label6.TabIndex = 9;
            this.label6.Text = "Tình Trạng Sách";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(543, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Ngày Trả";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(523, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Ngày Mượn";
            // 
            // txt_BookStatus
            // 
            this.txt_BookStatus.Location = new System.Drawing.Point(658, 125);
            this.txt_BookStatus.Multiline = true;
            this.txt_BookStatus.Name = "txt_BookStatus";
            this.txt_BookStatus.Size = new System.Drawing.Size(337, 30);
            this.txt_BookStatus.TabIndex = 6;
            this.txt_BookStatus.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txt_DateReturn
            // 
            this.txt_DateReturn.Location = new System.Drawing.Point(658, 89);
            this.txt_DateReturn.Multiline = true;
            this.txt_DateReturn.Name = "txt_DateReturn";
            this.txt_DateReturn.Size = new System.Drawing.Size(337, 30);
            this.txt_DateReturn.TabIndex = 5;
            // 
            // txt_DateBorrow
            // 
            this.txt_DateBorrow.Location = new System.Drawing.Point(658, 53);
            this.txt_DateBorrow.Multiline = true;
            this.txt_DateBorrow.Name = "txt_DateBorrow";
            this.txt_DateBorrow.Size = new System.Drawing.Size(337, 30);
            this.txt_DateBorrow.TabIndex = 4;
            this.txt_DateBorrow.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // ccb_IDStaff
            // 
            this.ccb_IDStaff.FormattingEnabled = true;
            this.ccb_IDStaff.Location = new System.Drawing.Point(199, 93);
            this.ccb_IDStaff.Name = "ccb_IDStaff";
            this.ccb_IDStaff.Size = new System.Drawing.Size(207, 33);
            this.ccb_IDStaff.TabIndex = 3;
            // 
            // ccb_IDReader
            // 
            this.ccb_IDReader.FormattingEnabled = true;
            this.ccb_IDReader.Location = new System.Drawing.Point(199, 50);
            this.ccb_IDReader.Name = "ccb_IDReader";
            this.ccb_IDReader.Size = new System.Drawing.Size(207, 33);
            this.ccb_IDReader.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Mã Nhân Viên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mã Khách Hàng";
            // 
            // lv_BorrowCard
            // 
            this.lv_BorrowCard.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
            this.lv_BorrowCard.FullRowSelect = true;
            this.lv_BorrowCard.HideSelection = false;
            this.lv_BorrowCard.Location = new System.Drawing.Point(3, 350);
            this.lv_BorrowCard.Name = "lv_BorrowCard";
            this.lv_BorrowCard.Size = new System.Drawing.Size(1039, 197);
            this.lv_BorrowCard.TabIndex = 4;
            this.lv_BorrowCard.UseCompatibleStateImageBehavior = false;
            this.lv_BorrowCard.View = System.Windows.Forms.View.Details;
            this.lv_BorrowCard.SelectedIndexChanged += new System.EventHandler(this.lv_BorrowCard_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã Phiếu";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Họ Tên Người Mượn";
            this.columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Lớp";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Số Điện Thoại";
            this.columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Tên Người Lập";
            this.columnHeader5.Width = 150;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Số Lượng Mượn Sách";
            this.columnHeader6.Width = 200;
            // 
            // lbl_IDCard
            // 
            this.lbl_IDCard.AutoSize = true;
            this.lbl_IDCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IDCard.Location = new System.Drawing.Point(755, 38);
            this.lbl_IDCard.Name = "lbl_IDCard";
            this.lbl_IDCard.Size = new System.Drawing.Size(93, 25);
            this.lbl_IDCard.TabIndex = 5;
            this.lbl_IDCard.Text = "Mã phiếu";
            this.lbl_IDCard.Click += new System.EventHandler(this.label7_Click);
            // 
            // BorrowCard_GUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 559);
            this.Controls.Add(this.lbl_IDCard);
            this.Controls.Add(this.lv_BorrowCard);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lbl_idcart2);
            this.Controls.Add(this.label1);
            this.Name = "BorrowCard_GUI";
            this.Text = "BorrowCard_GUI";
            this.Load += new System.EventHandler(this.BorrowCard_GUI_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_idcart2;
        private System.Windows.Forms.Label lbl_idcart3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView lv_BorrowCard;
        private System.Windows.Forms.TextBox txt_DateBorrow;
        private System.Windows.Forms.ComboBox ccb_IDStaff;
        private System.Windows.Forms.ComboBox ccb_IDReader;
        private System.Windows.Forms.TextBox txt_BookStatus;
        private System.Windows.Forms.TextBox txt_DateReturn;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bntExit;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.Label lbl_IDCard;
    }
}
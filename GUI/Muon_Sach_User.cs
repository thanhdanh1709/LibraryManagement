using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class Muon_Sach_User : Form
    {
        public Muon_Sach_User()
        {
            InitializeComponent();
        }

        private void btn_Confirm_Click(object sender, EventArgs e)
        {
            BorrowCard bc = new BorrowCard();
            bc.idReader = txt_IdReader.Text.Trim();
            bc.idbook = txt_IdBook.Text.Trim();
            bc.dateborrow = txt_DateBorrow.Text;
            bc.dateReturn = txt_DateReturn.Text;

            Muon_Sach_User_BLL msuBLL = new Muon_Sach_User_BLL();
            bool kt = msuBLL.AddBorrowCard(bc);
            msuBLL.updateAmountBLL(txt_IdBook.Text.Trim());
            if (kt)
            {
                DialogResult result = MessageBox.Show("Lập phiếu mượn thành công!\nBạn có muốn quay lại không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result == DialogResult.OK)
                {
                    MainUser m = new MainUser();
                    m.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Lập thất bại!");
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Muon_Sach_User_Load(object sender, EventArgs e)
        {

            Muon_Sach_User_BLL msuBLL = new Muon_Sach_User_BLL();
            // Load mã phiếu tự động
            lbl_IdBorrowCard.Text = msuBLL.GetIDCard().ToString();
            // Tự động điền thông tin khách hàng
            string tendangnhap = Login.tendangnhap;
            Reader reader = msuBLL.ShowInfoReader(tendangnhap);
            txt_IdReader.Text = reader.ID.ToString();
            txt_NameReader.Text = reader.name.ToString();
            txt_Class.Text = reader.classMate.ToString();
            txt_SDT.Text = reader.phoneNumber.ToString();
            // tự động điền thông tin sách
            string idbook = MainUser.idbook;
            Book b = msuBLL.ShowInfoBook(idbook);
            txt_IdBook.Text = MainUser.idbook.ToString();
            txt_NameBook.Text = b.namebook.ToString();
            txt_Category.Text = b.category.ToString();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            MainUser mu = new MainUser();
            mu.Show();
            this.Hide();
        }
    }
}

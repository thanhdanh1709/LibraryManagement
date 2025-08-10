using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using DAL;
using BLL;

namespace GUI
{
    public partial class BorrowCard_GUI : Form
    {
        public BorrowCard_GUI()
        {
            InitializeComponent();
        }
        private void ShowBorrowCard()
        {
            BorrowCard_BLL bcBLL = new BorrowCard_BLL();
            List<BorrowCard> lbc = bcBLL.ShowBorrowCard();
            lv_BorrowCard.Items.Clear();
            foreach (BorrowCard bc in lbc)
            {
                ListViewItem item = new ListViewItem(bc.idcart);
                item.SubItems.Add(bc.nameReader);
                item.SubItems.Add(bc.classMate);
                item.SubItems.Add(bc.numberPhone);
                item.SubItems.Add(bc.nameStaff);
                item.SubItems.Add(bc.amount.ToString());
                lv_BorrowCard.Items.Add(item);
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // lấy list mã sách mượn từ form con
            List<BorrowCard> listBorrow = new List<BorrowCard>();
            listBorrow = BorrowCard_child_.listBookBorrow;

            if (listBorrow.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đầu sách");
            }

            else
            {
                string[] idcard = lbl_idcart3.Text.Split(':');

                // Cập nhật mã phiếu vào đối tượng card
                foreach (BorrowCard card in listBorrow)
                {
                    card.idcart = idcard[1].Trim();
                }

                BorrowCard bc = new BorrowCard();
                bc.idReader = ccb_IDReader.Text;
                bc.idStaff = ccb_IDStaff.Text;
                //bc.idbook = ccb_IDBook.Text;
                bc.dateborrow = txt_DateBorrow.Text;
                bc.dateReturn = txt_DateReturn.Text;
                bc.bookstatus = txt_BookStatus.Text;

                BorrowCard_BLL bcBLL = new BorrowCard_BLL();
                bcBLL.detailPayBLL(listBorrow, idcard[1].Trim(), bc);
                bool kt = bcBLL.AddBorrowCard(bc, idcard[1].Trim());
                if (kt)
                {
                    MessageBox.Show("Lập phiếu mượn thành công!");
                    ShowBorrowCard();
                }
                else
                {
                    MessageBox.Show("Lập thất bại!");
                }
            }
        }
        private void LoadIdReader()
        {
            BorrowCard_BLL bcBLL = new BorrowCard_BLL();
            List<Reader> customers = bcBLL.AddIDReader();
            ccb_IDReader.DataSource = customers;
            ccb_IDReader.DisplayMember = "Ma_DG"; // Hiển thị tên khách hàng lên ComboBox
            ccb_IDReader.ValueMember = "ID"; // Lấy ID khách hàng khi chọn từ ComboBox
        }
        private void LoadIdStaff()
        {
            BorrowCard_BLL bcBLL = new BorrowCard_BLL();
            List<Reader> customers = bcBLL.AddIDStaff();
            ccb_IDStaff.DataSource = customers;
            ccb_IDStaff.DisplayMember = "Ma_NV"; // Hiển thị tên khách hàng lên ComboBox
            ccb_IDStaff.ValueMember = "ID"; // Lấy ID khách hàng khi chọn từ ComboBox
        }
        private void LoadIdBook()
        {
            BorrowCard_BLL bcBLL = new BorrowCard_BLL();
            List<Reader> customers = bcBLL.AddIDBook();
            //ccb_IDBook.DataSource = customers;
            //ccb_IDBook.DisplayMember = "MaSach"; // Hiển thị tên khách hàng lên ComboBox
            //ccb_IDBook.ValueMember = "ID"; // Lấy ID khách hàng khi chọn từ ComboBox
        }
        private void BorrowCard_GUI_Load(object sender, EventArgs e)
        {
            ShowBorrowCard();
            LoadIdReader();
            LoadIdStaff();
            LoadIdBook();
            lbl_idcart3.Visible = false;
            lbl_idcart2.Visible = false;
            BorrowCard_BLL bcBLL = new BorrowCard_BLL();
            lbl_idcart3.Text = bcBLL.GetIDCard();
        }

        private void lbl_IDCard_Click(object sender, EventArgs e)
        {

        }

        private void bntExit_Click(object sender, EventArgs e)
        {
            Mian m = new Mian();
            m.Show();
            this.Hide();
        }
        public static string cardID = "";
        public static string nameUser = "";
        public static string phoneNumber = "";
        private void btn_detail_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            BorrowCard_child_ formBrCar = new BorrowCard_child_();
            this.Hide();
            formBrCar.Show();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            BorrowCard bc = new BorrowCard();
            BorrowCard_BLL bcBLL = new BorrowCard_BLL();
            bc.idcart = lbl_idcart3.Text;
            List<Book> listbook = bcBLL.updateAmountBookBLL(bc.idcart);

            bool kq = bcBLL.DeLeteBorrowCard(bc);
            if (kq)
            {
                MessageBox.Show("Xóa thành công!");
                ShowBorrowCard();
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        private void lv_BorrowCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_BorrowCard.SelectedItems.Count > 0)
            {
                lbl_IDCard.Visible = false;
                lbl_idcart2.Visible = true;
                lbl_idcart2.Text = "Mã phiếu: ";
                lbl_idcart3.Visible = true;
                ListViewItem lsv = lv_BorrowCard.SelectedItems[0];
                lbl_idcart3.Text = lsv.SubItems[0].Text;
                cardID = lbl_idcart3.Text;
                nameUser = lsv.SubItems[1].Text;
                phoneNumber = lsv.SubItems[3].Text;


            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

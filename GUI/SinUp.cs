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
    public partial class SinUp : Form
    {
        public SinUp()
        {
            InitializeComponent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_SingUp_Click(object sender, EventArgs e)
        {
            AccountBLL account = new AccountBLL();
            Accounts acc = new Accounts();
            acc.nameUser = txt_nameAccount.Text.Trim();
            acc.password = txt_passAcount.Text.Trim();
            acc.fullName = txt_fullName.Text.Trim();
            acc.Class = txt_class.Text.Trim();
            acc.numberPhone = txt_phoneNumber.Text.Trim();

            if (txt_nameAccount.Text == "" || txt_passAcount.Text == "" || txt_repeatAccount.Text == "" || txt_fullName.Text == "" || txt_class.Text == "" || txt_phoneNumber.Text == "")
            {
                MessageBox.Show("Vui lòng điền đủ thông tin");
            }
            else if (txt_nameAccount.Text == "")
            {
                MessageBox.Show("Vui lòng điền tên đăng nhập!");
            }
            else if (txt_passAcount.Text != txt_repeatAccount.Text)
            {
                MessageBox.Show("Vui lòng nhập 2 mật khẩu giống nhau!");
            }
            else if (txt_fullName.Text == "")
            {
                MessageBox.Show("Vui lòng điền họ và tên!");
            }
            else if (txt_class.Text == "")
            {
                MessageBox.Show("Vui lòng điền lớp hoặc chức vụ");
            }
            else if (txt_phoneNumber.Text == "")
            {
                MessageBox.Show("Vui lòng điền số điện thoại!");
            }
            else
            {
                if (account.accountCreate(acc))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại !");
                }
                else
                {
                    if (account.CheckUserAcc(acc))
                    {
                        MessageBox.Show("Số điện thoại đã được đăng ký !");
                    }
                    else
                    {
                        MessageBox.Show("Đăng ký tài khoản thành công");
                        Login loginForm = new Login();
                        loginForm.Show();
                        this.Hide();
                    }
                }
            }
        }

        private void SinUp_Load(object sender, EventArgs e)
        {

        }

        private void btn_exit_Click(object sender, EventArgs e)
        {

          
                    Login loginForm = new Login();
                    loginForm.Show();
                    this.Hide();
                
           
        }
    }
}

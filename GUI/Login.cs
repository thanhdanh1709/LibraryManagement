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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void txt_pass_TextChanged(object sender, EventArgs e)
        {
            txt_pass.PasswordChar = '*';
        }

        private void checkBoxPass_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxPass.Checked)
            {
                txt_pass.PasswordChar = '\0';
            }
            else
            {
                txt_pass.PasswordChar = '*';
            }
        }

        private void btn_Sinup_Click(object sender, EventArgs e)
        {
            SinUp signupFrom = new SinUp();
            signupFrom.Show();
            this.Hide();
        }
        public static string tendangnhap;
        public static string fullname;
        private void btn_Login_Click(object sender, EventArgs e)
        {
            AccountBLL account = new AccountBLL();
            Accounts acc = new Accounts();

            acc.nameUser = txt_name.Text.Trim();
            acc.password = txt_pass.Text.Trim();

            if (account.checkAccount(acc))
            {

                acc.nameUser = txt_name.Text;
                if (account.CheckPermision(acc) > 1)
                {
                    Mian main = new Mian();
                    fullname = account.getUserName(acc).ToString();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MainChoUser_GUI mcu = new MainChoUser_GUI();
                    fullname = account.getUserName(acc);
                    tendangnhap = txt_name.Text;
                    mcu.Show();
                    this.Hide();
                }

            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu");
            }
        }
    }
}

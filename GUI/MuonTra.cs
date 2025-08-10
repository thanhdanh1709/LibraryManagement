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
    public partial class MuonTra : Form
    {
        public MuonTra()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            BorrowCard_GUI br = new BorrowCard_GUI();
            br.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            PhieuTraForm rt = new PhieuTraForm();
            rt.Show();
            this.Hide();
        }
    }
}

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
    public partial class MainChoUser_GUI : Form
    {
        public MainChoUser_GUI()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            MainUser mu = new MainUser();
            mu.Show();
            this.Hide();
        }
    }
}

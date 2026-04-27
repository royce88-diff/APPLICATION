using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPLICATION
{
    public partial class INSTRUCTORDASH : Form
    {
        public INSTRUCTORDASH()
        {
            InitializeComponent();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            FORM_LOGIN open1 = new FORM_LOGIN();
            open1.Show();
            this.Hide();

        }
    }
}

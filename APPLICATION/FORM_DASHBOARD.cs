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
    public partial class FORM_DASHBOARD : Form
    {
        public FORM_DASHBOARD()
        {
            InitializeComponent();
        }

        private void reset()
        {
            btn_enrollment.ForeColor = Color.White;
            btn_enrollment.BackColor = Color.Black;

            btn_grade.ForeColor = Color.White;
            btn_grade.BackColor = Color.Black;

            btn_biling.ForeColor = Color.White;
            btn_biling.BackColor = Color.Black;

            btn_subject.ForeColor = Color.White;
            btn_subject.BackColor = Color.Black;


        }

        private void btn_enrollment_Click(object sender, EventArgs e)
        {
            reset();
            btn_enrollment.ForeColor = Color.Black;
            btn_enrollment.BackColor = Color.White;

            PANEL_ENROLLMENT.BringToFront();
        }

        private void btn_grade_Click(object sender, EventArgs e)
        {
            reset();
            btn_grade.ForeColor = Color.Black;
            btn_grade.BackColor = Color.White;

            PANEL_GRADE.BringToFront();
        }

        private void btn_biling_Click(object sender, EventArgs e)
        {
            reset();
            btn_biling.ForeColor = Color.Black;
            btn_biling.BackColor = Color.White;

            PANEL_BILING.BringToFront();
        }

        private void btn_subject_Click(object sender, EventArgs e)
        {
            reset();
            btn_subject.ForeColor = Color.Black;
            btn_subject.BackColor = Color.White;

            PANEL_SUBJECT.BringToFront();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            FORM_LOGIN open1 = new FORM_LOGIN();
            open1.Show();
            this.Hide();
        }
    }
}

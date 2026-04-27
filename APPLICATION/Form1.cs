using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using APPLICATION.SERVICES;

namespace APPLICATION
{
    public partial class FORM_LOGIN : Form
    {
        public FORM_LOGIN()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void link_register_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FORM_REGISTER toregsitrer = new FORM_REGISTER();  
            toregsitrer.Show();
            this.Hide();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (txb_password.Text == "" || txb_username.Text == "")
            {

               MessageBox.Show( "Please enter ID and Password");
                return;
            }
            LoginRegiter auth = new LoginRegiter();

            var user = auth.Login(txb_username.Text, txb_password.Text);

            if (user.Role == "INSTRUCTOR" && !user.IsApproved)
            {
                MessageBox.Show("Instructor account awaiting approval.");
                return;
            }
            else if (user.Role == "INSTRUCTOR" && user.IsApproved)
            {
                INSTRUCTORDASH toinstra = new INSTRUCTORDASH();
                toinstra.Show();
                this.Hide();
            }

            if (user.Role == "STUDENT" && !user.IsActive)
            {
                MessageBox.Show("Instructor account awaiting approval.");
                return;
            }
            else if (user.Role == "STUDENT" && user.IsActive)
            {
                FORM_DASHBOARD open1 = new FORM_DASHBOARD();
                open1.Show();
                this.Hide();
            }

            /*
            SessionManager.CurrentUser = user;

            var logSvc = new EventLogService();
            logSvc.AddLog(
                user.UserId,
                "LOGIN_SUCCESS",
                "USER",
                user.UserId.ToString(),
                "{\"username\":\"" + user.Username + "\",\"role\":\"" + user.Role + "\"}"
            );
            RedirectUser(user);*/
        }
    }
}

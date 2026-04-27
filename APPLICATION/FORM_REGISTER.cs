using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using APPLICATION.MODELS;
using APPLICATION.SERVICES;
using MySql.Data.MySqlClient;

namespace APPLICATION
{
    public partial class FORM_REGISTER : Form
    {
        public FORM_REGISTER()
        {
            InitializeComponent();
        }

        private void link_register_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            FORM_LOGIN torlogin = new FORM_LOGIN();
            torlogin.Show();
            this.Hide();
        }
      

  
        private void rb_instructor_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_instructor.Checked == false)
            {
                txb_course.Enabled = true;
                cb_yearlevel.Enabled = true;

                lb_course.ForeColor = Color.White;
                lb_yearlevel.ForeColor = Color.White;
                txb_course.BackColor = Color.White;
                cb_yearlevel.BackColor = Color.White;

            }
            else
            {

                txb_course.Enabled = false;
                cb_yearlevel.Enabled = false;
                txb_course.Clear();
                cb_yearlevel.SelectedIndex = -1;
                cb_yearlevel.Text = "";

                lb_course.ForeColor = Color.Gray;
                lb_yearlevel.ForeColor = Color.Gray;
                txb_course.BackColor = Color.Gray;
                cb_yearlevel.BackColor = Color.Gray;

            }
        }

        private void rb_student_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void btn_signup_Click(object sender, EventArgs e)
        {

            if (rb_instructor.Checked == true)
            {
                if (rb_instructor == null || rb_student == null ||
                    string.IsNullOrWhiteSpace(txb_lastname.Text) ||
               string.IsNullOrWhiteSpace(txb_name.Text) ||
               string.IsNullOrWhiteSpace(txb_username.Text) ||
               string.IsNullOrWhiteSpace(txb_email.Text) ||
               string.IsNullOrWhiteSpace(txb_password.Text) ||
               string.IsNullOrWhiteSpace(txb_confirmpassword.Text))
                {
                    CHANGER.Text = "Please Complete FOrm*";
                    return;
                }

                if ((txb_password.Text) != (txb_confirmpassword.Text))
                {
                    CHANGER.Text = "*Password Do Not Match*";
                    return;
                }

                var auth = new LoginRegiter();

                var user = new USER
                {
                    FirstName = txb_name.Text.Trim(),
                    LastName = txb_lastname.Text.Trim(),
                    Username = txb_username.Text.Trim(),
                    Email = txb_email.Text.Trim(),
                    PasswordHash = txb_password.Text, // will be hashed inside service
                    Role = "INSTRUCTOR"
                };

                bool ok = auth.Register(user);

                if (!ok)
                {
                    MessageBox.Show("Registration failed. Username/email may already exist.");
                    return;
                }
                else
                {
                    CHANGER.Text = "*SUCCESSFULL!";
                    txb_lastname.Clear();
                    txb_name.Clear();
                    txb_email.Clear();
                    txb_username.Clear();
                    txb_password.Clear();
                    txb_confirmpassword.Clear();
                    txb_course.Clear();
                }
            }
            else
            {
                if (rb_student.Checked == true)
                {
                    int yearLevel = 0;
                    if (cb_yearlevel.SelectedIndex > 0)
                    {
                        yearLevel = Convert.ToInt32(cb_yearlevel.SelectedItem);
                    }
                    if (string.IsNullOrWhiteSpace(txb_lastname.Text) ||
                   string.IsNullOrWhiteSpace(txb_name.Text) ||
                   string.IsNullOrWhiteSpace(txb_username.Text) ||
                   string.IsNullOrWhiteSpace(txb_email.Text) ||
                   string.IsNullOrWhiteSpace(txb_password.Text) ||
                   string.IsNullOrWhiteSpace(txb_confirmpassword.Text) ||
                   string.IsNullOrWhiteSpace(txb_course.Text) ||
                      yearLevel == 0 )
                    {
                        CHANGER.Text = "Please Complete FOrm*";
                        return;
                    }

                    if ((txb_password.Text) != (txb_confirmpassword.Text))
                    {
                        CHANGER.Text = "*Password Do Not Match*";
                        return;
                    }

                    var auth = new LoginRegiter();

                    var user = new USER
                    {
                        FirstName = txb_name.Text.Trim(),
                        LastName = txb_lastname.Text.Trim(),
                        Username = txb_username.Text.Trim(),
                        Email = txb_email.Text.Trim(),
                        PasswordHash = txb_password.Text, // will be hashed inside service
                        Role = "STUDENT"
                    };

                    bool ok = auth.Register(user);

                    if (!ok)
                    {
                        MessageBox.Show("Registration failed. Username/email may already exist.");
                        return;
                    }
                    else
                    {
                        CHANGER.Text = "*SUCCESSFULL!";
                        txb_lastname.Clear();
                        txb_name.Clear();
                        txb_email.Clear();
                        txb_username.Clear();
                        txb_password.Clear();
                        txb_confirmpassword.Clear();
                        txb_course.Clear();
                        cb_yearlevel.SelectedIndex = -1;
                    }
                }


            } 
             



        }

       
    }
}

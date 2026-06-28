using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            DialogResult resEx = MessageBox.Show("Are you sure, Do you really want to Exit..?",
                "Exit",
            MessageBoxButtons.YesNo,MessageBoxIcon.Information);
            if(resEx==DialogResult.Yes)
            {Application.Exit();}
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPw.Clear();
            txtUser.Clear();
            txtUser.Focus();
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            {
                String User,Password;
                User = txtUser.Text;
                Password = txtPw.Text;
                if (User.Length == 0 || Password.Length == 0)
                {
                    MessageBox.Show("Username or Password cannot be Empty!", "ERROR!", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtUser.Focus();

                }
                else if (User == "Admin" && Password == "Skills@123")
                {
                    MessageBox.Show("Logged in successfully!", "Login Sucessfull!", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    Form2 frm = new Form2();
                    frm.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Invalid Login credentials, Please check Username and Password and try again.", "Invalid Login Details", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtPw.Text = "";
                    txtUser.Text = "";
                    txtUser.Focus();
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtPw.PasswordChar == '*')
            {
                button1.BringToFront();
                txtPw.PasswordChar = '\0';
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtPw.PasswordChar == '\0')
            {
                button2.BringToFront();
                txtPw.PasswordChar = '*';
            }
        }
    
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApplication2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            hide();
        }

        SqlDataAdapter SqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();

        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-0G0QAT7;Initial Catalog=Student;Integrated Security=True");

        String gen, sid;

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void hide()
        {
            txtFname.Text = "";
            txtLname.Text = "";
            dateTimePicker1.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtMobile.Text = "";
            txthome.Text = "";
            txtParent.Text = "";
            txtNic.Text = "";
            txtContacct.Text = "";
            radioMale.Checked = false;
            radioFemale.Checked = false;
            btnReg.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            comboBox1.Focus();

        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txthome_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           

            txtFname.Clear();
            txtLname.Clear();

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = " ";

            radioFemale.Checked = false;
            radioMale.Checked = false;

            txtAddress.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txthome.Clear();
            txtParent.Clear();
            txtNic.Clear();
            txtContacct.Clear();

            
        }

        private void linkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult resEx = MessageBox.Show("Are you sure you want to Exit?",
                "Confirm exit!",
            MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resEx == DialogResult.Yes)
            { Application.Exit(); }
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioFemale.Checked == true) { gen = "Female"; }
                else if (radioMale.Checked == true) { gen = "Male"; }

                String queSave = "INSERT INTO Student VALUES('" + comboBox1.Text + "','" + txtFname.Text + "','" + txtLname.Text + "','" + dateTimePicker1.Text + "','" + gen + "' ,'" + txtAddress.Text + "','" + txtEmail.Text + "','" + txtMobile.Text + "','" + txthome.Text + "', '" + txtParent.Text + "','" + txtNic.Text + "','" + txtContacct.Text + "')";

                con.Open();
                cmd = new SqlCommand(queSave, con);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Customer ID:" + comboBox1.Text + "Record Added Succesfully", "Register Student",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);


                con.Close();
                Form3 frm = new Form3();
                frm.Show();
                this.Hide();
            }

            catch (Exception SaveErr)
            {
                MessageBox.Show("Error while Save..." + Environment.NewLine + SaveErr);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex > 0)
                {
                  

                    sid = comboBox1.SelectedItem.ToString();

                    String queData = "SELECT * FROM Student WHERE regNo ='" + sid + "'";

                    con.Open();
                    cmd = new SqlCommand(queData, con);
                    SqlDataReader R = cmd.ExecuteReader();

                    while (R.Read())
                    {
                        txtFname.Text = R.GetValue(1).ToString();
                        txtLname.Text = R.GetValue(2).ToString();
                        dateTimePicker1.Text = R.GetValue(3).ToString();
                        gen = R.GetValue(4).ToString();
                        txtAddress.Text = R.GetValue(5).ToString();
                        txtEmail.Text = R.GetValue(6).ToString();
                        txtMobile.Text = R.GetValue(7).ToString();
                        txthome.Text = R.GetValue(8).ToString();
                        txtParent.Text = R.GetValue(9).ToString();
                        txtNic.Text = R.GetValue(10).ToString();
                        txtContacct.Text = R.GetValue(11).ToString();
                    }

                    if (gen.Equals("Male")) { radioMale.Checked = true; }
                    else if (gen.Equals("Female")) { radioFemale.Checked = true; }

                    con.Close();

                    btnReg.Enabled = false;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                }
                else
                {
                    txtFname.Text = "";
                    txtLname.Text = "";
                    dateTimePicker1.Text = "";
                    txtAddress.Text = "";
                    txtEmail.Text = "";
                    txtMobile.Text = "";
                    txthome.Text = "";
                    txtParent.Text = "";
                    txtNic.Text = "";
                    txtContacct.Text = "";
                    radioMale.Checked = false;
                    radioFemale.Checked = false;
                }
            }
            catch (Exception SelErr)
            {
                MessageBox.Show("Error while Select ID..." + Environment.NewLine + SelErr);
            }          
        }

        private void radioFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                sid = comboBox1.Text;

                if (radioFemale.Checked == true) { gen = "Female"; }
                else if (radioMale.Checked == true) { gen = "Male"; }

                String queUp = "UPDATE Student SET firstName='" + txtFname.Text + "',lastName='" + txtLname.Text + "',dateOfBirth='" + dateTimePicker1.Text + "',gender='" + gen + "',address='" + txtAddress.Text + "',email='" + txtEmail.Text + "',mobilePhone='" + txtMobile.Text + "',homePhone='" + txthome.Text + "',parentName='" + txtParent.Text + "',nic='" + txtNic.Text + "',contactNumber='" + txtContacct.Text + "' WHERE regNo='" + comboBox1.Text + "'";

                con.Open();
                cmd = new SqlCommand(queUp, con);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show( " Record Updated Succesfully", "Update Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            catch (Exception UpErr)
            {
                MessageBox.Show("Error while Update..." + Environment.NewLine + UpErr);
            }
        }

        private void radioMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                String queGet = "SELECT regNo FROM Student";

                con.Open();
                SqlDa = new SqlDataAdapter(queGet, con);
                DataTable DtID = new DataTable();
                SqlDa.Fill(DtID);
                con.Close();

                comboBox1.Items.Clear();
                comboBox1.Items.Add("--SELECT--");
                foreach (DataRow row in DtID.Rows)
                {
                    comboBox1.Items.Add(row["regNo"]);
                }
                comboBox1.SelectedIndex = 0;
            }
            catch (Exception SeaErr)
            {
                MessageBox.Show("Error while Search..." + Environment.NewLine + SeaErr);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                sid = comboBox1.Text;

                DialogResult resDel = MessageBox.Show("Are you sure, You want to DELETE Student ID:" + sid + " from the Database?", "Confirm to DELETE!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resDel == DialogResult.Yes)
                {
                    String queDel = "DELETE FROM Student WHERE regNo='" + sid + "'";

                    con.Open();
                    cmd = new SqlCommand(queDel, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show(" Record Deleted Succesfully!", "Delete Student!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
            }
            catch (Exception DelErr)
            {
                MessageBox.Show("Error while Delete..." + Environment.NewLine + DelErr);
            }
        }

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}

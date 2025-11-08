using MySql.Data.MySqlClient;
using Mysqlx.Notice;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Student_Records_Management
{
    public partial class Form1 : Form
    {
        MySqlConnection con = new MySqlConnection(
"server=127.0.0.1;port=3310;user=devuser;password=dev123;database=bcasem4;SslMode=Disabled;AllowPublicKeyRetrieval=True;");





        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {

            try {

                if (TextName.Text.Length == 0)
                {
                    MessageBox.Show("Error : " + "Name is required", "Missing field value", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else if (TextRollNo.Text.Length == 0)
                {
                    MessageBox.Show("Error : " + "Roll No is required", "Missing field value", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {

                    con.Open();
                    String query = "INSERT INTO students(name,roll) values (@name,@roll)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", TextName.Text);
                    cmd.Parameters.AddWithValue("@roll", TextRollNo.Text);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Records Saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch(MySqlException ex)
            {

                if (ex.Number == 1062)
                {
                    MessageBox.Show("Error : " + "A student with this roll already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Error : " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if(con.State == ConnectionState.Open)
                {
                    con.Close();
                }
               
            }
        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            try
            {

                if (TextRollNo.Text.Length == 0)
                {
                    MessageBox.Show("Roll No is required", "Missing field value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {

                    con.Open();
                    String query = "SELECT * FROM students WHERE ROLL = @roll";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@roll", TextRollNo.Text);

                    MySqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        MessageBox.Show("Name : " + dr["name"].ToString(), "Student Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No student found!", "No records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                con.Close();

            }
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                if (TextName.Text.Length == 0 | TextRollNo.Text.Length ==0)
                {
                    MessageBox.Show("Name is required", "Missing field value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    con.Open();
                    String query = "UPDATE students SET name = @name WHERE roll=@roll";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", TextName.Text);
                    cmd.Parameters.AddWithValue("@roll", TextRollNo.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Updated Successfully", "Record Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                con.Close();
            }
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch
            {

            }
            finally
            {

            }
        }
    }
}

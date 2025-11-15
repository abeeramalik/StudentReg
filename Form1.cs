using Microsoft.Data.SqlClient;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentReg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");
            comboBox2.Items.Add("BSCS");
            comboBox2.Items.Add("BSSE");
            comboBox2.Items.Add("BBA");
            comboBox2.Items.Add("BSAI");
            LoadStudents();
        }
        private void LoadStudents()
        {
            string connection = "Data Source=DESKTOP-3B7KHR8\\SQLEXPRESS;Initial Catalog=StudentRegistration;Integrated Security=True;Trust Server Certificate=True";
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                string query = "Select * FROM Students";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgStudents.DataSource = dt;
                conn.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Name, fName, Cnic, Address, Gender, Degree, mGrade, iGrade;


            Name = textBox1.Text;


            fName = textBox2.Text;


            Cnic = textBox3.Text;


            Address = textBox4.Text;



            mGrade = textBox5.Text;


            iGrade = textBox6.Text;


            Gender = comboBox1.SelectedItem.ToString();


            Degree = comboBox2.SelectedItem.ToString();

            DateTime d = dateTimePicker1.Value;
            if (Name == "" || fName == "" || Cnic == "" || Address == "" || mGrade == "" || iGrade == "" || Gender == null || Degree == null)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3B7KHR8\\SQLEXPRESS;Initial Catalog=StudentRegistration;Integrated Security=True;Trust Server Certificate=True");
            conn.Open();
            string query = "INSERT INTO Students (Name, FatherName, CNIC, Gender, DOB, Address,DegreeProgram, MatricGrade, InterGrade ) VALUES ('" + Name + "', '" + fName + "','" + Cnic + "','" + Gender + "','" + d + "','" + Address + "', '" + Degree + "','" + mGrade + "','" + iGrade + "' )";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Student is added successfully!");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student from the list to update.");
                return;
            }

            int id = Convert.ToInt32(dgStudents.CurrentRow.Cells["RegId"].Value);

            string Name = textBox1.Text;
            string fName = textBox2.Text;
            string Cnic = textBox3.Text;
            string Address = textBox4.Text;
            string mGrade = textBox5.Text;
            string iGrade = textBox6.Text;
            string Gender = comboBox1.SelectedItem?.ToString();
            string Degree = comboBox2.SelectedItem?.ToString();
            DateTime d = dateTimePicker1.Value;

            if (Name == "" || fName == "" || Cnic == "" || Address == "" ||
                mGrade == "" || iGrade == "" || Gender == null || Degree == null)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            string connection = "Data Source=DESKTOP-3B7KHR8\\SQLEXPRESS;Initial Catalog=StudentRegistration;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query = "UPDATE Students SET " +
                               "Name = '" + Name + "', " +
                               "FatherName = '" + fName + "', " +
                               "CNIC = '" + Cnic + "', " +
                               "Gender = '" + Gender + "', " +
                               "DOB = '" + d + "', " +
                               "Address = '" + Address + "', " +
                               "DegreeProgram = '" + Degree + "', " +
                               "MatricGrade = '" + mGrade + "', " +
                               "InterGrade = '" + iGrade + "' " +
                               "WHERE RegId = " + id;

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                conn.Close();
            }

            MessageBox.Show("Record updated successfully!");
            LoadStudents();
        }

        private void button4_Click(object sender, EventArgs e)
      
        {
           
            if (dgStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student from the list to delete.");
                return;
            }

         
            int id = Convert.ToInt32(dgStudents.CurrentRow.Cells["RegId"].Value);

           
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
                return;

           
            string connection = "Data Source=DESKTOP-3B7KHR8\\SQLEXPRESS;Initial Catalog=StudentRegistration;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                string query = "DELETE FROM Students WHERE RegId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Student deleted successfully!");
            LoadStudents(); 
        }

    }
}



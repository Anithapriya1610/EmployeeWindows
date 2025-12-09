using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace EmployeeWindows
{
    public partial class Form1 : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["EmployeeDataBase"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        // Form Load
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        // Reusable method to load employees into ListView
        private void LoadEmployees()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sqlText = "SELECT Id, Name, Age, Department, Salary FROM Employees";
                SqlCommand command = new SqlCommand(sqlText, connection);
                SqlDataReader reader = command.ExecuteReader();

                EmployeeList.Items.Clear();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["Id"].ToString());
                    item.SubItems.Add(reader["Name"].ToString());
                    item.SubItems.Add(reader["Age"].ToString());
                    item.SubItems.Add(reader["Department"].ToString());
                    item.SubItems.Add(reader["Salary"].ToString());

                    EmployeeList.Items.Add(item);
                }
            }
        }

        // ✅ Add Employee
        private void button1_Click(object sender, EventArgs e)
        {
            string name = Prompt.ShowDialog("Enter Name:", "Add Employee");
            string ageText = Prompt.ShowDialog("Enter Age:", "Add Employee");
            string dept = Prompt.ShowDialog("Enter Department:", "Add Employee");
            string salaryText = Prompt.ShowDialog("Enter Salary:", "Add Employee");

            if (int.TryParse(ageText, out int age) && decimal.TryParse(salaryText, out decimal salary))
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Employees (Name, Age, Department, Salary) VALUES (@Name, @Age, @Dept, @Salary)";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Dept", dept);
                    cmd.Parameters.AddWithValue("@Salary", salary);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee Added Successfully!");
                }
                LoadEmployees();
            }
            else
            {
                MessageBox.Show("Invalid Age or Salary!");
            }
        }

        // ✅ Refresh Employee List
        private void button2_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        // ✅ Edit Employee
        private void button3_Click(object sender, EventArgs e)
        {
            if (EmployeeList.SelectedItems.Count > 0)
            {
                int id = int.Parse(EmployeeList.SelectedItems[0].Text);

                string name = Prompt.ShowDialog("Enter Name:", "Edit Employee");
                string ageText = Prompt.ShowDialog("Enter Age:", "Edit Employee");
                string dept = Prompt.ShowDialog("Enter Department:", "Edit Employee");
                string salaryText = Prompt.ShowDialog("Enter Salary:", "Edit Employee");

                if (int.TryParse(ageText, out int age) && decimal.TryParse(salaryText, out decimal salary))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string sql = "UPDATE Employees SET Name=@Name, Age=@Age, Department=@Dept, Salary=@Salary WHERE Id=@Id";
                        SqlCommand cmd = new SqlCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@Dept", dept);
                        cmd.Parameters.AddWithValue("@Salary", salary);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Employee Updated Successfully!");
                    }
                    LoadEmployees();
                }
                else
                {
                    MessageBox.Show("Invalid Age or Salary!");
                }
            }
            else
            {
                MessageBox.Show("Please select an employee to edit.");
            }
        }

        // ✅ Delete Employee
        private void button4_Click(object sender, EventArgs e)
        {
            if (EmployeeList.SelectedItems.Count > 0)
            {
                int id = int.Parse(EmployeeList.SelectedItems[0].Text);

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string sql = "DELETE FROM Employees WHERE Id=@Id";
                        SqlCommand cmd = new SqlCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@Id", id);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Employee Deleted Successfully!");
                    }
                    LoadEmployees();
                }
            }
            else
            {
                MessageBox.Show("Please select an employee to delete.");
            }
        }


     

        // ✅ Helper class for input dialogs
        public static class Prompt
        {
            public static string ShowDialog(string text, string caption)
            {
                Form prompt = new Form()
                {
                    Width = 300,
                    Height = 150,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    Text = caption,
                    StartPosition = FormStartPosition.CenterScreen
                };
                Label textLabel = new Label() { Left = 20, Top = 20, Text = text };
                TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 240 };
                Button confirmation = new Button() { Text = "OK", Left = 180, Width = 80, Top = 80, DialogResult = DialogResult.OK };
                confirmation.Click += (sender, e) => { prompt.Close(); };
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(textBox);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
        }

    }
}



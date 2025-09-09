using System;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Add student to DataGridView
            string name = txtName.Text.Trim();
            string age = txtAge.Text.Trim();
            string grade = txtGrade.Text.Trim();

            if (name == "" || age == "" || grade == "")
            {
                MessageBox.Show("Please enter all fields");
                return;
            }

            dataGridView1.Rows.Add(name, age, grade);

            txtName.Clear();
            txtAge.Clear();
            txtGrade.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Delete selected student
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Please select a student to delete");
            }
        }
    }
}

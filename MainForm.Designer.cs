namespace StudentManagementApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dataGridView1;

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // lblName
            this.lblName.Text = "Name:";
            this.lblName.Location = new System.Drawing.Point(20, 20);

            // txtName
            this.txtName.Location = new System.Drawing.Point(100, 20);

            // lblAge
            this.lblAge.Text = "Age:";
            this.lblAge.Location = new System.Drawing.Point(20, 60);

            // txtAge
            this.txtAge.Location = new System.Drawing.Point(100, 60);

            // lblGrade
            this.lblGrade.Text = "Grade:";
            this.lblGrade.Location = new System.Drawing.Point(20, 100);

            // txtGrade
            this.txtGrade.Location = new System.Drawing.Point(100, 100);

            // btnAdd
            this.btnAdd.Text = "Add Student";
            this.btnAdd.Location = new System.Drawing.Point(20, 140);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnDelete
            this.btnDelete.Text = "Delete Student";
            this.btnDelete.Location = new System.Drawing.Point(150, 140);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(20, 200);
            this.dataGridView1.Size = new System.Drawing.Size(400, 200);
            this.dataGridView1.Columns.Add("Name", "Name");
            this.dataGridView1.Columns.Add("Age", "Age");
            this.dataGridView1.Columns.Add("Grade", "Grade");

            // MainForm
            this.ClientSize = new System.Drawing.Size(500, 450);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.txtGrade);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dataGridView1);
            this.Text = "Student Management System";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

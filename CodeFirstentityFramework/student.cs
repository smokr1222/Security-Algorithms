using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CodeFirstentityFramework
{
    public partial class student : Form
    {
        databaseContext db = new databaseContext();
        empClass model = new empClass();
        // Define a global variable for id student
        int rowindex;
        public student()
        {
            InitializeComponent();
            // Specify which controls to be enabled or disenabled
            btnDelete.Enabled = false;
            btnupdate.Enabled = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            studentName.Focus();
        }
        void loadData()// function to load data into the data grid view control tool when the form is loaded
        {


            dataGridShowInfostud.DataSource = db.student.ToList();
            dataGridShowInfostud.Columns[0].HeaderText = "student_ID";
            dataGridShowInfostud.Columns[1].HeaderText = "student_Name";
            dataGridShowInfostud.Columns[2].HeaderText = "student_Age";
            dataGridShowInfostud.Columns[3].HeaderText = "student_Salary";
            dataGridShowInfostud.Columns[4].HeaderText = "student_Date";
            dataGridShowInfostud.Columns[5].HeaderText = "Department";
        }

        private void student_Load(object sender, EventArgs e)
        {
            // Load data from database into datagrid control tool
            studentName.Focus();
            loadData();
        }
        void reset()
        {
            // Reset controls by clearing their contents 
            studentName.Text = "";
            studentage.Text = "";
            studentlevel.Text = "";
            studentdebartment.Text = "";
            datatimepakerdata.ResetText();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Saving a new record
            model.empName = studentName.Text;
            model.empAge = Convert.ToInt32(studentage.Text);
            model.empSalary = Convert.ToDouble(studentlevel.Text);
            model.empJoining = datatimepakerdata.Value;
            model.empDept = studentdebartment.Text;

            db.student.Add(model);
            int check = db.SaveChanges();
            if (check > 0)
            {
                MessageBox.Show("Record has been saved successfully ", "Saving Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
                reset();
                studentName.Focus();
            }
            else
            {
                MessageBox.Show("Fail to save a record ", "Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            // Updating an existing record
            
            model.empName = studentName.Text;
            model.empAge = Convert.ToInt32(studentage.Text);
            model.empSalary = Convert.ToDouble(studentlevel.Text);
            model.empJoining = datatimepakerdata.Value;
            model.empDept = studentdebartment.Text;
            db.Entry(model).State = EntityState.Modified;

            int check = db.SaveChanges();
            if (check > 0)
            {
                MessageBox.Show("Record updated successfully ", "Update Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
                reset();

                btnupdate.Enabled = false;
                btnDelete.Enabled = false;
                btnCancel.Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                MessageBox.Show("Fail to update a record ", "Updating Error", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Deleting a record from a database 
            
            model.empName = studentName.Text;
            model.empAge = Convert.ToInt32(studentage.Text);
            model.empSalary = Convert.ToDouble(studentlevel.Text);
            model.empJoining = datatimepakerdata.Value;
            model.empDept = studentdebartment.Text;
            db.Entry(model).State = EntityState.Deleted;

            int check = db.SaveChanges();
            if (check > 0)
            {
                MessageBox.Show("Record deleted successfully ", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadData();
                reset();

                btnupdate.Enabled = false;
                btnDelete.Enabled = false;
                btnCancel.Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                MessageBox.Show("Fail to delete a record ", "Deleting Error", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void dataGridShowInfoEmp_Click(object sender, EventArgs e)
        {
            // Retrieving the selected row's information and display them on the controls on the form
            rowindex = Convert.ToInt32(dataGridShowInfostud.CurrentRow.Cells[0].Value);
            model = db.student.Where(x => x.empId == rowindex).FirstOrDefault();
            studentName.Text = model.empName;
            studentage.Text = model.empAge.ToString();
            studentlevel.Text = model.empSalary.ToString();
            datatimepakerdata.Text = model.empJoining.ToString();
            studentdebartment.Text = model.empDept;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            btnupdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            // Search for a specific record using student's name
            if (txtsearch.Text == "")
            {
                loadData();
            }
            else
            {
                dataGridShowInfostud.DataSource = db.student.Where(x => x.empName.StartsWith(txtsearch.Text.Trim())).ToList();

            }
        }

        private void dataGridShowInfoEmp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}

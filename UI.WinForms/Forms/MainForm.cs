using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace UI.WinForms.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeEventHandlers();
        }

        private void InitializeEventHandlers()
        {
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnComputeGpaRow.Click += BtnComputeGpaRow_Click;
            btnRefresh.Click += BtnRefresh_Click;
        }

        // Event declarations for MVP pattern
        public event EventHandler AddStudent;
        public event EventHandler EditStudent;
        public event EventHandler DeleteStudent;
        public event EventHandler ComputeGpaForRow;
        public event EventHandler RefreshData;

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddStudent?.Invoke(this, EventArgs.Empty);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                EditStudent?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Please select a student to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    DeleteStudent?.Invoke(this, EventArgs.Empty);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnComputeGpaRow_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                ComputeGpaForRow?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Please select a student to compute GPA.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData?.Invoke(this, EventArgs.Empty);
        }

        // Properties for MVP pattern - Data binding
        public List<StudentRowData> StudentsData
        {
            get
            {
                var students = new List<StudentRowData>();
                foreach (DataGridViewRow row in dgvStudents.Rows)
                {
                    if (row.IsNewRow) continue;
                    students.Add(new StudentRowData
                    {
                        Id = row.Cells["Id"].Value?.ToString() ?? string.Empty,
                        Name = row.Cells["NameColumn"].Value?.ToString() ?? string.Empty,
                        StudentId = row.Cells["StudentId"].Value?.ToString() ?? string.Empty,
                        CourseCount = row.Cells["CourseCount"].Value?.ToString() ?? string.Empty
                    });
                }
                return students;
            }
            set
            {
                dgvStudents.Rows.Clear();
                if (value != null)
                {
                    foreach (var student in value)
                    {
                        dgvStudents.Rows.Add(student.Id, student.Name, student.StudentId, student.CourseCount);
                    }
                }
            }
        }

        public int GetSelectedRowIndex()
        {
            return dgvStudents.SelectedRows.Count > 0 ? dgvStudents.SelectedRows[0].Index : -1;
        }

        public void SelectRow(int index)
        {
            if (index >= 0 && index < dgvStudents.Rows.Count)
            {
                dgvStudents.ClearSelection();
                dgvStudents.Rows[index].Selected = true;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshData?.Invoke(this, EventArgs.Empty);
        }
    }

    public class StudentRowData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string StudentId { get; set; }
        public string CourseCount { get; set; }
    }
}

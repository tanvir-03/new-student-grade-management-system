using Application.Core.Views;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI.WinForms.Forms
{
    public partial class StudentEditorForm : Form, IStudentEditorView
    {
        public StudentEditorForm()
        {
            InitializeComponent();
            InitializeEventHandlers();
            SetupDataGridView();
        }

        private void InitializeEventHandlers()
        {
            btnAddRow.Click += BtnAddRow_Click;
            btnRemoveRow.Click += BtnRemoveRow_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvGrades.CellValidating += DgvGrades_CellValidating;
        }

        private void SetupDataGridView()
        {
            dgvGrades.AllowUserToAddRows = true;
            dgvGrades.AllowUserToDeleteRows = false;
        }

        // Event declarations for MVP pattern
        public event EventHandler SaveStudent;
        public event EventHandler CancelEdit;

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            dgvGrades.Rows.Add();
        }

        private void BtnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvGrades.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvGrades.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dgvGrades.Rows.RemoveAt(row.Index);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                SaveStudent?.Invoke(this, EventArgs.Empty);

                // Set dialog result and close form after presenter handles the save
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CancelEdit?.Invoke(this, EventArgs.Empty);
            this.Close();
        }

        private void DgvGrades_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // Validate Credits column (index 1)
            if (e.ColumnIndex == 1)
            {
                if (!int.TryParse(e.FormattedValue.ToString(), out int credits) || credits < 1 || credits > 4)
                {
                    e.Cancel = true;
                    dgvGrades.Rows[e.RowIndex].ErrorText = "Credits must be between 1 and 4";
                }
                else
                {
                    e.Cancel = false;
                    dgvGrades.Rows[e.RowIndex].ErrorText = string.Empty;
                }
            }

            // Validate Marks column (index 2)
            if (e.ColumnIndex == 2)
            {
                if (!int.TryParse(e.FormattedValue.ToString(), out int marks) || marks < 0 || marks > 100)
                {
                    e.Cancel = true;
                    dgvGrades.Rows[e.RowIndex].ErrorText = "Marks must be between 0 and 100";
                }
                else
                {
                    e.Cancel = false;
                    dgvGrades.Rows[e.RowIndex].ErrorText = string.Empty;
                }
            }
        }

        private bool ValidateForm()
        {
            // Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Validate StudentId
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Student ID is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentId.Focus();
                return false;
            }

            // Validate at least one grade
            if (dgvGrades.Rows.Count == 1 && dgvGrades.Rows[0].IsNewRow) // Only has new row
            {
                MessageBox.Show("At least one grade entry is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate grade entries
            for (int i = 0; i < dgvGrades.Rows.Count; i++)
            {
                DataGridViewRow row = dgvGrades.Rows[i];
                if (row.IsNewRow) continue;

                // Check CourseName
                if (string.IsNullOrWhiteSpace(row.Cells["CourseName"].Value?.ToString()))
                {
                    MessageBox.Show($"Course Name is required in row {i + 1}.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate Credits
                if (!int.TryParse(row.Cells["Credits"].Value?.ToString() ?? "", out int credits) || credits < 1 || credits > 4)
                {
                    MessageBox.Show($"Credits in row {i + 1} must be between 1 and 4.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate Marks
                if (!int.TryParse(row.Cells["Marks"].Value?.ToString() ?? "", out int marks) || marks < 0 || marks > 100)
                {
                    MessageBox.Show($"Marks in row {i + 1} must be between 0 and 100.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        // Properties for MVP pattern - Data binding
        public string StudentName
        {
            get { return txtName.Text; }
            set { txtName.Text = value; }
        }

        public string StudentId
        {
            get { return txtStudentId.Text; }
            set { txtStudentId.Text = value; }
        }

        public List<GradeViewData> Grades
        {
            get
            {
                var grades = new List<GradeViewData>();
                foreach (DataGridViewRow row in dgvGrades.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (string.IsNullOrWhiteSpace(row.Cells["CourseName"].Value?.ToString())) continue;

                    grades.Add(new GradeViewData
                    {
                        CourseName = row.Cells["CourseName"].Value?.ToString() ?? string.Empty,
                        Credits = int.TryParse(row.Cells["Credits"].Value?.ToString(), out int c) ? c : 0,
                        Marks = int.TryParse(row.Cells["Marks"].Value?.ToString(), out int m) ? m : 0
                    });
                }
                return grades;
            }
            set
            {
                dgvGrades.Rows.Clear();
                if (value != null)
                {
                    foreach (var grade in value)
                    {
                        dgvGrades.Rows.Add(grade.CourseName, grade.Credits, grade.Marks);
                    }
                }
            }
        }

        public void ClearForm()
        {
            txtName.Clear();
            txtStudentId.Clear();
            dgvGrades.Rows.Clear();
        }
    }

    public class GradeData
    {
        public string CourseName { get; set; }
        public int Credits { get; set; }
        public int Marks { get; set; }
    }
}

using Application.Core.Views;
using System;
using System.Windows.Forms;

namespace UI.WinForms.Forms
{
    public partial class GpaReportForm : Form, IGpaReportView
    {
        private bool _isComputingGpa = false;

        public GpaReportForm()
        {
            InitializeComponent();
            InitializeEventHandlers();
        }

        private void InitializeEventHandlers()
        {
            btnComputeGpa.Click += BtnComputeGpa_Click;
            progressBar.Visible = false;
        }

        // Event declarations for MVP pattern
        public event EventHandler ComputeGpaAsync;

        private void BtnComputeGpa_Click(object sender, EventArgs e)
        {
            if (_isComputingGpa)
            {
                MessageBox.Show("Computation is already in progress.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(lblStudentName.Text))
            {
                MessageBox.Show("No student selected. Please select a student from the main form.", "No Student", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isComputingGpa = true;
            btnComputeGpa.Enabled = false;
            progressBar.Visible = true;
            progressBar.Value = 0;

            ComputeGpaAsync?.Invoke(this, EventArgs.Empty);
        }

        // Properties for MVP pattern - Data binding
        public string StudentName
        {
            get
            {
                if (lblStudentName.InvokeRequired)
                {
                    return (string)lblStudentName.Invoke(new Func<string>(() => lblStudentName.Text));
                }
                else
                {
                    return lblStudentName.Text;
                }
            }
            set
            {
                if (lblStudentName.InvokeRequired)
                {
                    lblStudentName.Invoke(new Action(() => { lblStudentName.Text = value; }));
                }
                else
                {
                    lblStudentName.Text = value;
                }
            }
        }

        public string CourseCount
        {
            get
            {
                if (lblCourseCount.InvokeRequired)
                {
                    return (string)lblCourseCount.Invoke(new Func<string>(() => lblCourseCount.Text));
                }
                else
                {
                    return lblCourseCount.Text;
                }
            }
            set
            {
                if (lblCourseCount.InvokeRequired)
                {
                    lblCourseCount.Invoke(new Action(() => { lblCourseCount.Text = value; }));
                }
                else
                {
                    lblCourseCount.Text = value;
                }
            }
        }

        public string GPA
        {
            get { return lblGpa.Text; }
            set
            {
                if (lblGpa.InvokeRequired)
                {
                    lblGpa.Invoke(new Action(() => { lblGpa.Text = value; }));
                }
                else
                {
                    lblGpa.Text = value;
                }
            }
        }

        public string Percentage
        {
            get
            {
                if (lblPercentage.InvokeRequired)
                {
                    return (string)lblPercentage.Invoke(new Func<string>(() => lblPercentage.Text));
                }
                else
                {
                    return lblPercentage.Text;
                }
            }
            set
            {
                if (lblPercentage.InvokeRequired)
                {
                    lblPercentage.Invoke(new Action(() => { lblPercentage.Text = value; }));
                }
                else
                {
                    lblPercentage.Text = value;
                }
            }
        }

        public string Result
        {
            get
            {
                if (lblResult.InvokeRequired)
                {
                    return (string)lblResult.Invoke(new Func<string>(() => lblResult.Text));
                }
                else
                {
                    return lblResult.Text;
                }
            }
            set
            {
                if (lblResult.InvokeRequired)
                {
                    lblResult.Invoke(new Action(() => { lblResult.Text = value; }));
                }
                else
                {
                    lblResult.Text = value;
                }
            }
        }

        public void SetProgressMaximum(int maximum)
        {
            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(new Action(() => { progressBar.Maximum = maximum; }));
            }
            else
            {
                progressBar.Maximum = maximum;
            }
        }

        public void IncrementProgress()
        {
            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(new Action(() =>
                {
                    if (progressBar.Value < progressBar.Maximum)
                    {
                        progressBar.Value++;
                    }
                }));
            }
            else
            {
                if (progressBar.Value < progressBar.Maximum)
                {
                    progressBar.Value++;
                }
            }
        }

        public void ClearResults()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    lblStudentName.Text = string.Empty;
                    lblCourseCount.Text = string.Empty;
                    lblGpa.Text = string.Empty;
                    lblPercentage.Text = string.Empty;
                    lblResult.Text = string.Empty;
                }));
            }
            else
            {
                lblStudentName.Text = string.Empty;
                lblCourseCount.Text = string.Empty;
                lblGpa.Text = string.Empty;
                lblPercentage.Text = string.Empty;
                lblResult.Text = string.Empty;
            }
        }

        public void CompleteComputation()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    _isComputingGpa = false;
                    btnComputeGpa.Enabled = true;
                    progressBar.Visible = false;
                    progressBar.Value = 0;
                }));
            }
            else
            {
                _isComputingGpa = false;
                btnComputeGpa.Enabled = true;
                progressBar.Visible = false;
                progressBar.Value = 0;
            }
        }

        public bool IsComputingGpa => _isComputingGpa;
    }
}

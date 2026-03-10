namespace UI.WinForms.Forms
{
    partial class GpaReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnComputeGpa = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStudentNameLabel = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblCourseCountLabel = new System.Windows.Forms.Label();
            this.lblCourseCount = new System.Windows.Forms.Label();
            this.lblGpaLabel = new System.Windows.Forms.Label();
            this.lblGpa = new System.Windows.Forms.Label();
            this.lblPercentageLabel = new System.Windows.Forms.Label();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.lblResultLabel = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnComputeGpa
            // 
            this.btnComputeGpa.Location = new System.Drawing.Point(12, 23);
            this.btnComputeGpa.Name = "btnComputeGpa";
            this.btnComputeGpa.Size = new System.Drawing.Size(120, 30);
            this.btnComputeGpa.TabIndex = 1;
            this.btnComputeGpa.Text = "Compute GPA";
            this.btnComputeGpa.UseVisualStyleBackColor = true;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(138, 23);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(450, 30);
            this.progressBar.TabIndex = 2;
            this.progressBar.Visible = false;
            // 
            // lblStudentNameLabel
            // 
            this.lblStudentNameLabel.AutoSize = true;
            this.lblStudentNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudentNameLabel.Location = new System.Drawing.Point(12, 80);
            this.lblStudentNameLabel.Name = "lblStudentNameLabel";
            this.lblStudentNameLabel.Size = new System.Drawing.Size(115, 17);
            this.lblStudentNameLabel.TabIndex = 3;
            this.lblStudentNameLabel.Text = "Student Name:";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Location = new System.Drawing.Point(180, 80);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(0, 13);
            this.lblStudentName.TabIndex = 4;
            // 
            // lblCourseCountLabel
            // 
            this.lblCourseCountLabel.AutoSize = true;
            this.lblCourseCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCourseCountLabel.Location = new System.Drawing.Point(12, 120);
            this.lblCourseCountLabel.Name = "lblCourseCountLabel";
            this.lblCourseCountLabel.Size = new System.Drawing.Size(108, 17);
            this.lblCourseCountLabel.TabIndex = 5;
            this.lblCourseCountLabel.Text = "Course Count:";
            // 
            // lblCourseCount
            // 
            this.lblCourseCount.AutoSize = true;
            this.lblCourseCount.Location = new System.Drawing.Point(180, 120);
            this.lblCourseCount.Name = "lblCourseCount";
            this.lblCourseCount.Size = new System.Drawing.Size(0, 13);
            this.lblCourseCount.TabIndex = 6;
            // 
            // lblGpaLabel
            // 
            this.lblGpaLabel.AutoSize = true;
            this.lblGpaLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblGpaLabel.Location = new System.Drawing.Point(12, 160);
            this.lblGpaLabel.Name = "lblGpaLabel";
            this.lblGpaLabel.Size = new System.Drawing.Size(45, 17);
            this.lblGpaLabel.TabIndex = 7;
            this.lblGpaLabel.Text = "GPA:";
            // 
            // lblGpa
            // 
            this.lblGpa.AutoSize = true;
            this.lblGpa.Location = new System.Drawing.Point(180, 160);
            this.lblGpa.Name = "lblGpa";
            this.lblGpa.Size = new System.Drawing.Size(0, 13);
            this.lblGpa.TabIndex = 8;
            // 
            // lblPercentageLabel
            // 
            this.lblPercentageLabel.AutoSize = true;
            this.lblPercentageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblPercentageLabel.Location = new System.Drawing.Point(12, 200);
            this.lblPercentageLabel.Name = "lblPercentageLabel";
            this.lblPercentageLabel.Size = new System.Drawing.Size(89, 17);
            this.lblPercentageLabel.TabIndex = 9;
            this.lblPercentageLabel.Text = "Percentage:";
            // 
            // lblPercentage
            // 
            this.lblPercentage.AutoSize = true;
            this.lblPercentage.Location = new System.Drawing.Point(180, 200);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(0, 13);
            this.lblPercentage.TabIndex = 10;
            // 
            // lblResultLabel
            // 
            this.lblResultLabel.AutoSize = true;
            this.lblResultLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblResultLabel.Location = new System.Drawing.Point(12, 240);
            this.lblResultLabel.Name = "lblResultLabel";
            this.lblResultLabel.Size = new System.Drawing.Size(62, 17);
            this.lblResultLabel.TabIndex = 11;
            this.lblResultLabel.Text = "Result:";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(180, 240);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 13);
            this.lblResult.TabIndex = 12;
            // 
            // GpaReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 300);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblResultLabel);
            this.Controls.Add(this.lblPercentage);
            this.Controls.Add(this.lblPercentageLabel);
            this.Controls.Add(this.lblGpa);
            this.Controls.Add(this.lblGpaLabel);
            this.Controls.Add(this.lblCourseCount);
            this.Controls.Add(this.lblCourseCountLabel);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.lblStudentNameLabel);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnComputeGpa);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "GpaReportForm";
            this.Text = "GPA Report";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnComputeGpa;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStudentNameLabel;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblCourseCountLabel;
        private System.Windows.Forms.Label lblCourseCount;
        private System.Windows.Forms.Label lblGpaLabel;
        private System.Windows.Forms.Label lblGpa;
        private System.Windows.Forms.Label lblPercentageLabel;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.Label lblResultLabel;
        private System.Windows.Forms.Label lblResult;
    }
}
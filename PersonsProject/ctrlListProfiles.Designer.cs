namespace PersonsProject
{
    partial class ctrlListProfiles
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.ctrlStudentInfo1 = new PersonsProject.ctrlStudentInfo();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(595, 536);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // ctrlStudentInfo1
            // 
            this.ctrlStudentInfo1.BackColor = System.Drawing.Color.Salmon;
            this.ctrlStudentInfo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ctrlStudentInfo1.Location = new System.Drawing.Point(595, 0);
            this.ctrlStudentInfo1.Name = "ctrlStudentInfo1";
            this.ctrlStudentInfo1.Size = new System.Drawing.Size(722, 536);
            this.ctrlStudentInfo1.TabIndex = 1;
            // 
            // ctrlListProfiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.ctrlStudentInfo1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "ctrlListProfiles";
            this.Size = new System.Drawing.Size(1317, 536);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private ctrlStudentInfo ctrlStudentInfo1;
    }
}

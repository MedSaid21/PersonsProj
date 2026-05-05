namespace PersonsProject
{
    partial class ctrlProfile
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
            this.pnl_color = new System.Windows.Forms.FlowLayoutPanel();
            this.lbl_firstName = new System.Windows.Forms.Label();
            this.lbl_lastName = new System.Windows.Forms.Label();
            this.lbl_age = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnl_color
            // 
            this.pnl_color.BackColor = System.Drawing.Color.DarkOrange;
            this.pnl_color.Location = new System.Drawing.Point(0, 0);
            this.pnl_color.Name = "pnl_color";
            this.pnl_color.Size = new System.Drawing.Size(10, 73);
            this.pnl_color.TabIndex = 0;
            // 
            // lbl_firstName
            // 
            this.lbl_firstName.AutoSize = true;
            this.lbl_firstName.Location = new System.Drawing.Point(16, 5);
            this.lbl_firstName.Margin = new System.Windows.Forms.Padding(7);
            this.lbl_firstName.Name = "lbl_firstName";
            this.lbl_firstName.Padding = new System.Windows.Forms.Padding(3);
            this.lbl_firstName.Size = new System.Drawing.Size(57, 26);
            this.lbl_firstName.TabIndex = 1;
            this.lbl_firstName.Text = "label1";
            // 
            // lbl_lastName
            // 
            this.lbl_lastName.AutoSize = true;
            this.lbl_lastName.Location = new System.Drawing.Point(16, 25);
            this.lbl_lastName.Margin = new System.Windows.Forms.Padding(7);
            this.lbl_lastName.Name = "lbl_lastName";
            this.lbl_lastName.Padding = new System.Windows.Forms.Padding(3);
            this.lbl_lastName.Size = new System.Drawing.Size(57, 26);
            this.lbl_lastName.TabIndex = 2;
            this.lbl_lastName.Text = "label2";
            // 
            // lbl_age
            // 
            this.lbl_age.AutoSize = true;
            this.lbl_age.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_age.ForeColor = System.Drawing.Color.LimeGreen;
            this.lbl_age.Location = new System.Drawing.Point(458, 41);
            this.lbl_age.Margin = new System.Windows.Forms.Padding(7);
            this.lbl_age.Name = "lbl_age";
            this.lbl_age.Padding = new System.Windows.Forms.Padding(3);
            this.lbl_age.Size = new System.Drawing.Size(63, 26);
            this.lbl_age.TabIndex = 3;
            this.lbl_age.Text = "label3";
            // 
            // ctrlProfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.Controls.Add(this.lbl_age);
            this.Controls.Add(this.lbl_lastName);
            this.Controls.Add(this.lbl_firstName);
            this.Controls.Add(this.pnl_color);
            this.Name = "ctrlProfile";
            this.Size = new System.Drawing.Size(527, 73);
            this.Click += new System.EventHandler(this.ctrlProfile_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnl_color;
        private System.Windows.Forms.Label lbl_firstName;
        private System.Windows.Forms.Label lbl_lastName;
        private System.Windows.Forms.Label lbl_age;
    }
}

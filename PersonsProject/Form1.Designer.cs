namespace PersonsProject
{
    partial class Form1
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
            this.pnl_menu = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.listStudentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filterStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listProfilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_mainPanel = new System.Windows.Forms.Panel();
            this.pnl_menu.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_menu
            // 
            this.pnl_menu.AutoSize = true;
            this.pnl_menu.BackColor = System.Drawing.Color.DodgerBlue;
            this.pnl_menu.Controls.Add(this.menuStrip1);
            this.pnl_menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_menu.Location = new System.Drawing.Point(0, 0);
            this.pnl_menu.Name = "pnl_menu";
            this.pnl_menu.Size = new System.Drawing.Size(440, 568);
            this.pnl_menu.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.Color.DodgerBlue;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listStudentsToolStripMenuItem,
            this.filterStudentToolStripMenuItem,
            this.listProfilesToolStripMenuItem});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 49);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(440, 231);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // listStudentsToolStripMenuItem
            // 
            this.listStudentsToolStripMenuItem.ForeColor = System.Drawing.Color.Snow;
            this.listStudentsToolStripMenuItem.Name = "listStudentsToolStripMenuItem";
            this.listStudentsToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10);
            this.listStudentsToolStripMenuItem.Size = new System.Drawing.Size(433, 44);
            this.listStudentsToolStripMenuItem.Text = "List Students";
            this.listStudentsToolStripMenuItem.Click += new System.EventHandler(this.listStudentsToolStripMenuItem_Click);
            // 
            // filterStudentToolStripMenuItem
            // 
            this.filterStudentToolStripMenuItem.ForeColor = System.Drawing.Color.Snow;
            this.filterStudentToolStripMenuItem.Name = "filterStudentToolStripMenuItem";
            this.filterStudentToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10);
            this.filterStudentToolStripMenuItem.Size = new System.Drawing.Size(433, 44);
            this.filterStudentToolStripMenuItem.Text = "Filter Student";
            this.filterStudentToolStripMenuItem.Click += new System.EventHandler(this.filterStudentToolStripMenuItem_Click);
            // 
            // listProfilesToolStripMenuItem
            // 
            this.listProfilesToolStripMenuItem.ForeColor = System.Drawing.Color.Snow;
            this.listProfilesToolStripMenuItem.Name = "listProfilesToolStripMenuItem";
            this.listProfilesToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10);
            this.listProfilesToolStripMenuItem.Size = new System.Drawing.Size(433, 44);
            this.listProfilesToolStripMenuItem.Text = "List Profiles";
            this.listProfilesToolStripMenuItem.Click += new System.EventHandler(this.listProfilesToolStripMenuItem_Click);
            // 
            // pnl_mainPanel
            // 
            this.pnl_mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_mainPanel.Location = new System.Drawing.Point(440, 0);
            this.pnl_mainPanel.Name = "pnl_mainPanel";
            this.pnl_mainPanel.Size = new System.Drawing.Size(635, 568);
            this.pnl_mainPanel.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1075, 568);
            this.Controls.Add(this.pnl_mainPanel);
            this.Controls.Add(this.pnl_menu);
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnl_menu.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnl_menu;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem listStudentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem filterStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listProfilesToolStripMenuItem;
        private System.Windows.Forms.Panel pnl_mainPanel;
    }
}


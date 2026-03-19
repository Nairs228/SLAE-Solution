namespace kurovaya
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.returnBtn = new System.Windows.Forms.Button();
            this.solutionBtn = new System.Windows.Forms.Button();
            this.cleanAllBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // returnBtn
            // 
            resources.ApplyResources(this.returnBtn, "returnBtn");
            this.returnBtn.BackColor = System.Drawing.Color.IndianRed;
            this.returnBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.returnBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.returnBtn.FlatAppearance.BorderSize = 0;
            this.returnBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.returnBtn.Name = "returnBtn";
            this.returnBtn.UseVisualStyleBackColor = false;
            this.returnBtn.Click += new System.EventHandler(this.returnBtn_Click);
            // 
            // solutionBtn
            // 
            resources.ApplyResources(this.solutionBtn, "solutionBtn");
            this.solutionBtn.BackColor = System.Drawing.Color.YellowGreen;
            this.solutionBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.solutionBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.solutionBtn.FlatAppearance.BorderSize = 0;
            this.solutionBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.solutionBtn.Name = "solutionBtn";
            this.solutionBtn.UseVisualStyleBackColor = false;
            this.solutionBtn.Click += new System.EventHandler(this.solutionBtn_Click);
            // 
            // cleanAllBtn
            // 
            this.cleanAllBtn.BackColor = System.Drawing.SystemColors.Highlight;
            this.cleanAllBtn.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.cleanAllBtn, "cleanAllBtn");
            this.cleanAllBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.cleanAllBtn.Name = "cleanAllBtn";
            this.cleanAllBtn.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cleanAllBtn);
            this.Controls.Add(this.solutionBtn);
            this.Controls.Add(this.returnBtn);
            this.Name = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button returnBtn;
        private System.Windows.Forms.Button solutionBtn;
        private System.Windows.Forms.Button cleanAllBtn;
    }
}
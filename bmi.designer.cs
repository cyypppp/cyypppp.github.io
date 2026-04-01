namespace BMI計算機
{
    partial class frmBMI
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtHeight = new System.Windows.Forms.TextBox();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // txtHeight
            this.txtHeight.Location = new System.Drawing.Point(100, 50);
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(100, 25);
            
            // txtWeight
            this.txtWeight.Location = new System.Drawing.Point(100, 90);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(100, 25);
            
            // btnRun
            this.btnRun.Location = new System.Drawing.Point(220, 50);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(80, 65);
            this.btnRun.Text = "計算";
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            
            // lblResult
            this.lblResult.BackColor = System.Drawing.SystemColors.Control;
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblResult.Location = new System.Drawing.Point(50, 150);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(250, 40);
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // frmBMI
            this.ClientSize = new System.Drawing.Size(350, 250);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.txtHeight);
            this.Name = "frmBMI";
            this.Text = "BMI計算機";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Label lblResult;
    }
}
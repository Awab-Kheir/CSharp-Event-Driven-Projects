namespace trafic_light_Project
{
    partial class ctrlTraficLight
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
            this.components = new System.ComponentModel.Container();
            this.pbLight = new System.Windows.Forms.PictureBox();
            this.lblCounterDown = new System.Windows.Forms.Label();
            this.LightTimer = new System.Windows.Forms.Timer(this.components);
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.pbLight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbLight
            // 
            this.pbLight.BackColor = System.Drawing.Color.White;
            this.pbLight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbLight.Image = global::trafic_light_Project.Properties.Resources.Red;
            this.pbLight.Location = new System.Drawing.Point(0, 0);
            this.pbLight.Name = "pbLight";
            this.pbLight.Size = new System.Drawing.Size(56, 118);
            this.pbLight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLight.TabIndex = 0;
            this.pbLight.TabStop = false;
            // 
            // lblCounterDown
            // 
            this.lblCounterDown.BackColor = System.Drawing.Color.White;
            this.lblCounterDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCounterDown.Font = new System.Drawing.Font("Gill Sans MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblCounterDown.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblCounterDown.Location = new System.Drawing.Point(0, 0);
            this.lblCounterDown.Name = "lblCounterDown";
            this.lblCounterDown.Size = new System.Drawing.Size(56, 28);
            this.lblCounterDown.TabIndex = 1;
            this.lblCounterDown.Text = "??";
            this.lblCounterDown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LightTimer
            // 
            this.LightTimer.Interval = 1000;
            this.LightTimer.Tick += new System.EventHandler(this.LightTimer_Tick);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.CausesValidation = false;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.pbLight);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel2.Controls.Add(this.lblCounterDown);
            this.splitContainer1.Size = new System.Drawing.Size(56, 147);
            this.splitContainer1.SplitterDistance = 118;
            this.splitContainer1.SplitterWidth = 1;
            this.splitContainer1.TabIndex = 1;
            // 
            // ctrlTraficLight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "ctrlTraficLight";
            this.Size = new System.Drawing.Size(56, 147);
            ((System.ComponentModel.ISupportInitialize)(this.pbLight)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbLight;
        private System.Windows.Forms.Label lblCounterDown;
        private System.Windows.Forms.Timer LightTimer;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}

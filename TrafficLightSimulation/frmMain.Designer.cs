namespace trafic_light_Project
{
    partial class frmMain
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
            this.ctrlTraficLight1 = new trafic_light_Project.ctrlTraficLight();
            this.ctrlTraficLight2 = new trafic_light_Project.ctrlTraficLight();
            this.ctrlTraficLight3 = new trafic_light_Project.ctrlTraficLight();
            this.ctrlTraficLight4 = new trafic_light_Project.ctrlTraficLight();
            this.pbCar = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbCar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrlTraficLight1
            // 
            this.ctrlTraficLight1.BackColor = System.Drawing.Color.White;
            this.ctrlTraficLight1.CurrentLight = trafic_light_Project.ctrlTraficLight.LightEnum.Green;
            this.ctrlTraficLight1.GreenTime = 4;
            this.ctrlTraficLight1.Location = new System.Drawing.Point(420, 4);
            this.ctrlTraficLight1.Name = "ctrlTraficLight1";
            this.ctrlTraficLight1.OrangeTime = 1;
            this.ctrlTraficLight1.RedTime = 15;
            this.ctrlTraficLight1.Size = new System.Drawing.Size(56, 147);
            this.ctrlTraficLight1.TabIndex = 0;
            this.ctrlTraficLight1.RedLightOn += new System.EventHandler<trafic_light_Project.ctrlTraficLight.TraficLightEventArgs>(this.ctrlTraficLight1_RedLightOn);
            this.ctrlTraficLight1.OrangeLightOn += new System.EventHandler<trafic_light_Project.ctrlTraficLight.TraficLightEventArgs>(this.ctrlTraficLight1_OrangeLightOn);
            this.ctrlTraficLight1.GreenLightOn += new System.EventHandler<trafic_light_Project.ctrlTraficLight.TraficLightEventArgs>(this.ctrlTraficLight1_GreenLightOn);
            // 
            // ctrlTraficLight2
            // 
            this.ctrlTraficLight2.CurrentLight = trafic_light_Project.ctrlTraficLight.LightEnum.Red;
            this.ctrlTraficLight2.GreenTime = 4;
            this.ctrlTraficLight2.Location = new System.Drawing.Point(842, 222);
            this.ctrlTraficLight2.Name = "ctrlTraficLight2";
            this.ctrlTraficLight2.OrangeTime = 1;
            this.ctrlTraficLight2.RedTime = 15;
            this.ctrlTraficLight2.Size = new System.Drawing.Size(56, 147);
            this.ctrlTraficLight2.TabIndex = 1;
            this.ctrlTraficLight2.RedLightOn += new System.EventHandler<trafic_light_Project.ctrlTraficLight.TraficLightEventArgs>(this.ctrlTraficLight2_RedLightOn);
            // 
            // ctrlTraficLight3
            // 
            this.ctrlTraficLight3.CurrentLight = trafic_light_Project.ctrlTraficLight.LightEnum.Red;
            this.ctrlTraficLight3.GreenTime = 4;
            this.ctrlTraficLight3.Location = new System.Drawing.Point(420, 453);
            this.ctrlTraficLight3.Name = "ctrlTraficLight3";
            this.ctrlTraficLight3.OrangeTime = 1;
            this.ctrlTraficLight3.RedTime = 15;
            this.ctrlTraficLight3.Size = new System.Drawing.Size(56, 147);
            this.ctrlTraficLight3.TabIndex = 2;
            this.ctrlTraficLight3.RedLightOn += new System.EventHandler<trafic_light_Project.ctrlTraficLight.TraficLightEventArgs>(this.ctrlTraficLight3_RedLightOn);
            // 
            // ctrlTraficLight4
            // 
            this.ctrlTraficLight4.CurrentLight = trafic_light_Project.ctrlTraficLight.LightEnum.Red;
            this.ctrlTraficLight4.GreenTime = 4;
            this.ctrlTraficLight4.Location = new System.Drawing.Point(12, 222);
            this.ctrlTraficLight4.Name = "ctrlTraficLight4";
            this.ctrlTraficLight4.OrangeTime = 1;
            this.ctrlTraficLight4.RedTime = 15;
            this.ctrlTraficLight4.Size = new System.Drawing.Size(56, 147);
            this.ctrlTraficLight4.TabIndex = 3;
            this.ctrlTraficLight4.RedLightOn += new System.EventHandler<trafic_light_Project.ctrlTraficLight.TraficLightEventArgs>(this.ctrlTraficLight4_RedLightOn);
            // 
            // pbCar
            // 
            this.pbCar.BackColor = System.Drawing.Color.CadetBlue;
            this.pbCar.Image = global::trafic_light_Project.Properties.Resources.vecteezy_blue;
            this.pbCar.Location = new System.Drawing.Point(0, 19);
            this.pbCar.Name = "pbCar";
            this.pbCar.Size = new System.Drawing.Size(132, 86);
            this.pbCar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCar.TabIndex = 4;
            this.pbCar.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.CadetBlue;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(925, 607);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btnMove
            // 
            this.btnMove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMove.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMove.Font = new System.Drawing.Font("Showcard Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMove.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnMove.Location = new System.Drawing.Point(454, 287);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(120, 57);
            this.btnMove.TabIndex = 6;
            this.btnMove.Text = "Move";
            this.btnMove.UseVisualStyleBackColor = false;
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBack.Font = new System.Drawing.Font("Showcard Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnBack.Location = new System.Drawing.Point(328, 287);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 57);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(925, 607);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnMove);
            this.Controls.Add(this.ctrlTraficLight3);
            this.Controls.Add(this.ctrlTraficLight4);
            this.Controls.Add(this.pbCar);
            this.Controls.Add(this.ctrlTraficLight1);
            this.Controls.Add(this.ctrlTraficLight2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmMain";
            this.Text = "frmMain";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbCar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlTraficLight ctrlTraficLight1;
        private ctrlTraficLight ctrlTraficLight2;
        private ctrlTraficLight ctrlTraficLight3;
        private ctrlTraficLight ctrlTraficLight4;
        private System.Windows.Forms.PictureBox pbCar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnBack;
    }
}


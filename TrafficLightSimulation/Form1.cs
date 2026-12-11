using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace trafic_light_Project
{
    public partial class Form1 : Form
    {
        private int _ViolationsCount;
        public Form1(int ViolationsCount)
        {
            InitializeComponent();
            this._ViolationsCount = ViolationsCount;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if(this._ViolationsCount < 3)
            {
                lblMessage.Text = $"Stop, Traffic violation number:  {_ViolationsCount}";
            }
            else
            {
                lblMessage.Text = "Your driving license was detained due to exceeding the maximum limit for traffic signal voilations.";
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

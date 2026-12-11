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
    public partial class frmMain : Form
    {
        private readonly Point[] _CarPositions ={
            new Point(235, 32),  // 0
            new Point(529, 32),  // 1
            new Point(766, 32),  // 2
            new Point(803, 78),  // 3
            new Point(803, 392), // 4
            new Point(803, 475), // 5  
            new Point(508, 490), // 6
            new Point(258, 490), // 7
            new Point(0, 490),   // 8
            new Point(0, 384),   // 9
            new Point(0, 95),   // 10
            new Point(0, 15)     // 11
        };

        private int _CurrentCarPosition = 0;

        private readonly Image[] _CarImages = new Image[4];
        private Size _CarOriginalSize;


        private int _ViolationsCount = 0;

        public frmMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ctrlTraficLight1.Start();
            ctrlTraficLight2.Start();
            ctrlTraficLight3.Start();
            ctrlTraficLight4.Start();

            InitializeCarImages();
            UpdateCar();
        }

        private void ctrlTraficLight1_RedLightOn(object sender, ctrlTraficLight.TraficLightEventArgs e)
        {

            //ctrlTraficLight1.Stop();

            ctrlTraficLight2.CurrentLight = ctrlTraficLight.LightEnum.Green;
            ctrlTraficLight2.Start();
        }

        private void ctrlTraficLight2_RedLightOn(object sender, ctrlTraficLight.TraficLightEventArgs e)
        {
            //ctrlTraficLight2.Stop();

            ctrlTraficLight3.CurrentLight = ctrlTraficLight.LightEnum.Green;
            ctrlTraficLight3.Start();
        }

        private void ctrlTraficLight3_RedLightOn(object sender, ctrlTraficLight.TraficLightEventArgs e)
        {
            //ctrlTraficLight3.Stop();

            ctrlTraficLight4.CurrentLight = ctrlTraficLight.LightEnum.Green;
            ctrlTraficLight4.Start();
        }

        private void ctrlTraficLight4_RedLightOn(object sender, ctrlTraficLight.TraficLightEventArgs e)
        {
            //ctrlTraficLight4.Stop();

            ctrlTraficLight1.CurrentLight = ctrlTraficLight.LightEnum.Green;
            ctrlTraficLight1.Start();
        }

        private void ctrlTraficLight1_OrangeLightOn(object sender, ctrlTraficLight.TraficLightEventArgs e)
        {
            ///MessageBox.Show(e.CurrentLight.ToString());
        }

        private void ctrlTraficLight1_GreenLightOn(object sender, ctrlTraficLight.TraficLightEventArgs e)
        {
            //MessageBox.Show(e.CurrentLight.ToString());
        }


        private bool CanCrossTrafficLight(int Position)        
        {
            switch (Position)
            {
                case 0:
                    return ctrlTraficLight1.CurrentLight == ctrlTraficLight.LightEnum.Green;

                case 3:
                    return ctrlTraficLight2.CurrentLight == ctrlTraficLight.LightEnum.Green;

                case 6:
                    return ctrlTraficLight3.CurrentLight == ctrlTraficLight.LightEnum.Green;

                case 9:
                    return ctrlTraficLight4.CurrentLight == ctrlTraficLight.LightEnum.Green;

                default:
                    return true;
            }
        }

        private void Violation() 
        {
            _ViolationsCount++;
  
            Form1 frm = new Form1(_ViolationsCount);
            frm.ShowDialog();
       
            if(_ViolationsCount == 3)
            {
                btnMove.Enabled = false;
                btnBack.Enabled = false;
            }

        }

        private void btnMove_Click(object sender, EventArgs e)
        {
 

            if (!CanCrossTrafficLight(_CurrentCarPosition))
            {
                Violation();
                return;
            }

            _CurrentCarPosition++;
            if(_CurrentCarPosition >= _CarPositions.Length)
            {
                _CurrentCarPosition = 0;
            }
            UpdateCar();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            int PreviousPosition = _CurrentCarPosition - 1;

            if (PreviousPosition < 0)
            {
                PreviousPosition = _CarPositions.Length - 1;
            }

            if (!CanCrossTrafficLight(PreviousPosition))
            {
                Violation();
                return;
            }

            _CurrentCarPosition = PreviousPosition;

            UpdateCar();
        }

        private void InitializeCarImages()
        {
            _CarOriginalSize = pbCar.Size;

            _CarImages[0] = (Image)pbCar.Image.Clone();            

            _CarImages[1] = (Image)_CarImages[0].Clone();
            _CarImages[1].RotateFlip(RotateFlipType.Rotate90FlipNone);

            _CarImages[2] = (Image)_CarImages[0].Clone();
            _CarImages[2].RotateFlip(RotateFlipType.Rotate180FlipNone);

            _CarImages[3] = (Image)_CarImages[0].Clone();
            _CarImages[3].RotateFlip(RotateFlipType.Rotate270FlipNone);
        }

        private void UpdateCar()
        {
            int Direction = _CurrentCarPosition / 3;

            pbCar.Image = _CarImages[Direction];

            if (Direction == 1 || Direction == 3)
            {
                pbCar.Size = new Size(
                    _CarOriginalSize.Height,
                    _CarOriginalSize.Width);
            }
            else
            {
                pbCar.Size = _CarOriginalSize;
            }

            pbCar.Location = _CarPositions[_CurrentCarPosition];
        }

        
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Vehicles
{
    public partial class frmVehiclesOverview_AR : Form
    {
        public frmVehiclesOverview_AR()
        {
            InitializeComponent();
            _BuildUI();
        }

        private void _BuildUI()
        {
            this.BackColor = Color.FromArgb(245, 244, 240);
            this.RightToLeft = RightToLeft.Yes;
            // هامش 8px جهة القائمة (يمين) و 12px جهة اليسار
            this.Padding = new Padding(12, 10, 8, 10);

            Panel pnlFrame = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 30, 46),
                Padding = new Padding(2)
            };

            PictureBox picDepartment = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 30, 46),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Properties.Resources.Vehicle_Managment_AR
            };

            pnlFrame.Controls.Add(picDepartment);
            this.Controls.Add(pnlFrame);
        }
    }
}
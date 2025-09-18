using MtkTools;
using SprdTools;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpMobileTools
{
    public partial class MainForm : Form
    {
        private readonly SprdDevice _sprdDevice;
        private readonly MtkDevice _mtkDevice;

        public MainForm()
        {
            InitializeComponent();
            _sprdDevice = new SprdDevice();
            _mtkDevice = new MtkDevice();
        }

        private async void btnTestAsync_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Running...";
            btnTestAsync.Enabled = false;
            await Task.Delay(3000);
            lblStatus.Text = "Completed.";
            btnTestAsync.Enabled = true;
        }

        private async void btnReadInfoSprd_Click(object sender, EventArgs e)
        {
            txtLogSprd.Text = "Reading device info...";
            btnReadInfoSprd.Enabled = false;
            string deviceInfo = await _sprdDevice.ReadDeviceInfo();
            txtLogSprd.Text = deviceInfo;
            btnReadInfoSprd.Enabled = true;
        }

        private async void btnRepairImei_Click(object sender, EventArgs e)
        {
            txtLogMtk.Text = "Repairing IMEI...";
            btnRepairImei.Enabled = false;
            string result = await _mtkDevice.RepairImei(txtImei.Text);
            txtLogMtk.Text = result;
            btnRepairImei.Enabled = true;
        }

        private async void btnRemoveFrp_Click(object sender, EventArgs e)
        {
            txtLogMtk.Text = "Removing FRP...";
            btnRemoveFrp.Enabled = false;
            string result = await _mtkDevice.RemoveFrp();
            txtLogMtk.Text = result;
            btnRemoveFrp.Enabled = true;
        }
    }
}

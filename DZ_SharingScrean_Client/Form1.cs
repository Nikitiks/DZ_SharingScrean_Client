using DZ_SharingScrean_Client.Controller;

namespace DZ_SharingScrean_Client
{
    public partial class Form1 : Form
    {
        SynchronizationContext ctx;
        CancellationTokenSource cts;
        bool isRun = false;
        public Form1()
        {
            InitializeComponent();
            ctx = SynchronizationContext.Current;
        }

        private async void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!isRun)
            {
                cts = new CancellationTokenSource();
                btnStartStop.Text = "Stop";
                ScreenSharing.StartAsync(ctx, cts, pictureBoxScreen);
                isRun = true;
            }
            else
            {
                btnStartStop.Text = "Start";
                ScreenSharing.Stop(cts);
                isRun = false;
            }
        }
    }
}

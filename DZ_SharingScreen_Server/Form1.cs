using DZ_SharingScreen_Server.Controller;

namespace DZ_SharingScreen_Server
{
    public partial class Form1 : Form
    {
        SynchronizationContext ctx;
        CancellationTokenSource cts;
        public Form1()
        {
            InitializeComponent();
            ctx = SynchronizationContext.Current;
            cts = new CancellationTokenSource();
            ScreenSharing.WaitWatch(ctx, cts, pictureBox1);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            ScreenSharing.Stop(cts);
        }
    }
}

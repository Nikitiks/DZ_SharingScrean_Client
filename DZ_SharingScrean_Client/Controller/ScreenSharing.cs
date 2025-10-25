using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DZ_SharingScrean_Client.Controller
{
    public class ScreenSharing
    {
        static public async void StartAsync(SynchronizationContext ctx, CancellationTokenSource cts, PictureBox pictureBoxScreen)
        {
            Socket client = null;
            Bitmap screenPict = null;
            await Task.Run(() =>
            {
                try
                {
                    client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                    IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 49000);

                    while (true)
                    {
                        screenPict = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);

                        using (Graphics g = Graphics.FromImage(screenPict))
                        {
                            g.CopyFromScreen(0, 0, 0, 0, screenPict.Size);
                        }

                        if (cts.IsCancellationRequested)
                        {
                            client.Close();
                            screenPict.Dispose();
                            break;
                        }


                        ctx.Send(s => {

                            pictureBoxScreen.Image = (Bitmap)screenPict.Clone();
                                        }, null);


                        byte[] bytes ;

                        using (MemoryStream memory = new MemoryStream())
                        {
                            screenPict.Save(memory, System.Drawing.Imaging.ImageFormat.Jpeg);
                            bytes = memory.ToArray();
                        }

                        int part_size = 59500;
                        int curr_size = 0;
                        int end_size = 0;
                        int num = 0;
                        while (curr_size < bytes.Length)
                        {
                            if((bytes.Length - curr_size) > part_size)
                            {
                                end_size = part_size + curr_size;
                            }
                            else
                            {
                                end_size = bytes.Length;
                            }

                            int chunkLength = end_size - curr_size;
                            byte[] send_byte = new byte[chunkLength+4];

                            BitConverter.GetBytes(num++).CopyTo(send_byte, 0);

                            Array.Copy(bytes, curr_size, send_byte, 4, chunkLength);
                            
                            client.SendTo(send_byte,0, send_byte.Length, SocketFlags.None, iPEndPoint);

                            curr_size += part_size;
                        }

                        byte[] end = BitConverter.GetBytes(-1);
                        client.SendTo(end, iPEndPoint);

                        //Thread.Sleep(50); // Задержка для того чтобы сервер успел собрать кадр
                    }

                }
                catch(Exception e)
                {
                    MessageBox.Show(e.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    client?.Close();
                    screenPict?.Dispose();
                }
            });
        }
        static public void Stop(CancellationTokenSource cts)
        {
                cts.Cancel();
        }
    }
}

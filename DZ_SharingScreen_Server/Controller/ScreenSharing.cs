using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DZ_SharingScreen_Server.Controller
{
    class ScreenSharing
    {
        static public async void WaitWatch(SynchronizationContext ctx,CancellationTokenSource cts, PictureBox pictureBoxScreen)
        {
            Socket server = null;

            await Task.Run(() =>
            {
                try
                {
                    server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                    server.Bind(new IPEndPoint(IPAddress.Any, 49000));
                    server.ReceiveTimeout = 30000;

                    byte[] buf = new byte[60000];
                    Dictionary<int, byte[]> dict_bytes = new Dictionary<int, byte[]>();
                    while (true)
                    {
                        if (cts.IsCancellationRequested)
                        {
                            server.Close();
                            return;
                        }
                        while (true)
                        {
                            EndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);

                            int bytesRead = server.ReceiveFrom(buf, ref endPoint);

                            if (bytesRead < 4)
                                break;
                            int num = BitConverter.ToInt32(buf, 0);

                            if (num == -1)
                            {
                                break;
                            }

                            int dataLength = bytesRead - 4;
                            byte[] data = new byte[dataLength];

                            Array.Copy(buf, 4, data, 0, dataLength);

                            dict_bytes[num] = data;
                        }

                        if (dict_bytes.Count > 0 && dict_bytes.Values.Sum(v => v.Length) > 20000)
                        {
                            
                            List<byte> list_byte = new List<byte>();

                            foreach (var it in dict_bytes.OrderBy(d => d.Key))
                            {
                                list_byte.AddRange(it.Value);
                            }
                            
                            using (MemoryStream memory = new MemoryStream(list_byte.ToArray()))
                            {
                                try
                                {
                                    Bitmap screenPict = new Bitmap(memory);
                                    ctx.Send(s => pictureBoxScreen.Image = screenPict, null);
                                }
                                catch { }

                            }

                            dict_bytes.Clear();
                        }
                    }
                }
                catch(Exception e)
                {
                    MessageBox.Show(e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    server?.Close();
                }
            });
        }
        static public void Stop(CancellationTokenSource cts)
        {
            cts.Cancel();
        }
    }
}

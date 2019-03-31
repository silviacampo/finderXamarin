using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.MacOS
{
    public partial class MacOSUSBService : BaseComService, IUSBService
    {
        private CancellationTokenSource ReadCancellationTokenSource;
        private int USBListenWait = 0;

        private void Listen(ConnectedUSBDevice ba)
        {
            ReadCancellationTokenSource = new CancellationTokenSource();

            FileStream sd = ba.SerialStream;

            Task.Run(async () =>
            {
                try{
                    using (StreamReader sw = new StreamReader(sd))
                    {
                        while (true)
                        {
                            try
                            {
                                int size = 1024;
                                int offset;
                                if (bufferReceiving == null)
                                {
                                    offset = 0;
                                    bufferReceiving = new byte[size];
                                }
                                else
                                {
                                    offset = bufferReceiving.Length;
                                    Array.Resize(ref bufferReceiving, bufferReceiving.Length + size);
                                }

                                // If task cancellation was requested, comply
                                ReadCancellationTokenSource.Token.ThrowIfCancellationRequested();

                                //sp.Read(bufferReceiving, offset, size);                           
                                int chars = sw.Peek();
                                if (chars > 0)
                                {
                                    char[] input = new char[chars];
                                    sw.Read(input, offset, chars);

                                    bufferReceiving = Encoding.Default.GetBytes(new string(input));

                                    BLEModels.Packet.Packet.GetFirstMessage(bufferReceiving, out byte[] message, out bufferReceiving);
                                    while (message.Count() > 0)
                                    {
                                        var pq = BLEModels.Packet.Packet.DeserializeAndValidate(message);
                                        List<Tuple<string, string>> values = pq.GetValues();
                                        byte addr = pq.GetCollar();
                                        if (addr == 0)
                                        {
                                            //base name
                                            switch ((byte)pq.Header.Command)
                                            {
                                                case (byte)BLEModels.Packet.PacketType.ConnectionInfo:
                                                    string unitid = values.First(v => v.Item1 == "UnitId").Item2;
                                                    var hwid = int.Parse(unitid);
                                                    var b2 = bases.FirstOrDefault(c => c.HWId == unitid);
                                                    if (b2 != null)
                                                    {
                                                        ba.HWId = b2.HWId;
                                                        await SendCollarsAsync(ba, collars);
                                                        await SendGetFileLastVersion(ba);
                                                    }
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                        UpdateLastMessage(ba.HWId);
                                        HandleMessages(message, ba.HWId);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }
                }
                catch(Exception e){

                    var test = e.Message;
                }

            });
        }
    }
}

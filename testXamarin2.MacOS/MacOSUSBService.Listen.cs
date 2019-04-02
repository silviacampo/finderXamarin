using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.MacOS
{
    public partial class MacOSUSBService : BaseComService, IUSBService
    {
        private CancellationTokenSource ReadCancellationTokenSource;

        private void Listen(ConnectedUSBDevice ba)
        {
            ReadCancellationTokenSource = new CancellationTokenSource();

            FileStream sd = new FileStream(ba.PortPath, FileMode.Open, FileAccess.Read,FileShare.ReadWrite);

            Task.Run(async () =>
            {
                try{
                    using (BinaryReader sw = new BinaryReader(sd))
                    {
                        while (true)
                        {
                            byte firstByte=0;
                            byte size = 0;
                            while (true)
                            {
                                try
                                {
                                    firstByte = sw.ReadByte();
                                    if (firstByte == 0x55)
                                    {
                                        size = sw.ReadByte();
                                        break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    continue;
                                }
                            }

                            try
                            {                     

                                int offset;

                                // If task cancellation was requested, comply
                                ReadCancellationTokenSource.Token.ThrowIfCancellationRequested();

                                //sp.Read(bufferReceiving, offset, size); 
                                //int chars = sw.PeekChar();
                                //if (chars >= 0)
                                {
                                    byte[] input = new byte[20];
                                    sw.Read(input, 0, size+2);

                                    if (bufferReceiving == null)
                                    {
                                        offset = 0;
                                        bufferReceiving = new byte[size+4];
                                    }
                                    else
                                    {
                                        offset = bufferReceiving.Length;
                                        Array.Resize(ref bufferReceiving, bufferReceiving.Length + size+4);
                                    }

                                    bufferReceiving[offset + 0] = 0x55;
                                    bufferReceiving[offset + 1] = size;
                                    for (int i = 0; i <  size+2; i++)
                                    {
                                        bufferReceiving[offset+i+2] = input[i];
                                    }
 
                                }
                                    BLEModels.Packet.Packet.GetFirstMessage(bufferReceiving, out byte[] message, out bufferReceiving);
                                    if (message.Count() > 0)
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
													logger.Debug($"Receive base connection info for {hwid}");
													var b2 = bases.FirstOrDefault(c => c.HWId == unitid);
                                                    if (b2 != null)
                                                    {
                                                        ba.HWId = b2.HWId;
														//Base is connected
														logger.Debug($"Connected {ba.HWId}");
														b2.IsConnected = true;
														BaseStatus bs = new BaseStatus
														{
															BaseNumber = b2.BaseNumber,
															IsConnected = b2.IsConnected,
															ConnectedTo = "Me",
															IsCharging = false,
															IsPlugged = false,
															Battery = 0,
															HasBattery = false,
															Radio = 0
														};
														MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bs);
													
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
                            catch (Exception ex)
                            {
								logger.Error(ex.Message);
                            }
                        }
                    }
                }
                catch(Exception e){

					logger.Error(e.Message);
				}

            });
        }
    }
}

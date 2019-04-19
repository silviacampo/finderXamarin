using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Services;
using Windows.Devices.SerialCommunication;
using Windows.Storage.Streams;

namespace testXamarin.UWP
{
	public partial class UWPUSBService : BaseComService, IUSBService
	{
		private async Task Listen(ConnectedUSBDevice d)
		{
            ReadCancellationTokenSource = new CancellationTokenSource();

            SerialDevice sd = d.SerialDevice;
			try
			{				
				//sp.Read(bufferReceiving, offset, size);
				dataReaderObject = new DataReader(sd.InputStream);

				while (!mustStop)
				{
					uint ReadBufferLength = 1024;
					// If task cancellation was requested, comply
					ReadCancellationTokenSource.Token.ThrowIfCancellationRequested();
					// Set InputStreamOptions to complete the asynchronous read operation when one or more bytes is available
					dataReaderObject.InputStreamOptions = InputStreamOptions.Partial;

					// Launch the task and wait
					UInt32 bytesRead = await dataReaderObject.LoadAsync(ReadBufferLength).AsTask(ReadCancellationTokenSource.Token);
					if (bytesRead > 0)
					{
						int size = (int)bytesRead;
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

						dataReaderObject.ReadBytes(bufferReceiving);

						ConnectedUSBDevice ba = (ConnectedUSBDevice)connectedBases.FirstOrDefault(de => ((ConnectedUSBDevice)de).PortName == sd.PortName);

						BLEModels.Packet.Packet.GetFirstMessage(bufferReceiving, out byte[] message, out bufferReceiving);
						while (message.Count() > 0)
						{
							var pq = BLEModels.Packet.Packet.DeserializeAndValidate(message);
							Dictionary<string, string> values = pq.GetValues();
							byte addr = pq.GetCollar();
							if (addr == 0)
							{
								//base name
								switch ((byte)pq.Header.Command)
								{
									case (byte)BLEModels.Packet.PacketType.ConnectionInfo:
										string unitid = values.First(v => v.Key == "UnitId").Value;
										var hwid = uint.Parse(unitid);
										logger.Debug($"Receive base connection info for {hwid}");
										var b2 = bases.FirstOrDefault(c => c.HWId == hwid);
										if (b2 != null)
										{
											ba.HWId = b2.HWId;
											//Base is connected
											BroadcastBaseConnectionStatus(ba.HWId, true);

											await SendHoldMessagesAsync(holdMessagesFlag);
											await SendCollarsAsync(ba, collars);
											await SendGetFileLastVersion(ba);
										}
										break;
									default:
										break;
								}
							}
							UpdateLastMessage(ba.HWId, addr);
							HandleMessages(message, ba.HWId.ToString());
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ex.GetType().Name == "TaskCanceledException")
				{
					if (sd != null)
					{
						sd.Dispose();
					}
					sd = null;
				}
			}
			finally
			{
				// Cleanup once complete
				if (dataReaderObject != null)
				{
					dataReaderObject.DetachStream();
					dataReaderObject = null;
				}
			}
		}
		private void CancelReadTask()
		{
			if (ReadCancellationTokenSource != null)
			{
				if (!ReadCancellationTokenSource.IsCancellationRequested)
				{
					ReadCancellationTokenSource.Cancel();
				}
			}
		}

	}
}

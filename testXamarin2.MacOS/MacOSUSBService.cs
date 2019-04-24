using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;
using testXamarin.MacOS;
using System.IO;

[assembly: Dependency(typeof(MacOSUSBService))]
namespace testXamarin.MacOS
{
    public partial class MacOSUSBService : BaseComService, IUSBService
	{
        private int USBWait = GlobalService.USBWait;
		private bool mustStop = false;
        private string GeneralPortPath = "/dev";
		private string PortPathPattern = "cu.usbmodem*";

		private static byte[] bufferReceiving;

		public MacOSUSBService() : base()
		{
		}

		public void LoadServices(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService, ILogManager logManager)
		{
			if (_baseDataStore == null)
			{
				InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);
			}
		}

		public override void Start()
		{
			CheckSerialPath();
			Device.StartTimer(TimeSpan.FromSeconds(USBWait), loop);
			bool loop()
			{
				CheckSerialPath();
				return !mustStop;
			}
		}

		private void CheckSerialPath()
		{
			//Clean unidentify ports
			foreach (var d in connectedBases)
			{
				if (d.HWId ==0)
				{
					//logger.Debug("USB - Stream disposed HWID null");
					//((ConnectedUSBDevice)d).SerialStream.Dispose();
				}
			}

<<<<<<< HEAD
            string[] ports = Directory.GetFiles(GeneralPortPath, "cu.usbmodem41");
=======
            string[] ports = Directory.GetFiles(GeneralPortPath, PortPathPattern);
>>>>>>> 0a58aee86caadabbab23998f11b30174d223e977
			foreach (var p in ports.ToList())
			{
				if (connectedBases.FirstOrDefault(d => ((ConnectedUSBDevice)d).PortPath == p) == null)
				{
                    ConnectedUSBDevice device;
		           try
		            {
                        device = new ConnectedUSBDevice
                        {
                            PortPath = p,
                            SerialStream = new FileStream(p, FileMode.Open, FileAccess.Write, FileShare.ReadWrite),
                            Semaphore = new SemaphoreSlim(1, 1),
                            MessagesToSend = new List<BLEModels.Packet.MessageToBase>()
                        };
                        Listen(device);						
						connectedBases.Add(device);
						logger.Debug("USB - base listened and added");

						Task.Run(async () => { await SendGetName(device); });
		              }
		              catch (Exception ex){
                        logger.Error(ex.Message);
		                 device = null;
		             }
		         }
			}

				//Clean ports that dissapear
				foreach (var d in connectedBases)
				{
					if (!ports.Contains(((ConnectedUSBDevice)d).PortPath))
				{
					logger.Debug("USB - Stream disposed port dissapears");
					((ConnectedUSBDevice)d).SerialStream.Dispose();

					BroadcastBaseConnectionStatus(d.HWId, false);

					connectedBases.Remove(d);
				}
				}
			}

		public override void Stop()
		{
			foreach (var device in connectedBases)
			{
				((ConnectedUSBDevice)device).SerialStream.Dispose();
				BroadcastBaseConnectionStatus(device.HWId, false);
			}
			connectedBases.Clear();
		}
	}
}

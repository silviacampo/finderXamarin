using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public partial class BaseComService : IBaseComService, IDisposable
    {
		public static List<BLEModels.Base> bases;
		public static List<BLEModels.Collar> collars;
		public static ObservableCollection<BLEModels.ConnectedBaseDevice> connectedBases;
		public bool holdMessagesFlag;
		protected IDataStore<Base> _baseDataStore;
		protected IDataStore<Collar> _collarDataStore;
		protected IDownloadFileService _downloadFileService;

		public const int TimeoutTimerResolution = GlobalService.BaseComTimeoutTimerResolution;
		public const int ConnectionTimeOut = GlobalService.BaseComConnectionTimeOut;
		public const int MessageTimeOut = GlobalService.BaseComMessageTimeOut;
		public const int MessageMaxAttempts = GlobalService.BaseComMessageMaxAttempts;
		protected Timer TimeoutTimer;

		protected static ILogger logger;

		public BaseComService()
		{
			if (TimeoutTimer == null)
			{
				if (connectedBases == null)
				{
					connectedBases = new ObservableCollection<BLEModels.ConnectedBaseDevice>();
					connectedBases.CollectionChanged += ConnectedBases_CollectionChanged;
				}

				TimeoutTimer = new Timer(CheckTimeOuts, null, TimeSpan.Zero, TimeSpan.FromSeconds(TimeoutTimerResolution));

				MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
				{
					bases = new List<BLEModels.Base>();
					foreach (Base mb in items)
					{
						BLEModels.Base bb = BLEModels.Base.FromModelBase(mb);
						bases.Add(bb);
					}
				});

				MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (obj, item) =>
				{
					BLEModels.Base b = BLEModels.Base.FromModelBase(item as Base);
					bases.Add(b);
				});

				MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
				{
					BaseStatus bc = item as BaseStatus;
					var found = bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
					found.IsConnected = bc.IsConnected; //to another device
														//Todo: check other infos about base are not needed at the base com level
				});

				MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), (obj, item) =>
				{
					var found = bases.FirstOrDefault(x => x.BaseNumber == item);
					bases.Remove(found);
				});

				MessagingCenter.Subscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), (obj, items) =>
				{
					collars = new List<BLEModels.Collar>();
					foreach (Collar mc in items)
					{
						BLEModels.Collar bc = BLEModels.Collar.FromModelCollar(mc);
						collars.Add(bc);
						foreach (var dev in connectedBases.Where(c => c.HWId != 0))
						{
							Task.Run(async () => { await SendCollarsAsync(dev, collars); });
						}
					}
				});

				MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
				{
					BLEModels.Collar b = BLEModels.Collar.FromModelCollar(item as Collar);
					collars.Add(b);
					foreach (var dev in connectedBases.Where(c => c.HWId != 0))
					{
						Task.Run(async () => { await SendCollarsAsync(dev, new List<BLEModels.Collar>() { b }); });
					}
				});

				MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
				{
					CollarStatus b = item as CollarStatus;
					var found = collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
					found.IsConnected = b.IsConnected; //to another device
					found.BaseNumber = b.BaseNumber;
					//Todo: check other infos about base are not needed at the base com level
					//Todo: Check bases needs to be push this information

				});

				MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (obj, item) =>
				{
					var found = collars.FirstOrDefault(x => x.CollarNumber == item);
					collars.Remove(found);
					////Todo: Check bases needs to be push this information
				});

				MessagingCenter.Subscribe<IWebSocketService, string>(this, MessagingCenterService.Items.DownloadFile.ToString(), (obj, path) =>
				{
					Task.Run(async () => { await SendDownloadFileAsync(null, path); });
				});

				MessagingCenter.Subscribe<IWebSocketService, ConfigMode>(this, MessagingCenterService.Items.SwitchMode.ToString(), (obj, config) =>
				{
					Task.Run(async () => { await SendSwitchModeAsync(config); });
				});

				holdMessagesFlag = false;
				MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), (s, e) =>
				{
					holdMessagesFlag = !e; // hold messages when no internet access
					Task.Run(async () => { await SendHoldMessagesAsync(!e); });
				});
			}
		}

		public void InitServices(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService, ILogManager logManager)
		{
			_baseDataStore = baseDataStore;
			_collarDataStore = collarDataStore;
			_downloadFileService = downloadFileService;
			logger = logManager.GetLog();
			LoadItems();
		}

		protected void LoadItems()
		{
			bases = new List<BLEModels.Base>();
			foreach (Base mb in _baseDataStore.GetItemsAsync(true).ToList())
			{
				BLEModels.Base bb = BLEModels.Base.FromModelBase(mb);
				bases.Add(bb);
			}
			collars = new List<BLEModels.Collar>();
			foreach (Collar mc in _collarDataStore.GetItemsAsync(true).ToList())
			{
				BLEModels.Collar bc = BLEModels.Collar.FromModelCollar(mc);
				collars.Add(bc);
			}
		}

		private void CheckTimeOuts(object state)
		{
			if (connectedBases != null)
				foreach (BLEModels.ConnectedBaseDevice d in connectedBases)
				{
					if (d.MessagesToSend.Count > 0)
					{
						if (d.LastMessageSent.Year != 1 && d.LastMessageSent.AddSeconds(MessageTimeOut) < DateTime.Now)
						{ //message expires
							var msg = d.MessagesToSend[0];
							if (msg.Attempt >= MessageMaxAttempts)
							{
								d.MessagesToSend.Remove(msg);
								logger.Debug($"message {msg.MessageId} dump for timeout");
							}
							Task.Run(async () =>
							{								
								if (d.MessagesToSend.Count > 0)
								{
                                    await WriteMessageAsync(d);
                                    logger.Debug($"message {d.MessagesToSend[0].MessageId} sent for timeout");
								}
								logger.Debug($"{d.MessagesToSend.Count} messages in queue");
							});
						}
					}
                    if (d.HWId != 0)
                    {
                        BLEModels.Base ba = bases.FirstOrDefault(b => b.HWId == d.HWId);
                        if (ba.IsConnected	&& ba.LastMessage != null && ba.LastMessage.Year != 1 && ba.LastMessage.AddSeconds(ConnectionTimeOut) < DateTime.Now)
                        { //connection expires because base do not sent any message in 10 mins
                            BroadcastBaseConnectionStatus(ba.HWId, false);
                        }
                        if (ba.Collars != null)
                        foreach (BLEModels.Collar c in ba.Collars)
                        {
							BLEModels.Collar co = collars.FirstOrDefault(col => col.HWId == c.HWId);
							if (co != null && co.IsConnected && c.LastMessage != null && c.LastMessage.Year != 1 && c.LastMessage.AddSeconds(ConnectionTimeOut) < DateTime.Now)
                            { //connection expires because collar do not sent any message in 10 mins
                                BroadcastCollarConnectionStatus(c.HWId, false, ba.HWId);
                            }
                        }
                    }
				}

			
		}

		private void ConnectedBases_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			logger.Debug($"discover devices change {connectedBases.Count()}");
			MessagingCenter.Send<IBaseComService, List<uint>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), connectedBases.Select(d => d.HWId).ToList());
		}

		protected void BroadcastBaseConnectionStatus(uint HWId, bool connected)
		{
			if (connected)
			{
				logger.Debug($"Connected {HWId}");
			}
			else
			{
				logger.Debug($"Disconnected {HWId}");
			}
			var b = bases.Find(c => c.HWId == HWId);
			b.IsConnected = connected;
			BaseStatus bs = new BaseStatus
			{
				BaseNumber = b.BaseNumber,
				IsConnected = b.IsConnected,
				ConnectedTo = connected ? "Me" : string.Empty,
				IsCharging = false,
				IsPlugged = false,
				Battery = 0,
				HasBattery = false,
				Radio = 0
			};
			MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bs);
		}

		protected void BroadcastCollarConnectionStatus(uint HWId, bool connected, uint BaseHWId)
		{
			if (connected)
			{
				logger.Debug($"Connected {HWId}");
			}
			else
			{
				logger.Debug($"Disconnected {HWId}");
			}
			var b = collars.Find(c => c.HWId == HWId);
			b.IsConnected = connected;

			var @base = bases.Find(c => c.HWId == BaseHWId);
			if (connected)
			{
				@base.Collars.Add(b);
			}
			else
			{
				if (@base.Collars.Contains(b)) {
					@base.Collars.Remove(b);
				}
			}

				CollarStatus bs = new CollarStatus
				{
					CollarNumber = b.CollarNumber,
					IsConnected = b.IsConnected,
					ConnectedTo = connected ? @base.Name : string.Empty,
					IsGPSConnected = false,
					Battery = 0,
					Radio = 0,
					BaseNumber = b.BaseNumber
				};
			MessagingCenter.Send<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), bs);
		}

		public virtual void Start()
		{
			throw new NotImplementedException();
		}

		public virtual void Stop()
		{
			throw new NotImplementedException();
		}

        bool is_disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (!is_disposed) // only dispose once!
            {
                if (disposing)
                {
                   logger.Debug("Not in destructor, OK to reference other objects");
                }
                // perform cleanup for this object
                logger.Debug("Disposing...");
                MessagingCenter.Unsubscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, string>(this, MessagingCenterService.Items.DownloadFile.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, ConfigMode>(this, MessagingCenterService.Items.SwitchMode.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString());
            }
            this.is_disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            // tell the GC not to finalize
            GC.SuppressFinalize(this);
        }

        ~ BaseComService() {
            Dispose(false);
        }
	}
}

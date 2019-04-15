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
    public partial class BaseComService : IBaseComService
    {
        public static List<BLEModels.Base> bases;
        public static List<BLEModels.Collar> collars;
        public static ObservableCollection<BLEModels.ConnectedBaseDevice> connectedBases;
		public bool holdMessagesFlag;
        protected IDataStore<Base> _baseDataStore;
        protected IDataStore<Collar> _collarDataStore;
        protected IDownloadFileService _downloadFileService;

        public const int TimeoutTimerResolution = GlobalService.BaseComTimeoutTimerResolution;
        public const int MessageTimeOut = GlobalService.BaseComMessageTimeOut;
        public const int MessageMaxAttempts = GlobalService.BaseComMessageMaxAttempts;
        protected Timer TimeoutTimer;

		protected static ILogger logger;

		public BaseComService()
        {
			try
			{
				logger = DependencyService.Get<ILogManager>().GetLog();
			}
			catch (Exception ex) {
				var test = ex.Message;
			}

			if (TimeoutTimer == null)
            {
                if (connectedBases == null)
                {
                    connectedBases = new ObservableCollection<BLEModels.ConnectedBaseDevice>();
                    connectedBases.CollectionChanged += ConnectedBases_CollectionChanged;
                }

                TimeoutTimer = new Timer(CheckMessagesTimeOut, null, TimeSpan.Zero, TimeSpan.FromSeconds(TimeoutTimerResolution));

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
                        foreach (var dev in connectedBases.Where(c => !string.IsNullOrEmpty(c.HWId)))
                        {
                            Task.Run(async () => { await SendCollarsAsync(dev, collars); });
                        }
                    }
                });

                MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
                {
                    BLEModels.Collar b = BLEModels.Collar.FromModelCollar(item as Collar);
                    collars.Add(b);
                    foreach (var dev in connectedBases.Where(c => !string.IsNullOrEmpty(c.HWId)))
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

        public void InitServices(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService)
        {
            _baseDataStore = baseDataStore;
            _collarDataStore = collarDataStore;
            _downloadFileService = downloadFileService;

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

        private void CheckMessagesTimeOut(object state)
        {
            if (connectedBases != null)
                foreach (BLEModels.ConnectedBaseDevice d in connectedBases)
                {
                    if (d.MessagesToSend.Count > 0)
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
                                await WriteMessageAsync(d);
                                if (d.MessagesToSend.Count > 0)
                                {
                                    logger.Debug($"message {d.MessagesToSend[0].MessageId} sent for timeout");
                                }
                                logger.Debug($"{d.MessagesToSend.Count} messages in queue");
                            });
                        }
                }
        }

        private void ConnectedBases_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
           logger.Debug($"discover devices change {connectedBases.Count()}");
            MessagingCenter.Send<IBaseComService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), connectedBases.Select(d => d.HWId).ToList());
        }

		protected void BroadcastBaseConnectionStatus(string HWId, bool connected)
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

		public virtual void Start()
        {
            throw new NotImplementedException();
        }

        public virtual void Stop()
        {
            throw new NotImplementedException();
        }
    }
}

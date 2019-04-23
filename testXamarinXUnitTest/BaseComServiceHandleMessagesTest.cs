using Xunit;
using testXamarin.Models;
using testXamarin.Services;
using System.Collections.Generic;

namespace testXamarinXUnitTest
{
	public class BaseComServiceHandleMessagesTest
	{
		[Fact]
		public void CollarStatusPacketMissingRadioFieldsTest() {
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, HWId="101", Name="test", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			List<Collar> mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			ILogManager logManager = new MockLogManager();
			var baseCommService = new BaseComService();
			baseCommService.InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

			string HWId = "101";

			Dictionary<string, string> values = new Dictionary<string, string> { ["Packet"] = "CollarStatus", ["LoraRxPower"] = "40", ["Flags"] = "0", ["FailedLoraPackets"] = "0", ["FailedGpsLocks"] = "0", ["LoraPackets"] = "4", ["GpsLocks"] = "3", ["BatVoltage"] = "12816", ["CollarNumber"] = "1", ["GpsSeconds"] = "6", ["LoraSeconds"] = "14", ["reserved3"] = "0" };

			CollarStatus cs = baseCommService.ParseCollarStatus(HWId, values, out BaseStatus bs);
			CollarStatus expected = new CollarStatus { BaseNumber = 1, Battery = 12816, CollarNumber = 1, ConnectedTo = "Me", IsConnected = true, IsGPSConnected = true, Radio = 0 };
			Assert.Equal(expected.Radio,cs.Radio);
			Assert.Equal(0, bs.Radio);
		}

		[Fact]
		public void CollarStatusPacketHavingRadioFieldsTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, HWId="101", Name="test", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			List<Collar> mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			ILogManager logManager = new MockLogManager();
			var baseCommService = new BaseComService();
			baseCommService.InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

			string HWId = "101";
			Dictionary<string, string> values = new Dictionary<string, string> { ["Packet"] = "CollarStatus", ["LoraCollarPower"] = "40", ["Flags"] = "0", ["FailedLoraPackets"] = "0", ["FailedGpsLocks"] = "0", ["LoraPackets"] = "4", ["GpsLocks"] = "3", ["BatVoltage"] = "12816", ["CollarNumber"] = "1", ["GpsSeconds"] = "6", ["LoraSeconds"] = "14", ["LoraBasePower"] = "50" };

			CollarStatus cs = baseCommService.ParseCollarStatus(HWId, values, out BaseStatus bs);
			CollarStatus expected = new CollarStatus { BaseNumber = 1, Battery = 12816, CollarNumber = 1, ConnectedTo = "Me", IsConnected = true, IsGPSConnected = true, Radio = 40 };
			Assert.Equal(expected.Radio, cs.Radio);
			Assert.Equal(50, bs.Radio);
		}

		[Fact]
		public void BaseStatusPacketTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, HWId="101", Name="test", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			List<Collar> mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			ILogManager logManager = new MockLogManager();
			var baseCommService = new BaseComService();
			baseCommService.InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

			string HWId = "101";

			Dictionary<string, string> values = new Dictionary<string, string> { ["Packet"] = "BaseStatus", ["LoraRxPower"] = "18", ["BleRxPower"] = "0", ["FailedLoraPackets"] = "0", ["FailedBlePackets"] = "0", ["LoraPackets"] = "20", ["BlePackets"] = "5", ["ChargingStatus"] = "2", ["reserved"] = "0", ["BatVoltage"] = "50", ["UsbVoltage"] = "0" };

			BaseStatus cs = baseCommService.ParseBaseStatus(HWId, values);
			BaseStatus expected = new BaseStatus { BaseNumber = 1, Battery = 50, HasBattery = true, IsCharging = false, ConnectedTo = "Me", IsConnected = true, IsPlugged = false, Radio = 0 };
			Assert.Equal(expected.BaseNumber, cs.BaseNumber);
			Assert.Equal(expected.Battery, cs.Battery);
			Assert.Equal(expected.HasBattery, cs.HasBattery);
			Assert.Equal(expected.IsCharging, cs.IsCharging);
			Assert.Equal(expected.ConnectedTo, cs.ConnectedTo);
			Assert.Equal(expected.IsConnected, cs.IsConnected);
			Assert.Equal(expected.IsPlugged, cs.IsPlugged);
			Assert.Equal(expected.Radio, cs.Radio);
		}

		[Fact]
		public void BaseStatusPacketCollarHavingRadioDataTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, HWId="101", Name="test", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			List<Collar> mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			ILogManager logManager = new MockLogManager();
			var baseCommService = new BaseComService();
			baseCommService.InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

			string HWId = "101";

			Dictionary<string, string> values = new Dictionary<string, string> { ["Packet"] = "CollarStatus", ["LoraCollarPower"] = "40", ["Flags"] = "0", ["FailedLoraPackets"] = "0", ["FailedGpsLocks"] = "0", ["LoraPackets"] = "4", ["GpsLocks"] = "3", ["BatVoltage"] = "12816", ["CollarNumber"] = "1", ["GpsSeconds"] = "6", ["LoraSeconds"] = "14", ["LoraBasePower"] = "50" };

			CollarStatus cs = baseCommService.ParseCollarStatus(HWId, values, out BaseStatus bs1);

			values = new Dictionary<string, string> { ["Packet"] = "BaseStatus", ["LoraRxPower"] = "18", ["BleRxPower"] = "0", ["FailedLoraPackets"] = "0", ["FailedBlePackets"] = "0", ["LoraPackets"] = "20", ["BlePackets"] = "5", ["ChargingStatus"] = "2", ["reserved"] = "0", ["BatVoltage"] = "50", ["UsbVoltage"] = "0" };

			BaseStatus bs = baseCommService.ParseBaseStatus(HWId, values);
			BaseStatus expected = new BaseStatus { BaseNumber = 1, Battery = 50, HasBattery = true, IsCharging = false, ConnectedTo = "Me", IsConnected = true, IsPlugged = false, Radio = 50 };
			Assert.Equal(expected.BaseNumber, bs.BaseNumber);
			Assert.Equal(expected.Battery, bs.Battery);
			Assert.Equal(expected.HasBattery, bs.HasBattery);
			Assert.Equal(expected.IsCharging, bs.IsCharging);
			Assert.Equal(expected.ConnectedTo, bs.ConnectedTo);
			Assert.Equal(expected.IsConnected, bs.IsConnected);
			Assert.Equal(expected.IsPlugged, bs.IsPlugged);
			Assert.Equal(expected.Radio, bs.Radio);
			Assert.Equal(expected.Radio, bs1.Radio);
		}

		[Fact]
		public void GPSPointPacketTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, HWId="101", Name="test", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			List<Collar> mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			ILogManager logManager = new MockLogManager();
			var baseCommService = new BaseComService();
			baseCommService.InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

			string HWId = "101";

			Dictionary<string, string> values = new Dictionary<string, string> {  ["Packet"] = "GpsPoint", ["Latitude"] = "455274103", ["Longitude"] = "-736826846", ["Epoch"] = "1555338809", ["Flags"] = "128", ["ErrorSats"] = "197", ["reserved"] = "0", ["CollarNumber"] = "1"};

		GPSPoint cs = baseCommService.ParseGPSPoint(HWId, values);
			GPSPoint expected = new GPSPoint { Longitude= -736826846, Latitude = 455274103, CollarNumber = 1, CreatedDate = new System.DateTime(1555338809) };
			//Todo
			//Assert.Equal(expected.Longitude, cs.Longitude);
			//Assert.Equal(expected.Latitude, cs.Latitude);
			Assert.Equal(expected.CollarNumber, cs.CollarNumber);
			//Assert.Equal(expected.CreatedDate, cs.CreatedDate);
		}

		[Fact]
		public void CollarConnectionInfoTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, HWId="101", Name="test", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			List<Collar> mockCollars = new List<Collar>
			{
				new Collar { HWId="1000001", CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			ILogManager logManager = new MockLogManager();
			var baseCommService = new BaseComService();
			baseCommService.InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

			string HWId = "101";

			Dictionary<string, string> values = new Dictionary<string, string> { ["Packet"] = "ConnectionInfo", ["UnitId"] = "1000001", ["CollarNumber"] = "1", ["reserved1"] = "0", ["reserved2"] = "0", ["reserved3"] = "0"};

			CollarStatus cs = baseCommService.ParseConnectionInfo(HWId, values);
			CollarStatus expected = new CollarStatus { BaseNumber = 1, Battery = 0, CollarNumber = 1, ConnectedTo = "Me", IsConnected = true, IsGPSConnected = false, Radio = 0 };
			Assert.Equal(expected.BaseNumber, cs.BaseNumber);
			Assert.Equal(expected.Battery, cs.Battery);
			Assert.Equal(expected.CollarNumber, cs.CollarNumber);
			Assert.Equal(expected.ConnectedTo, cs.ConnectedTo);
			Assert.Equal(expected.IsConnected, cs.IsConnected);
			Assert.Equal(expected.IsGPSConnected, cs.IsGPSConnected);
			Assert.Equal(expected.Radio, cs.Radio);
		}
	}
}

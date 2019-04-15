using System;
using System.Text;
using Xunit;


namespace testXamarinXUnitTest
{
    public class BaseComPacketTest
    {
        [Fact]
        public void InitCollarTest()
        {
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.InitCollar)
			{
				Data = new testXamarin.BLEModels.Packet.InitCollarStruct
				{
					CollarNumber = 1,
					UnitId = 123456,
					Hash = 0
				}
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = BitConverter.ToString(bytes);
			Assert.Equal("55-10-02-00-00-00-00-00-00-00-00-40-E2-01-00-01-00-00-00-4C", serialisedMessage);

			//valider the value in bytes for this special collar
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try {
				testXamarin.BLEModels.Packet.InitCollarStruct payload = (testXamarin.BLEModels.Packet.InitCollarStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch {
				Assert.True(false);
			}
		}

		[Fact]
		public void CollarConnectedTest()
		{
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.ConnectionInfo)
			{
				Data = new testXamarin.BLEModels.Packet.ConnectionInfoStruct
				{
					CollarNumber = 1,
					UnitId = 123456,
					reserved1 = 1,
					reserved2 = 2,
					reserved3 = 3
				}
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = BitConverter.ToString(bytes);
			Assert.Equal("55-08-01-40-E2-01-00-01-01-02-03-64", serialisedMessage);

			//valider the value in bytes for this special collar
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try
			{
				testXamarin.BLEModels.Packet.ConnectionInfoStruct payload = (testXamarin.BLEModels.Packet.ConnectionInfoStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch
			{
				Assert.True(false);
			}
		}

		[Fact]
		public void CollarStatusTest()
		{
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.CollarStatus)
			{
				Data = new testXamarin.BLEModels.Packet.CollarStatusStruct
				{
					CollarNumber = 1, BatVoltage = 50, FailedGpsLocks = 0, FailedLoraPackets = 1, Flags = 7, GpsLocks = 2 , GpsSeconds = 3, LoraPackets= 4, LoraCollarPower=40, LoraSeconds= 5, reserved3 = 6,
                    LoraBasePower = 50,
                }
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = BitConverter.ToString(bytes);
			Assert.Equal("55-0C-05-28-07-01-00-04-02-32-32-01-03-05-06-15", serialisedMessage);

			//valider the value in bytes for this special collar
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try
			{
				testXamarin.BLEModels.Packet.CollarStatusStruct payload = (testXamarin.BLEModels.Packet.CollarStatusStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch
			{
				Assert.True(false);
			}
		}

		[Fact]
		public void GPSPointTest()
		{
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.GpsPoint)
			{
				Data = new testXamarin.BLEModels.Packet.GpsPointStruct
				{
					CollarNumber = 1,
					Latitude = 455130250,
					Longitude = -737208630,
					Epoch = (uint)(new DateTime(2018,07,10).Ticks >> 10),
					Flags = 7,
					ErrorSats = 8,
					reserved = 1
				}
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = BitConverter.ToString(bytes);
			Assert.Equal("55-10-04-8A-BC-20-1B-CA-16-0F-D4-C0-1A-05-7E-07-08-01-01-CE", serialisedMessage);

			//valider the value in bytes for this special collar
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try
			{
				testXamarin.BLEModels.Packet.GpsPointStruct payload = (testXamarin.BLEModels.Packet.GpsPointStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch
			{
				Assert.True(false);
			}
		}

		[Fact]
		public void QueryTest()
		{
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.Query)
			{
				Data = new testXamarin.BLEModels.Packet.QueryStruct
				{
					CollarNumber = 1,
					Command = 2,
					Param1 = 3,
					Param2 = 4
				}
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = BitConverter.ToString(bytes);
			Assert.Equal("55-04-09-02-01-03-04-50", serialisedMessage);

			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try
			{
				testXamarin.BLEModels.Packet.QueryStruct payload = (testXamarin.BLEModels.Packet.QueryStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch
			{
				Assert.True(false);
			}
		}
	}
}

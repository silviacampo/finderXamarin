using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using testXamarin.Packet;

namespace testXamarin.BLEModels.Packet
{
    public class Packet<T> where T : struct
	{
		private Header Header { get; set; }
		public PacketType Type { get; set; }
		public T Data { get; set; }

		public Packet(Header hdr)
		{
			Header = hdr;
		}

		public Packet(PacketType type)
		{
			Header = new Header(type);
		}

		public byte[] SerializePayload()
		{
			return DataConverter.Serialize<T>(Data);
		}
		public void DeserializePayload(byte[] b)
		{
			Data = DataConverter.Deserialize<T>(b);
		}

		public byte[] Serialize()
		{
			byte[] hdr;
			byte[] payload;
			byte[] datagram;

			// Generate Payload portion
			payload = SerializePayload();

			// Adjust deserialized header using actual payload length
			hdr = Header.Serialize((byte)(payload.Length));

			// Assemble the whole datagram
			datagram = new byte[payload.Length + Header.Size + Crc8.Size];
			hdr.CopyTo(datagram, 0);
			payload.CopyTo(datagram, Header.Size);

			// Compute and append a CRC-8 at the end
			byte checkSum;
			if ((datagram[2] == (byte)PacketType.PacketReceived) || (datagram[2] == (byte)PacketType.Loopback))
			{
				checkSum = DataConverter.ComputeChecksum(datagram, datagram.Length - 1);    //simplified checksum
			}
			else
			{
				checkSum = Crc8.ComputeCrc8(datagram, datagram.Length - 1);
			}

			datagram[datagram.Length - 1] = checkSum;

			return datagram;
		}

		public static Packet<T> DeserializeAndValidate(byte[] datagram)
		{
			Packet<T> pkt;
			Header hdr = new Header();
			byte[] payload;

			if (datagram == null)
			{
				throw new Exception("Packet.DeserializeAndValidate: null datagram");
			}

			// First attempt to extract Header contents
			try
			{
				hdr.DeserializeAndValidate(datagram);
			}
			catch (Exception)
			{
				throw new Exception("Packet.DeserializeAndValidate: bad header");
			}

			// Verify remaining packet length against what was
			// announced in the Header
			if (datagram.Length != Header.Size + hdr.PayloadLength + Crc8.Size)
			{
				throw new Exception("Packet.DeserializeAndValidate: wrong payload length");
			}

			// Compute and verify CRC-8
			byte checkSum;
			if ((datagram[2] == (byte)PacketType.PacketReceived) || (datagram[2] == (byte)PacketType.Loopback))
			{
				checkSum = DataConverter.ComputeChecksum(datagram, datagram.Length - 1);    //simplified checksum
			}
			else
			{
				checkSum = Crc8.ComputeCrc8(datagram, datagram.Length - 1);
			}

			if (datagram[datagram.Length - 1] != checkSum)
			{
				throw new Exception("Packet.DeserializeAndValidate: bad CRC-8");
			}

			// Construct an empty Packet based on the Operation code in the header.
			// Use already deserialized the Header for this.
			pkt = new Packet<T>(hdr);

			// Deserialize payload
			payload = new byte[hdr.PayloadLength];
			Array.Copy(datagram, Header.Size, payload, 0, hdr.PayloadLength);
			pkt.DeserializePayload(payload);
			return pkt;
		}

		public override string ToString()
		{
			Type type = Data.GetType();
			FieldInfo[] fields = type.GetFields();
			PropertyInfo[] properties = type.GetProperties();

			Dictionary<string, object> values = new Dictionary<string, object>
			{
				{ "Packet: ", this.Type.ToString() }
			};
			Array.ForEach(fields, (field) => values.Add(field.Name, field.GetValue(Data)));
			Array.ForEach(properties, (property) =>
			{
				if (property.CanRead)
					values.Add(property.Name, property.GetValue(Data, null));
			});

			return String.Join(", ", values);
		}

		public List<Tuple<string, string>> GetValues() {
			Type type = Data.GetType();
			FieldInfo[] fields = type.GetFields();
			PropertyInfo[] properties = type.GetProperties();

			Dictionary<string, object> values = new Dictionary<string, object>
			{
				{ "Command ", this.Type.ToString() }
			};
			Array.ForEach(fields, (field) => values.Add(field.Name, field.GetValue(Data)));
			Array.ForEach(properties, (property) =>
			{
				if (property.CanRead)
					values.Add(property.Name, property.GetValue(Data, null));
			});

			List<Tuple<string, string>> items = new List<Tuple<string, string>>();
			foreach (var property in values) {
				items.Add(Tuple.Create(property.Key, property.Value.ToString()));
			}
			return items;
		}

		public static PacketType GetCommand(byte command)
		{
			return (PacketType)Enum.ToObject(typeof(PacketType), command);
		}
	}
	public enum PacketType : byte
	{
		None = 0,
		ConnectionInfo = 1,
		InitCollar = 2,
		GpsCount = 3,
		GpsPoint = 4,
		CollarStatus = 5,
		BaseStatus = 6,
		SendFile = 7,
		FileData = 8,
		Query = 9,
		Acknowledge = 10,
		CollarMode = 11,
		PacketReceived = 12,
		Loopback = 13,
		LastCommand,      //This should always be the last command. Do not use. Only for validation
	}
}

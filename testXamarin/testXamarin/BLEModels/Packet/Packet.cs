using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using testXamarin.Packet;

namespace testXamarin.BLEModels.Packet
{
    class Packet<T> where T : struct
	{
		PacketType Type { get; set; }
		T Data { get; set; }

		public byte[] SerializePayload()
		{
			return DataConverter.Serialize<T>(Data);
		}
		public void DeserializePayload(byte[] b)
		{
			Data = DataConverter.Deserialize<T>(b);
		}

		public override string ToString()
		{
			Type type = Data.GetType();
			FieldInfo[] fields = type.GetFields();
			PropertyInfo[] properties = type.GetProperties();

			Dictionary<string, object> values = new Dictionary<string, object>();
			values.Add("Packet: ", this.Type.ToString());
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

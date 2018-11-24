using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Packet;

namespace testXamarin.BLEModels.Packet
{
    public class PacketHelper
    {
		public static byte[] BuildCollar(Collar collar)
		{
			object data = new InitCollarStruct
			{
				CollarNumber = collar.CollarNumber,
				UnitId = collar.HWId,
				Hash = 0
			};
			byte[] bytes = BuildPacket(PacketType.InitCollar, data);
			return bytes;
		}

		public static byte[] BuildQuery(PacketType type, byte collarNumber)
		{
			object data = new BLEModels.Packet.QueryStruct
			{
				CollarNumber = collarNumber,
				Command = (byte)type
			};

			byte[] bytes = BuildPacket(PacketType.Query, data);
			return bytes; 
			
		}

		public static List<byte[]> BuildFile(string path, FileDescriptorType fileDescriptorType,Version fileVersion)
		{
			byte[] filebytes = File.ReadAllBytes(path);
            uint fileLengh = (uint)filebytes.Length;
            uint numberpackets = (fileLengh + 13) / 14;
            Crc16 crc16 = new Crc16();
            List<object> packets = new List<object>
            {
                new SendFileStruct
                {
                    FileLengh = fileLengh,
                    FileType = fileDescriptorType,
                    FilePayloadPackets = (ushort)numberpackets,
                    Operation = FileOperationType.Open,
                    VersionMayor = (byte)fileVersion.Major,
                    VersionMinor = (byte)fileVersion.Minor,
                    VersionRevision = (byte)fileVersion.Revision,
                    VersionBuild = (byte)fileVersion.Build,
                    CRC16 = crc16.ComputeChecksum(filebytes, (int)fileLengh)
				}
			};
			for (int i = 0; i < numberpackets; i++) {
				packets.Add(new FileDataStruct
				{
					FilePayloadPacketNo = (ushort)(i + 1),
					SequencialData = filebytes.Skip(14 * i).Take(14).ToArray()
			});
			}
			packets.Add(new SendFileStruct
			{
				FileLengh = fileLengh,
				FileType = fileDescriptorType,
				FilePayloadPackets = (ushort)numberpackets,
				Operation = FileOperationType.Close,
                VersionMayor = (byte)fileVersion.Major,
                VersionMinor = (byte)fileVersion.Minor,
                VersionRevision = (byte)fileVersion.Revision,
                VersionBuild = (byte)fileVersion.Build,
                CRC16 = crc16.ComputeChecksum(filebytes, (int)fileLengh)
			});
			packets.Add(new SendFileStruct
			{
				FileLengh = fileLengh,
				FileType = fileDescriptorType,
				FilePayloadPackets = (ushort)numberpackets,
				Operation = FileOperationType.Check,
                VersionMayor = (byte)fileVersion.Major,
                VersionMinor = (byte)fileVersion.Minor,
                VersionRevision = (byte)fileVersion.Revision,
                VersionBuild = (byte)fileVersion.Build,
                CRC16 = crc16.ComputeChecksum(filebytes, (int)fileLengh)
			});
			packets.Add(new SendFileStruct
			{
				FileLengh = fileLengh,
				FileType = fileDescriptorType,
				FilePayloadPackets = (ushort)numberpackets,
				Operation = FileOperationType.DoUpdate,
                VersionMayor = (byte)fileVersion.Major,
                VersionMinor = (byte)fileVersion.Minor,
                VersionRevision = (byte)fileVersion.Revision,
                VersionBuild = (byte)fileVersion.Build,
                CRC16 = crc16.ComputeChecksum(filebytes, (int)fileLengh)
			});
			List<byte[]> bytes = BuildListPacket(PacketType.SendFile, packets);
			return bytes;

		}

		private static List<byte[]> BuildListPacket(PacketType type, List<object> data)
		{
			List<byte[]> bytes = new List<byte[]>();
			foreach (var o in data)
			{
				Packet p = new Packet(type)
				{
					Data = o
				};
				bytes.Add(p.Serialize());
			}
			return bytes;
		}

		private static byte[] BuildPacket(PacketType type, object data)
		{
			Packet p = new Packet(type)
			{
				Data = data
			};
			byte[] bytes = p.Serialize();
			return bytes;
		}
	}
}

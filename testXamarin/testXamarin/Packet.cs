using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace testXamarin.Packet
{
    public abstract class Packet
    {
        public const byte CollarNumberMask = 0b01111111;
        public const byte CollarAny = 0b01111111;
        public const byte CollarNone = 0b01111110;
        public const byte KeepAliveMask = 0b10000000;
        public const byte ValidGps = 0b10000000;
        public const byte ActivityMask = 0b00001111;
        public const byte ErrorMask = 0b11110000;
        public const byte NumSatMask = 0b00001111;
        public const byte ConnectedMask = 0b00000001;
        public const byte DisconnectedMask = 0b00000010;
        public const byte TimeoutMask = 0b00000100;
        public abstract byte[] SerializePayload();
        public abstract void DeserializePayload(byte[] rawData);
        public abstract override string ToString();
        public abstract List<Tuple<string, string>> GetValues();
        public abstract byte GetCollar();
        public virtual bool GetKeepAlive() { return false; }
        public virtual void SetKeepAlive(bool keepAlive) { }
        public Header header { get; private set; }

        Packet()
        {
            throw new Exception("Packet: Don't use default constructor");
        }
        /// <summary>
        ///     Packet constructor, used only for generated packets (i.e. to be sent out).
        /// </summary>
        /// <param name="command">
        ///     command to be used with the associated Header constructor.
        /// </param>
        protected Packet(Header.CommandType command)
        {
            header = new Header(command);
        }

        /// <summary>
        ///     Packet constructor, used only for received packets.
        /// </summary>
        /// <param name="hdr">
        ///     Existing Header to be used with reconstructed Packet.
        /// </param>
        protected Packet(Header hdr)
        {
            header = hdr;
        }

        public byte[] Serialize()
        {
            byte[] hdr;
            byte[] payload;
            byte[] datagram;

            // Generate Payload portion
            payload = this.SerializePayload();

            // Adjust deserialized header using actual payload length
            hdr = header.Serialize((byte)(payload.Length));

            // Assemble the whole datagram
            datagram = new byte[payload.Length + Header.Size + Crc8.Size];
            hdr.CopyTo(datagram, 0);
            payload.CopyTo(datagram, Header.Size);

            // Compute and append a CRC-8 at the end
            byte checkSum;
            if ((datagram[2] == (byte)Header.CommandType.PacketReceived) || (datagram[2] == (byte)Header.CommandType.Loopback))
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

        public static Packet DeserializePayload(Header.CommandType command, byte[] payload)
        {
            Packet pkt;
            Header hdr = new Header(command);
            switch (hdr.Command)
            {
                case Header.CommandType.ConnectionInfo:
                    pkt = new ConnectionInfo(hdr);
                    break;
                case Header.CommandType.UnlockBle:
                    pkt = new UnlockBle(hdr);
                    break;
                case Header.CommandType.GpsCount:
                    pkt = new GpsCount(hdr);
                    break;
                case Header.CommandType.GpsPoint:
                    pkt = new GpsPoint(hdr);
                    break;
                case Header.CommandType.BaseStatus:
                    pkt = new BaseStatus(hdr);
                    break;
                case Header.CommandType.CollarStatus:
                    pkt = new CollarStatus(hdr);
                    break;
                case Header.CommandType.SendFile:
                    pkt = new SendFile(hdr);
                    break;
                case Header.CommandType.FileData:
                    pkt = new FileData(hdr);
                    break;
                case Header.CommandType.Query:
                    pkt = new Query(hdr);
                    break;
                case Header.CommandType.Acknowledge:
                    pkt = new Acknowledge(hdr);
                    break;
                case Header.CommandType.CollarMode:
                    pkt = new CollarMode(hdr);
                    break;
                case Header.CommandType.PacketReceived:
                    pkt = new PacketReceived(hdr);
                    break;
                case Header.CommandType.Loopback:
                    pkt = new Loopback(hdr);
                    break;
                default:
                    pkt = new UnsupportedFormat(hdr);
                    break;
            }

            pkt.DeserializePayload(payload);
            return pkt;
        }

        public static Packet DeserializeAndValidate(byte[] datagram)
        {
            Packet pkt;
            Header hdr = new Header();
            byte[] payload;
            int paddedLength;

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
            if ((datagram[2] == (byte)Header.CommandType.PacketReceived) || (datagram[2] == (byte)Header.CommandType.Loopback))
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

            switch (hdr.Command)
            {
                case Header.CommandType.ConnectionInfo:
                    pkt = new ConnectionInfo(hdr);
                    break;
                case Header.CommandType.UnlockBle:
                    pkt = new UnlockBle(hdr);
                    break;
                case Header.CommandType.GpsCount:
                    pkt = new GpsCount(hdr);
                    break;
                case Header.CommandType.GpsPoint:
                    pkt = new GpsPoint(hdr);
                    break;
                case Header.CommandType.BaseStatus:
                    pkt = new BaseStatus(hdr);
                    break;
                case Header.CommandType.CollarStatus:
                    pkt = new CollarStatus(hdr);
                    break;
                case Header.CommandType.SendFile:
                    pkt = new SendFile(hdr);
                    break;
                case Header.CommandType.FileData:
                    pkt = new FileData(hdr);
                    break;
                case Header.CommandType.Query:
                    pkt = new Query(hdr);
                    break;
                case Header.CommandType.Acknowledge:
                    pkt = new Acknowledge(hdr);
                    break;
                case Header.CommandType.CollarMode:
                    pkt = new CollarMode(hdr);
                    break;
                case Header.CommandType.PacketReceived:
                    pkt = new PacketReceived(hdr);
                    break;
                case Header.CommandType.Loopback:
                    pkt = new Loopback(hdr);
                    break;
                default:
                    pkt = new UnsupportedFormat(hdr);
                    break;
            }

            // Deserialize payload
            payload = new byte[hdr.PayloadLength];
            Array.Copy(datagram, Header.Size, payload, 0, hdr.PayloadLength);
            pkt.DeserializePayload(payload);
            return pkt;
        }

        public static int GetFirstMessage(byte[] data, out byte[] message, out byte[] remaining)
        {
            message = new byte[0];
            remaining = data;
            int messageBegin = -1;
            int firstMessageLen = -1;

            if (data == null)
            {
                //throw new Exception("Packet.DeserializeAndValidate: null datagram");
                return -1;
            }
            for (int i = 0; i < data.Length - Header.Size; i++)
            {
                if (data[i] == Header.Magic)
                {
                    byte[] scrap = new byte[0];
                    DataConverter.Split(data, i, out scrap, out data);
                    Header hdr = new Header();
                    // First attempt to extract Header contents
                    try
                    {
                        hdr.DeserializeAndValidate(data);
                    }
                    catch (Exception)
                    {
                        //throw new Exception("Packet.DeserializeAndValidate: bad header");
                        continue;
                    }
                    // Verify remaining packet length against what was
                    // announced in the Header
                    firstMessageLen = (int)Header.Size + hdr.PayloadLength + Crc8.Size;
                    if (data.Length < firstMessageLen)
                    {
                        //throw new Exception("Packet.DeserializeAndValidate: wrong payload length");
                        remaining = data;
                        return -4;
                    }
                    // Compute and verify CRC-8
                    byte checkSum;
                    if ((hdr.Command == Header.CommandType.PacketReceived) || (hdr.Command == Header.CommandType.Loopback))
                    {
                        checkSum = DataConverter.ComputeChecksum(data, firstMessageLen - 1);    //simplified checksum
                    }
                    else
                    {
                        checkSum = Crc8.ComputeCrc8(data, firstMessageLen - 1);
                    }

                    if (data[firstMessageLen - 1] != checkSum)
                    {
                        //throw new Exception("Packet.DeserializeAndValidate: bad CRC-8");
                        continue;
                    }
                    messageBegin = i;
                    break;
                }
            }
            if (messageBegin < 0)
            {
                remaining = data;
                return -2;
            }

            if (firstMessageLen > 0 && DataConverter.Split(data, firstMessageLen, out message, out remaining))
            {
                return 0;
            }
            return -5;
        }
    }

    /// <summary>
    ///        ConnectionInfo=1,
    ///        UnlockBle=2,
    ///        GpsCount=3,
    ///        GpsPoint=4,
    ///        CollarStatus=5,
    ///        BaseStatus=6,
    ///        SendFile=7,
    ///        FileData=8,
    ///        Query=9,
    ///        Acknowledge=10,
    ///        CollarMode=11
    /// </summary>
    public static class Payload
    {
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct ConnectionInfoStruct
        {
            public uint UnitId;
            public byte CollarNumber;       //"0" is base, "255" means all
            public byte reserved1;
            public byte reserved2;
            public byte reserved3;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct UnlockBleStruct
        {
            public ulong Hash;
            public uint UnitId;
            public byte CollarNumber;       //"0" is base, "255" means all
            public byte reserved1;
            public byte reserved2;
            public byte reserved3;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct GpsCountStruct
        {
            public uint ToReadGpsPoints;
            public uint Index;
            public uint Epoch;      //not signed, seconds since 1970 (ends 2100)
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct GpsPointStruct
        {
            public int Latitude;    //signed, in deg * 10^7 (- is S, + is N) 
            public int Longitude;   //signed, in deg * 10^7 (- is W, + is E)
            public uint Epoch;      //not signed, seconds since 1970 (ends 2100)
            public byte Flags;      //Valid (b7), Interference(b6), encription(b5), activity level (b3~0, 4 bit avg accelerometer rms)
            public byte ErrorSats;      //1,2,3,4,5,6,7,8,10,12,15,18,22,28,36,big mts,  # of sats
            public byte reserved;
            public byte CollarNumber;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct CollarStatusStruct
        {
            public byte LoraRxPower;
            public byte Flags;              //(1) Lora error, (0) Gps error
            public byte FailedLoraPackets;
            public byte FailedGpsLocks;
            public byte LoraPackets;
            public byte GpsLocks;
            public UInt16 BatVoltage;
            public byte CollarNumber;
            public byte GpsSeconds;
            public byte LoraSeconds;
            public byte reserved3;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BaseStatusStruct
        {
            public byte LoraRxPower;
            public byte BleRxPower;
            public byte FailedLoraPackets;
            public byte FailedBlePackets;
            public byte LoraPackets;
            public byte BlePackets;
            public byte ChargingStatus;
            public byte reserved;
            public UInt16 BatVoltage;
            public UInt16 UsbVoltage;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SendFileStruct
        {
            public uint FileLengh;
            public byte[] Name;     //8 chars. If shorter, pad with "0x00"
            public byte Function;   //Gps ephemeris, Gps update, Collar/base Lora update, Ble update, collar/base config                                                 
            public byte Operation;  //Opening, Closing, Checking, DoUpdate file
            public UInt16 CRC16;    //file CRC16 (valid on Closing, Checking, DoUpdate)
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct FileDataStruct
        {
            public byte[] SequencialData;     //16 bytes. If shorter, pad with "0x00". Will be trimmed using fileLengh
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct QueryStruct
        {
            public byte Command;
            public byte CollarNumber;   //CollarNumber, "0" is base, "127" means all + 128 (wait for next query i.e. don't go to sleep)
            public byte Param1;         //Optional
            public byte Param2;         //Optional
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct AcknowledgeStruct
        {
            public byte Command;
            public byte Return;             //Must
            public byte CollarNumber;       //CollarNumber, "0" is base + 128 (wait for next query i.e. don't go to sleep)
            public byte ErrorNumber;        //Optional
            public uint Index;              //#GpsPoint or file index
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct CollarModeStruct
        {
            public byte CollarNumber;       //CollarNumber, "0" is base, 127 all, "OR" 128 (wait for next query i.e. don't go to sleep)
            public byte GpsPeriod;          //in seconds, "0"= tracking mode
            public byte GpsDuration;        //in seconds, Gps active time per period
            public byte NewBandwidth;
            public byte NewSpreadFactor;
            public byte BaseTimeout;     //in 10s of seconds, base will rollback if not all the collars have communicated back
            public byte reserved1;         //Optional
            public byte reserver2;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct PacketReceivedStruct
        {
            public byte Command;
            public byte Rssi;
            public byte Flags;          //Conencted (b0), Disconnected (b1), Indication timeout (b2), 
            public byte Connection;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct LoopbackStruct
        {
            public byte type;   //type 0 piped normally (data_RX), type 1 payload piped to debug_rx 
            public byte[] Echo;
        }

        public static FieldInfo[] GetFieldInfo(Header.CommandType command)
        {
            FieldInfo[] fi;
            switch (command)
            {
                case Header.CommandType.ConnectionInfo:
                    fi = typeof(Payload.ConnectionInfoStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.UnlockBle:
                    fi = typeof(Payload.UnlockBleStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.GpsCount:
                    fi = typeof(Payload.GpsCountStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.GpsPoint:
                    fi = typeof(Payload.GpsPointStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.BaseStatus:
                    fi = typeof(Payload.BaseStatusStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.CollarStatus:
                    fi = typeof(Payload.CollarStatusStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.SendFile:
                    fi = typeof(Payload.SendFileStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.FileData:
                    fi = typeof(Payload.FileDataStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.Query:
                    fi = typeof(Payload.QueryStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.Acknowledge:
                    fi = typeof(Payload.AcknowledgeStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.CollarMode:
                    fi = typeof(Payload.CollarModeStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.PacketReceived:
                    fi = typeof(Payload.PacketReceivedStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case Header.CommandType.Loopback:
                    fi = typeof(Payload.LoopbackStruct).GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                default:
                    return null;
                    break;
            }
            return fi;
        }
    }


    /// <summary>
    ///        ConnectionInfo=1,
    ///        UnlockBle=2,
    ///        GpsCount=3,
    ///        GpsPoint=4,
    ///        CollarStatus=5,
    ///        BaseStatus=6,
    ///        SendFile=7,
    ///        FileData=8,
    ///        Query=9,
    ///        Acknowledge=10,
    ///        CollarMode=11
    /// </summary>

    public class ConnectionInfo : Packet
    {
        public Payload.ConnectionInfoStruct data;
        public ConnectionInfo()
            : base(Header.CommandType.ConnectionInfo)
        { }
        public ConnectionInfo(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.ConnectionInfoStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.ConnectionInfoStruct>(b);
        }

        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "Unit ID = " + data.UnitId + "\r\n";
            ret += "CollarNumber = " + GetCollar() + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("UnitID", data.UnitId.ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            return values;
        }

        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
        public override bool GetKeepAlive()
        {
            return (data.CollarNumber & KeepAliveMask) == KeepAliveMask;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
            data.CollarNumber |= KeepAliveMask;
        }

    }

    public class UnlockBle : Packet
    {
        public Payload.UnlockBleStruct data;
        public UnlockBle()
            : base(Header.CommandType.UnlockBle)
        { }
        public UnlockBle(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.UnlockBleStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.UnlockBleStruct>(b);
        }
        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "Unit ID = " + data.UnitId + "\r\n";
            ret += "CollarNumber = " + GetCollar() + "\r\n";
            ret += "Hash = 0x" + data.Hash.ToString("X16") + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("UnitID", data.UnitId.ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            values.Add(Tuple.Create("Hash", data.Hash.ToString("X16")));
            return values;
        }
        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
        public override bool GetKeepAlive()
        {
            return (data.CollarNumber & KeepAliveMask) == KeepAliveMask;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
            data.CollarNumber |= KeepAliveMask;
        }
    }

    public class GpsCount : Packet
    {
        public Payload.GpsCountStruct data;
        public GpsCount()
            : base(Header.CommandType.GpsCount)
        { }
        public GpsCount(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.GpsCountStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.GpsCountStruct>(b);
        }
        public override string ToString()
        {
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                if (info.Name == "CollarNumber")
                {
                    ret += "CollarNumber = " + GetCollar() + "\r\n";
                }
                else if (!info.Name.Contains("reserved"))
                    ret += info.Name + " = " + (info.GetValue(data) ?? "").ToString() + "\r\n";
            }
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            //TODO: mising values
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
    }
    public class GpsPoint : Packet
    {
        public Payload.GpsPointStruct data;
        public GpsPoint(Payload.GpsPointStruct dataParam)
            : base(Header.CommandType.GpsPoint)
        { data = dataParam; }
        public GpsPoint()
            : base(Header.CommandType.GpsPoint)
        { }
        public GpsPoint(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.GpsPointStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.GpsPointStruct>(b);
        }
        /*            public int Latitude;    //signed, in deg * 10^7 (- is S, + is N) 
            public int Longitude;   //signed, in deg * 10^7 (- is W, + is E)
            public uint Epoch;      //not signed, seconds since 1970 (ends 2100)
            (uint)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
            public byte Flags;      //Valid (b7), Interference(b6), encription(b5), activity level (b3~0, 4 bit avg accelerometer rms)
            public byte ErrorSats;      //1,2,3,4,5,6,7,8,10,12,15,18,22,28,36,big mts,  # of sats
            public byte Reserved;     
            public byte CollarNumber;
         */
        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "Epoch = " + (DataConverter.UnixTimeStampToDateTime(Convert.ToUInt32(data.Epoch)).ToString() + "\r\n");
            ret += "Latitude = " + (Convert.ToDouble(data.Latitude) / 10000000f).ToString() + "\r\n";
            ret += "Longitude = " + (Convert.ToDouble(data.Longitude) / 10000000f).ToString() + "\r\n";
            byte flags = Convert.ToByte(data.Flags);
            ret += "Valid = " + ((flags & ValidGps) == ValidGps) + " ; Activity = " + (flags & ActivityMask) + "\r\n";
            byte errorSats = Convert.ToByte(data.ErrorSats);
            ret += "ErrorLevel = " + ((errorSats & ErrorMask) >> 4) + " ; #Sats = " + (errorSats & NumSatMask) + "\r\n";
            ret += "CollarNumber = " + GetCollar() + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("Epoch", (DataConverter.UnixTimeStampToDateTime(Convert.ToUInt32(data.Epoch)).ToString())));//TODO chose your preferred format
            values.Add(Tuple.Create("Latitude", (Convert.ToDouble(data.Latitude) / 10000000f).ToString()));
            values.Add(Tuple.Create("Longitude", (Convert.ToDouble(data.Longitude) / 10000000f).ToString()));
            byte flags = Convert.ToByte(data.Flags);
            values.Add(Tuple.Create("Valid", ((flags & ValidGps) == ValidGps).ToString()));
            values.Add(Tuple.Create("Activity", (flags & ActivityMask).ToString()));
            byte errorSats = Convert.ToByte(data.ErrorSats);
            values.Add(Tuple.Create("ErrorLevel", ((errorSats & ErrorMask) >> 4).ToString()));
            values.Add(Tuple.Create("#Sats", (errorSats & NumSatMask).ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            return values;
        }
        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
    }
    public class CollarStatus : Packet
    {
        public Payload.CollarStatusStruct data;
        public const byte LoraFail = 0b00000010;
        public const byte GpsFail = 0b00000001;
        public CollarStatus(Payload.CollarStatusStruct dataParam)
            : base(Header.CommandType.CollarStatus)
        { data = dataParam; }
        public CollarStatus()
            : base(Header.CommandType.CollarStatus)
        { }
        public CollarStatus(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.CollarStatusStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.CollarStatusStruct>(b);
        }
        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "CollarNumber = " + GetCollar() + "\r\n";
            bool loraFail = (Convert.ToByte(data.Flags) & LoraFail) == LoraFail;
            bool gpsFail = (Convert.ToByte(data.Flags) & GpsFail) == GpsFail;
            ret += "Flags = " + (loraFail ? "LoraFail" : "") + (gpsFail ? "GpsFail" : "") + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            bool loraFail = (Convert.ToByte(data.Flags) & LoraFail) == LoraFail;
            bool gpsFail = (Convert.ToByte(data.Flags) & GpsFail) == GpsFail;
            values.Add(Tuple.Create("LoraFail", loraFail.ToString()));
            values.Add(Tuple.Create("GpsFail", gpsFail.ToString()));
            // TODO: Complete missing values
            return values;
        }
        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
        public override bool GetKeepAlive()
        {
            return (data.CollarNumber & KeepAliveMask) == KeepAliveMask;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
            data.CollarNumber |= KeepAliveMask;
        }
    }
    public class BaseStatus : Packet
    {
        public Payload.BaseStatusStruct data;
        public BaseStatus()
            : base(Header.CommandType.BaseStatus)
        { }
        public BaseStatus(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.BaseStatusStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.BaseStatusStruct>(b);
        }
        public override string ToString()
        {
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                ret += info.Name + " = " + (info.GetValue(data) ?? "").ToString() + "\r\n";
            }
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            //Generic GetValues TODO: do it better
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                values.Add(Tuple.Create(info.Name, (info.GetValue(data) ?? "").ToString()));
            }
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
    }
    public class SendFile : Packet
    {
        public Payload.SendFileStruct data;
        public SendFile()
            : base(Header.CommandType.SendFile)
        { }
        public SendFile(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.SendFileStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.SendFileStruct>(b);
        }
        public override string ToString()
        {
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                ret += info.Name + " = " + (info.GetValue(data) ?? "").ToString() + "\r\n";
            }
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            //Generic GetValues TODO: do it better
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                values.Add(Tuple.Create(info.Name, (info.GetValue(data) ?? "").ToString()));
            }
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
    }
    public class FileData : Packet
    {
        public Payload.FileDataStruct data;
        public FileData()
            : base(Header.CommandType.FileData)
        { }
        public FileData(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.FileDataStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.FileDataStruct>(b);
        }
        public override string ToString()
        {
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                ret += info.Name + " = " + (info.GetValue(data) ?? "").ToString() + "\r\n";
            }
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            //Generic GetValues TODO: do it better
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                values.Add(Tuple.Create(info.Name, (info.GetValue(data) ?? "").ToString()));
            }
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
    }
    public class Query : Packet
    {
        public Payload.QueryStruct data;
        public Query()
            : base(Header.CommandType.Query)
        { }
        public Query(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.QueryStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.QueryStruct>(b);
        }
        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "CollarNumber = " + GetCollar() + "\r\n";
            ret += "Command = " + Header.GetCommand(data.Command) + "\r\n";
            ret += "Param1 = " + data.Param1 + "\r\n";
            ret += "Param2 = " + data.Param2 + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            values.Add(Tuple.Create("Query", Header.GetCommand(data.Command).ToString()));
            values.Add(Tuple.Create("Param1", data.Param1.ToString()));
            values.Add(Tuple.Create("Param2", data.Param2.ToString()));
            return values;
        }
        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
        public override bool GetKeepAlive()
        {
            return (data.CollarNumber & KeepAliveMask) == KeepAliveMask;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
            data.CollarNumber |= KeepAliveMask;
        }
    }
    public class Acknowledge : Packet
    {
        public Payload.AcknowledgeStruct data;
        public Acknowledge(Header.CommandType command, byte retval, byte collar, byte errorCode, uint index)
            : base(Header.CommandType.Acknowledge)
        {
            data.CollarNumber = collar;
            data.Command = (byte)command;
            data.Return = retval;
            data.ErrorNumber = errorCode;
            data.Index = index;
        }
        public Acknowledge()
            : base(Header.CommandType.Acknowledge)
        { }
        public Acknowledge(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.AcknowledgeStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.AcknowledgeStruct>(b);
        }
        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "CollarNumber = " + GetCollar() + "\r\n";
            ret += "Command = " + Header.GetCommand(data.Command) + "\r\n";
            ret += "Return = " + data.Return + "\r\n";
            ret += "Index = " + data.Index + "\r\n";
            ret += "Error = " + data.ErrorNumber + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("CollarNumber", GetCollar().ToString()));
            values.Add(Tuple.Create("Ack", Header.GetCommand(data.Command).ToString()));
            values.Add(Tuple.Create("Return", data.Return.ToString()));
            values.Add(Tuple.Create("Index", data.Index.ToString()));
            values.Add(Tuple.Create("Error", data.ErrorNumber.ToString()));
            return values;
        }
        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
        public override bool GetKeepAlive()
        {
            return (data.CollarNumber & KeepAliveMask) == KeepAliveMask;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
            data.CollarNumber |= KeepAliveMask;
        }
    }
    public class CollarMode : Packet
    {
        public Payload.CollarModeStruct data;
        public CollarMode()
            : base(Header.CommandType.CollarMode)
        { }
        public CollarMode(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.CollarModeStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.CollarModeStruct>(b);
        }
        public override string ToString()
        {
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                ret += info.Name + " = " + (info.GetValue(data) ?? "").ToString() + "\r\n";
            }
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            //Generic GetValues TODO: do it better
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                values.Add(Tuple.Create(info.Name, (info.GetValue(data) ?? "").ToString()));
            }
            return values;
        }
        public override byte GetCollar()
        {
            return (byte)(data.CollarNumber & CollarNumberMask);
        }
        public override bool GetKeepAlive()
        {
            return (data.CollarNumber & KeepAliveMask) == KeepAliveMask;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
            data.CollarNumber |= KeepAliveMask;
        }
    }
    public class PacketReceived : Packet
    {
        public Payload.PacketReceivedStruct data;
        public PacketReceived()
            : base(Header.CommandType.PacketReceived)
        { }
        public PacketReceived(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return DataConverter.Serialize<Payload.PacketReceivedStruct>(data);
        }
        public override void DeserializePayload(byte[] b)
        {
            data = DataConverter.Deserialize<Payload.PacketReceivedStruct>(b);
        }
        public override string ToString()
        {
            string events = "";
            if ((data.Flags & ConnectedMask) == ConnectedMask) { events += "Ble Connected "; }
            if ((data.Flags & DisconnectedMask) == DisconnectedMask) { events += "Ble Disonnected "; }
            if ((data.Flags & TimeoutMask) == TimeoutMask) { events += "Ble Indication timed out "; }
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "Command = " + Header.GetCommand(data.Command) + "\r\n";
            ret += "Rssi = " + DataConverter.SignedByte2Int(data.Rssi) + " dBm\r\n";
            ret += "Connection = " + data.Connection + "\r\n";
            ret += "Event = " + events + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            //Generic GetValues TODO: do it better
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                values.Add(Tuple.Create(info.Name, (info.GetValue(data) ?? "").ToString()));
            }
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
        public override bool GetKeepAlive()
        {
            return false;
        }
        public override void SetKeepAlive(bool keepAlive)
        {
        }
    }

    public class Loopback : Packet
    {
        public Payload.LoopbackStruct data;
        public Loopback()
            : base(Header.CommandType.Loopback)
        {
            data.type = 0;
            data.Echo = new byte[0];
        }
        public Loopback(Header hdr)
            : base(hdr)
        {
            data.type = 0;
            data.Echo = new byte[0];
        }
        public override byte[] SerializePayload()
        {
            byte[] dat = new byte[data.Echo.Length + 1];
            dat[0] = data.type;
            Buffer.BlockCopy(data.Echo, 0, dat, 1, data.Echo.Length);
            return dat;
        }
        public override void DeserializePayload(byte[] b)
        {
            data.type = b[0];
            data.Echo = new byte[b.Length - 1];
            Buffer.BlockCopy(b, 1, data.Echo, 0, b.Length - 1);
        }
        public override string ToString()
        {
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            ret += "Type = " + data.type + "\r\n";
            ret += "Echo(hex) = 0x" + BitConverter.ToString(data.Echo).Replace("-", string.Empty) + "\r\n";
            ret += "Echo(utf8) = \"" + Encoding.UTF8.GetString(data.Echo) + "\"\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            values.Add(Tuple.Create("Type", data.type.ToString()));
            values.Add(Tuple.Create("Echo(hex)", BitConverter.ToString(data.Echo).Replace("-", string.Empty)));
            values.Add(Tuple.Create("Echo(utf8)", Encoding.UTF8.GetString(data.Echo)));
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
    }

    public class UnsupportedFormat : Packet
    {
        public byte[] data;
        public UnsupportedFormat()
            : base(Header.CommandType.None)
        { }
        public UnsupportedFormat(Header hdr)
            : base(hdr)
        { }
        public override byte[] SerializePayload()
        {
            return new byte[0];
        }
        public override void DeserializePayload(byte[] b)
        {
            data = b;
        }
        public override string ToString()
        {
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                ret += info.Name + " = " + (info.GetValue(data) ?? "").ToString() + "\r\n";
            }
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("Command", header.Command.ToString()));
            //Generic GetValues TODO: do it better
            FieldInfo[] fi = Payload.GetFieldInfo(header.Command);
            string ret = "Packet: " + header.Command.ToString() + "\r\n";
            foreach (FieldInfo info in fi)
            {
                values.Add(Tuple.Create(info.Name, (info.GetValue(data) ?? "").ToString()));
            }
            return values;
        }
        public override byte GetCollar()
        {
            return 0;
        }
    }

    public class Header
    {
        public const byte Magic = 0x55;
        private PacketHeader hdr;
        static public uint Size
        {
            get
            {
                return (uint)Marshal.SizeOf(typeof(PacketHeader));
            }
        }
        public CommandType Command
        {
            get
            {
                return (CommandType)Enum.ToObject(typeof(CommandType), hdr.Command);
            }
        }
        public int PayloadLength
        {
            get
            {
                return hdr.PayloadLength;
            }
        }
        public int PacketLength
        {
            get
            {
                return (int)Header.Size + hdr.PayloadLength + Crc8.Size;
            }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct PacketHeader
        {
            public byte Magic;
            public byte PayloadLength;
            public byte Command;
        }

        public enum CommandType : byte
        {
            None = 0,
            ConnectionInfo = 1,
            UnlockBle = 2,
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

        /// <summary>
        ///     Header constructor, used only for generated packets (i.e. to be sent out).
        /// </summary>
        /// <param name="command">
        ///     Opcode that specifies the binary format for the packet payload.
        /// </param>
        public Header(CommandType command)
        {
            hdr.Magic = Magic;
            hdr.Command = (byte)command;
            hdr.PayloadLength = 0;
        }

        /// <summary>
        ///     Empty Header constructor, used only for recived packets
        /// </summary>
        public Header()
        {
            hdr.Magic = Magic;
            hdr.Command = (byte)CommandType.None;
            hdr.PayloadLength = 0;
        }

        /// <summary>
        ///     Serializes an Header, with adjusted values for some properties.
        /// </summary>
        /// <param name="length">
        ///     Length of the payload portion in 32bit words, including padding if required.
        /// </param>
        /// <returns>
        ///     Byte array representing the serialized Header, in network byte order.
        /// </returns>
        public byte[] Serialize(byte length)
        {
            hdr.PayloadLength = length;
            return DataConverter.Serialize<PacketHeader>(hdr);
        }
        /// <summary>
        ///     Header Factory that deserializes and validates a byte array.
        /// </summary>
        /// <param name="rawData">
        ///     Byte array representing the serialized Header, in network byte order.
        /// </param>
        /// <returns>
        ///     IF valid.
        /// </returns>
        public bool DeserializeAndValidate(byte[] rawData)
        {
            hdr = DataConverter.Deserialize<PacketHeader>(rawData);
            return Validate();
        }
        public static CommandType GetCommand(byte command)
        {
            return (CommandType)Enum.ToObject(typeof(CommandType), command);
        }

        private bool Validate()
        {

            if (hdr.Magic != Magic)
                throw new Exception("Header.Validate - fail, magic");
            if (hdr.Command >= (byte)CommandType.LastCommand)
                throw new Exception("Header.Validate - fail, Command");
            return true;
        }

    }
}
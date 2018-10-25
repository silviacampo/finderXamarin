using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace testXamarin.Packet
{
    public enum UnitTypeEnum : byte
    {
        None = 0,
        Base = 1,
        collar = 2,
    }

    public abstract class Unit
    {
        public readonly UInt32 UnitID = 0;                          //Unique ID assigned at manufacturing
        public readonly string Name = "";                           //Ble Base name string
        public UInt32 ElapsedTime = 0;                     //time in seconds since last packet
        public readonly UnitTypeEnum UnitType = UnitTypeEnum.None;
        public UInt32 TimeoutTime = 600;                    //default timeout
        public bool UnitInTimeout { get { return ElapsedTime >= TimeoutTime; } }
        public abstract List<Tuple<string, string>> GetValues();

        public Unit(UnitTypeEnum unitType, UInt32 unitID, string name)
        {
            UnitType = unitType;
            UnitID = unitID;
            Name = name;
        }
        public void ResetElapsedTime()
        {
            ElapsedTime = 0;
        }
        public bool IncTimerGetTimeout(UInt32 increment)
        {
            ElapsedTime += increment;
            if (ElapsedTime > TimeoutTime)
            {
                ElapsedTime = TimeoutTime;
                return true;
            }
            return false;
        }
    }
    public class Base : Unit
    {
        public List<UInt32> CollarIDs;                         //list of connected collars (by UintIDs)
        public Base(UInt32 baseID, string name) : base(UnitTypeEnum.Base, baseID, name)
        {
            CollarIDs = new List<uint>();
        }
        public override string ToString()
        { 
			//StringBuilder?
            string ret = "Base: " + UnitID + "\r\n";
            ret += "Elapsed = " + ElapsedTime + "seconds, connected with:\r\n";
            foreach (var collar in CollarIDs)
            {
                ret += "Collar = " + collar + "\r\n";
            }

            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("UnitType", UnitTypeEnum.Base.ToString()));
            values.Add(Tuple.Create("UnitID", UnitID.ToString()));
            values.Add(Tuple.Create("ElapsedTime", ElapsedTime.ToString()));
            for (int i = 0; i < CollarIDs.Count; i++)
            {
                values.Add(Tuple.Create("CollarID[" + i + "]", CollarIDs[i].ToString()));
            }
            return values;
        }

    }

    public class Collar : Unit
    {
        public UInt32 BaseID = 0;                          //Base UnitID to whom is connected
        public byte AssignedID = 0;                        //Local Address (starting from 1 to 126), for example first collar =1, second collar =2
		//AssignedId is not the same that the base.unitID
		public Collar(UInt32 unitID, string name) : base(UnitTypeEnum.collar, unitID, name)
        {
        }
        public override string ToString()
        {
            string ret = "Collar: " + UnitID + "\r\n";
            ret += "Elapsed = " + ElapsedTime + "seconds\r\n";
            ret += "Connected with base = " + BaseID + "\r\n";
            ret += "Assigned address = " + AssignedID + "\r\n";
            return ret;
        }
        public override List<Tuple<string, string>> GetValues()
        {
            List<Tuple<string, string>> values = new List<Tuple<string, string>>();
            values.Add(Tuple.Create("UnitType", UnitTypeEnum.collar.ToString()));
            values.Add(Tuple.Create("UnitID", UnitID.ToString()));
            values.Add(Tuple.Create("ElapsedTime", ElapsedTime.ToString()));
            values.Add(Tuple.Create("ParentBase", BaseID.ToString()));
            values.Add(Tuple.Create("Address", AssignedID.ToString()));
            return values;
        }
    }

    public class BaseCollarsTable
    {
        public const int TableLengh = 127;
        public const int TimeoutTimerResolution = 10;       //time of 1 tick in seconds
        private List<Base> BaseTable;
        private List<Collar> CollarTable;
        private Timer TimeoutTimer = new Timer();
        private byte TimeToTimeout;
        private Func<string, bool> LogInForm;

        public BaseCollarsTable(Func<string, bool> log)
        {
            LogInForm = log;
            BaseTable = new List<Base>();
            CollarTable = new List<Collar>();
            TimeoutTimer.Interval = TimeoutTimerResolution;
            TimeoutTimer.Elapsed += CheckElapsed;
            TimeoutTimer.AutoReset = true;
            TimeoutTimer.Enabled = true;
        }

        public bool AddBase(UInt32 baseID, string name)
        {
            Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
            if (baseUnit == null)
            {
                baseUnit = new Base(baseID, name);
                BaseTable.Add(baseUnit);
                Log("Added: " + baseUnit.ToString());
                return true;
            }
            return false;
        }

		//these two methods together: ref instead of out, check if assignedId not null
        public bool AddCollarGetAddress(UInt32 collarID, UInt32 baseID, string name, out byte assignedID)
        {
            Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
            if (baseUnit != null)
            {
                Collar collarUnit = CollarTable.Find(x => x.UnitID == collarID);
                if (collarUnit == null && GetNextAvailableAddress(out assignedID))
                {
                    collarUnit = new Collar(collarID, name);
                    collarUnit.AssignedID = assignedID;
                    collarUnit.BaseID = baseID;
                    baseUnit.CollarIDs.Add(collarID);
                    CollarTable.Add(collarUnit);
                    Log("Added: " + collarUnit.ToString());
                    return true;
                }
            }
            assignedID = 0;
            return false;
        }
        public bool AddCollarWithAddress(UInt32 collarID, UInt32 baseID, string name, byte assignedID)
        {
            Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
            if (baseUnit != null)
            {
                Collar collarUnit = CollarTable.Find(x => x.UnitID == collarID);
                if (collarUnit == null)
                {
                    collarUnit = new Collar(collarID, name);
                    collarUnit.AssignedID = assignedID;
                    collarUnit.BaseID = baseID;
                    baseUnit.CollarIDs.Add(collarID);
                    CollarTable.Add(collarUnit);
                    Log("Added: " + collarUnit.ToString());
                    return true;
                }
            }
            assignedID = 0;
            return false;
        }

		//FindById, FindByAddress, returning null or found
        public bool IsInDatabaseWithID(UInt32 collarID, out Collar collarUnit)
        {
            collarUnit = CollarTable.Find(x => x.UnitID == collarID);

            if (collarUnit != null)
            {
                return true;
            }
            return false;
        }
        public bool IsInDatabaseWithAddr(byte collarAddr, out Collar collarUnit)
        {
            collarUnit = CollarTable.Find(x => x.AssignedID == collarAddr);

            if (collarUnit != null)
            {
                return true;
            }
            return false;
        }
        public bool DeleteCollar(UInt32 collarID)
        {
			//return all the collar, later is used the baseId
            int collarIndex = CollarTable.FindIndex(x => x.UnitID == collarID);
            if (collarIndex >= 0)
            {
                UInt32 baseID = CollarTable[collarIndex].BaseID;
                Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
                if (baseUnit != null)
                {
                    Log("Deleted: " + baseUnit.ToString());
                    baseUnit.CollarIDs.Remove(collarID);
                }
                Log("Deleted: " + CollarTable[collarIndex].ToString());
                CollarTable.RemoveAt(collarIndex);
                return true;
            }
            return false;
        }
        public bool DeleteBase(UInt32 baseID)
        {
            Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
            if (baseUnit != null)
            {
                if (baseUnit.CollarIDs.Count != 0)
                {
                    for (int i = 0; i < baseUnit.CollarIDs.Count; i++)
                    {
                        Log("Deleted: " + baseUnit.CollarIDs[i].ToString());
                        DeleteCollar(baseUnit.CollarIDs[i]);
                    }
                }
                Log("Deleted: " + baseUnit.ToString());
                BaseTable.Remove(baseUnit);
                return true;
            }
            return false;
        }

        public bool GetNextAvailableAddress(out byte AssignedID)
        {

            for (byte i = 1; i < 126; i++)
            {
                Collar collarUnit = CollarTable.Find(x => x.AssignedID == i);
                if (collarUnit == null)
                {
                    AssignedID = i;
                    return true;
                }
            }

            AssignedID = 0;
            return false;
        }

        public bool SendDatabaseToBase(UInt32 baseID, out List<Packet> packetsOut)
        {
            Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
            List<UInt32> collarIDs = new List<uint>();
            packetsOut = new List<Packet>();
            bool success = false;
            if (baseUnit != null)
            {
                collarIDs = baseUnit.CollarIDs;
                if (collarIDs.Count != 0)
                {
                    for (int i = 0; i < collarIDs.Count; i++)
                    {
                        Collar collarUnit = CollarTable.Find(x => x.UnitID == collarIDs[i]);
                        if (collarUnit != null && collarUnit.BaseID == baseID)
                        {
							//encrypted - decrypted
                            UnlockBle unlockPacket = new UnlockBle();
                            unlockPacket.data.UnitId = collarUnit.UnitID;
                            unlockPacket.data.Hash = 0; //TODO: Generate a hash here
                            unlockPacket.data.CollarNumber = collarUnit.AssignedID;
                            packetsOut.Add(unlockPacket);   //Generate packet to send back to Ble
                            success = true;
                        }
                    }
                }
            }
            return success;
        }

        public bool ParsePacketFromBase(UInt32 baseID, Packet packet, out List<Tuple<string, string>> values)
        {
            values = new List<Tuple<string, string>>();
            values = packet.GetValues();
            byte addr = packet.GetCollar();
            if (addr == 0)
            {
                Base baseUnit = BaseTable.Find(x => x.UnitID == baseID);
                if (baseUnit != null)
                {
                    values.AddRange(baseUnit.GetValues());
                }
            }
            else
            {
                Collar collarUnit;
                if (IsInDatabaseWithAddr(packet.GetCollar(), out collarUnit))
                {
                    values.AddRange(collarUnit.GetValues());
                }
            }
            return true;
        }

        public bool ProcessPacketFromBase(UInt32 baseID, Packet packetIn, out Packet packetOut)
        {
            packetOut = null;
            byte collarAddr = packetIn.GetCollar();
            if (collarAddr == 0)
            {
                //packet from base
                BaseTable.Find(x => x.UnitID == baseID).ResetElapsedTime();     //received from base. reset age timer
            }
            else if (collarAddr < Packet.CollarNone)
            {
                //Packet from collar
                //check if is in database
                Collar collarUnit;
                if (IsInDatabaseWithAddr(collarAddr, out collarUnit))
                {
                    if (baseID != collarUnit.BaseID)
                    {
                        //TODO: Collar through anouther base... What to do?
                        Log("Collar on differend base! " + collarUnit.ToString());
                    }
                    else
                    {
                        CollarTable.Find(x => x.AssignedID == collarAddr).ResetElapsedTime();     //received from collar. reset age timer
                    }
                }
                else
                {
                    //TODO, not in database. Not sure, but for the moment query the collar for connection info
                    if (packetIn.header.Command == Header.CommandType.ConnectionInfo)
                    {
                        ConnectionInfo connectionInfo = (ConnectionInfo)packetIn;
                        string name = "Collar";//TODO: add real collar name here
                        if (AddCollarWithAddress(connectionInfo.data.UnitId, baseID, name, connectionInfo.data.CollarNumber))
                        {
                            //added to database. TODO: not sure if this is a security issue
                        }
                    }
                    else
                    {
                        Query query = new Query();
                        query.data.Command = (byte)Header.CommandType.ConnectionInfo;
                        query.data.CollarNumber = collarAddr;
                        packetOut = query;
                        return true;
                    }
                }

            }

            switch (packetIn.header.Command)
            {
                case Header.CommandType.ConnectionInfo:
                    ConnectionInfo connectionInfo = (ConnectionInfo)packetIn;
                    if (connectionInfo.data.CollarNumber == Packet.CollarNone)
                    {
                        //collar does not have an address. check if is in database
                        Collar collarUnit;
                        if (IsInDatabaseWithID(connectionInfo.data.UnitId, out collarUnit))
                        {
                            if (baseID != collarUnit.BaseID)
                            {
                                //Collar packet came from other base
                                // TODO: Ignore or re-assign????? for the moment, ignore
                                Log("Collar on differend base! " + collarUnit.ToString());
                            }
                            else
                            {
                                UnlockBle unlockPacket = new UnlockBle();
                                unlockPacket.data.UnitId = connectionInfo.data.UnitId;
                                unlockPacket.data.Hash = 0; //TODO: Generate a hash here
                                unlockPacket.data.CollarNumber = collarUnit.AssignedID;
                                packetOut = unlockPacket;   //Generate packet to send back to Ble
                                return true;
                            }
                        }
                        else
                        {
                            /*
                            //TODO: Not in database. DO we assign an address here? For the moment, yes
                            byte assignedID = 0;
                            string name = "Collar";     //TODO: add real collar name here
                            if (AddCollarGetAddress(connectionInfo.data.UnitId, baseID, name,out assignedID))
                            {
                                UnlockBle unlockPacket = new UnlockBle();
                                unlockPacket.data.UnitId = connectionInfo.data.UnitId;
                                unlockPacket.data.Hash = 0; //TODO: Generate a hash here
                                unlockPacket.data.CollarNumber = assignedID;
                                packetOut = unlockPacket;   //Generate packet to send back to Ble
                                return true;
                            }*/
                        }
                    }
                    else
                    {

                    }
                    break;
                case Header.CommandType.UnlockBle:
                    break;
                default:
                    break;
            }
            return false;
        }

        public bool CreateEchoPacket(string echo, out Packet packetOut)
        {
            packetOut = new Loopback();
            if (echo.Length <= 15)
            {
                ((Loopback)packetOut).data.Echo = Encoding.UTF8.GetBytes(echo);
                return true;
            }
            return false;
        }
        public bool ParseEchoPacket(Packet packetIn, out string echo)
        {
            echo = "";
            if (packetIn != null && packetIn.header.Command == Header.CommandType.Loopback)
            {
                echo = Encoding.UTF8.GetString(((Loopback)packetIn).data.Echo);
                return true;
            }
            return false;
        }

        private void CheckElapsed(object sender, ElapsedEventArgs e)
        {
            bool TimedOut = false;
            foreach (var baseUnit in BaseTable)
            {
                if (baseUnit.IncTimerGetTimeout(TimeoutTimerResolution))
                {
                    //DeleteBase(baseUnit.UnitID);      //TODO: generate event to server
                    TimedOut |= true;
                }
            }
            foreach (var collarUnit in CollarTable)
            {
                if (collarUnit.IncTimerGetTimeout(TimeoutTimerResolution))
                {
                    //DeleteCollar(collarUnit.UnitID);    //TODO: generate event to server
                    TimedOut |= true;
                }
            }
        }
        private void Log(string message)
        {
            LogInForm(message + "\r\n");
        }

    }
}

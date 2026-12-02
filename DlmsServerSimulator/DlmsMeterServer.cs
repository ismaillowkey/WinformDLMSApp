using System;
using System.Collections.Generic;
using System.Text;
using Gurux.DLMS;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects;

namespace DlmsServerSimulator
{
    /// <summary>
    /// Simulasi DLMS/COSEM Meter Server menggunakan TCP/IP Wrapper (Logical Name Referencing).
    /// </summary>
    public class DlmsMeterServer : GXDLMSServer
    {
        public event Action<string> OnLog;

        public int ConfiguredServerAddress { get; set; } = 1;
        public string LlsPassword { get; set; } = "12345678";

        public GXDLMSData SerialNumberObj { get; private set; }
        public GXDLMSClock ClockObj { get; private set; }
        public GXDLMSRegister ActiveEnergyObj { get; private set; }
        public GXDLMSRegister VoltageL1Obj { get; private set; }
        public GXDLMSRegister CurrentL1Obj { get; private set; }
        public GXDLMSRegister ActivePowerObj { get; private set; }

        public DlmsMeterServer()
            : this(InterfaceType.WRAPPER)
        {
        }

        public DlmsMeterServer(InterfaceType interfaceType)
            : base(true, interfaceType)
        {
            InitializeObjects();
        }

        private void InitializeObjects()
        {
            // 1. Serial Number (Class 1 - Data)
            SerialNumberObj = new GXDLMSData("0.0.96.1.0.255");
            SerialNumberObj.Description = "Meter Serial Number";
            SerialNumberObj.Value = "SIM-METER-001";
            Items.Add(SerialNumberObj);

            // 2. Clock (Class 8 - Clock)
            ClockObj = new GXDLMSClock("0.0.1.0.0.255");
            ClockObj.Description = "Meter Clock";
            ClockObj.Time = DateTime.Now;
            Items.Add(ClockObj);

            // 3. Total Active Energy Import +A (Class 3 - Register)
            ActiveEnergyObj = new GXDLMSRegister("1.0.1.8.0.255");
            ActiveEnergyObj.Description = "Active Energy Import (+A)";
            ActiveEnergyObj.Scaler = 1;
            ActiveEnergyObj.Unit = Unit.ActiveEnergy;
            ActiveEnergyObj.Value = 12500.0;
            Items.Add(ActiveEnergyObj);

            // 4. Voltage L1 (Class 3 - Register), raw 2205 * 0.1 = 220.5 V
            VoltageL1Obj = new GXDLMSRegister("1.0.32.7.0.255");
            VoltageL1Obj.Description = "Voltage L1";
            VoltageL1Obj.Scaler = 0.1;
            VoltageL1Obj.Unit = Unit.Voltage;
            VoltageL1Obj.Value = 2205;
            Items.Add(VoltageL1Obj);

            // 5. Current L1 (Class 3 - Register), raw 1520 * 0.01 = 15.20 A
            CurrentL1Obj = new GXDLMSRegister("1.0.31.7.0.255");
            CurrentL1Obj.Description = "Current L1";
            CurrentL1Obj.Scaler = 0.01;
            CurrentL1Obj.Unit = Unit.Current;
            CurrentL1Obj.Value = 1520;
            Items.Add(CurrentL1Obj);

            // 6. Active Power +A (Class 3 - Register), raw 3350 * 1 = 3350 W
            ActivePowerObj = new GXDLMSRegister("1.0.1.7.0.255");
            ActivePowerObj.Description = "Active Power (+A)";
            ActivePowerObj.Scaler = 1;
            ActivePowerObj.Unit = Unit.ActivePower;
            ActivePowerObj.Value = 3350;
            Items.Add(ActivePowerObj);

            // Inisialisasi Association Logical Name dan objek internal server
            Initialize();
        }

        private void Log(string message)
        {
            if (OnLog != null)
            {
                OnLog(message);
            }
        }

        protected override GXDLMSObject FindObject(ObjectType objectType, int sn, string ln)
        {
            return Items.FindByLN(objectType, ln);
        }

        protected override bool IsTarget(int serverAddress, int clientAddress)
        {
            // Terima koneksi jika serverAddress cocok dengan konfigurasi server
            if (serverAddress == ConfiguredServerAddress)
            {
                return true;
            }

            return false;
        }

        protected override AccessMode GetAttributeAccess(ValueEventArgs arg)
        {
            // Izinkan baca untuk semua atribut, dan tulis untuk objek Register/Data tertentu bila perlu
            if (arg.Index == 1)
            {
                return AccessMode.Read;
            }

            return AccessMode.ReadWrite;
        }

        protected override AccessMode3 GetAttributeAccess3(ValueEventArgs arg)
        {
            if (arg.Index == 1)
            {
                return AccessMode3.Read;
            }

            return AccessMode3.Read | AccessMode3.Write;
        }

        protected override MethodAccessMode GetMethodAccess(ValueEventArgs arg)
        {
            return MethodAccessMode.Access;
        }

        protected override MethodAccessMode3 GetMethodAccess3(ValueEventArgs arg)
        {
            return MethodAccessMode3.Access;
        }

        protected override SourceDiagnostic ValidateAuthentication(Authentication authentication, byte[] password)
        {
            if (authentication == Authentication.None)
            {
                Log("[AUTH] Client masuk dengan Authentication.None -> Diterima");
                return SourceDiagnostic.None;
            }

            if (authentication == Authentication.Low)
            {
                string incomingPassword = string.Empty;
                if (password != null)
                {
                    incomingPassword = Encoding.ASCII.GetString(password);
                }

                if (incomingPassword == LlsPassword)
                {
                    Log("[AUTH] Client masuk dengan Authentication.Low (LLS) -> Password cocok");
                    return SourceDiagnostic.None;
                }

                Log("[AUTH] Client ditolak: Password LLS salah");
                return SourceDiagnostic.AuthenticationFailure;
            }

            Log("[AUTH] Tipe autentikasi tidak didukung: " + authentication.ToString());
            return SourceDiagnostic.AuthenticationFailure;
        }

        protected override void Connected(GXDLMSConnectionEventArgs connectionInfo)
        {
            Log("[CONN] Client terhubung (ServerAddr=" + ConfiguredServerAddress + ")");
        }

        protected override void InvalidConnection(GXDLMSConnectionEventArgs connectionInfo)
        {
            Log("[CONN] Koneksi ditolak (ServerAddr=" + ConfiguredServerAddress + ")");
        }

        protected override void Disconnected(GXDLMSConnectionEventArgs connectionInfo)
        {
            Log("[CONN] Client terputus.");
        }

        protected override void PreRead(ValueEventArgs[] args)
        {
            foreach (ValueEventArgs arg in args)
            {
                // Selalu sinkronkan waktu meter dengan waktu sistem saat Clock dibaca
                if (arg.Target == ClockObj && arg.Index == 2)
                {
                    ClockObj.Time = DateTime.Now;
                }

                Log("[READ] OBIS=" + arg.Target.LogicalName + " (" + arg.Target.ObjectType + "), Attr=" + arg.Index);
            }
        }

        protected override void PostRead(ValueEventArgs[] args)
        {
        }

        protected override void PreWrite(ValueEventArgs[] args)
        {
            foreach (ValueEventArgs arg in args)
            {
                Log("[WRITE] OBIS=" + arg.Target.LogicalName + ", Attr=" + arg.Index + ", Value=" + arg.Value);
            }
        }

        protected override void PostWrite(ValueEventArgs[] args)
        {
        }

        protected override void PreAction(ValueEventArgs[] args)
        {
            foreach (ValueEventArgs arg in args)
            {
                Log("[ACTION] OBIS=" + arg.Target.LogicalName + ", Method=" + arg.Index);
            }
        }

        protected override void PostAction(ValueEventArgs[] args)
        {
        }

        [Obsolete]
        public override void PreGet(ValueEventArgs[] args)
        {
        }

        [Obsolete]
        public override void PostGet(ValueEventArgs[] args)
        {
        }

        protected override void Execute(List<KeyValuePair<GXDLMSObject, int>> actions)
        {
        }
    }
}

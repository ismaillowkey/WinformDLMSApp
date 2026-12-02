using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms;
using Gurux.Common;
using Gurux.DLMS;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects;
using Gurux.Net;
using Gurux.Serial;

namespace DlmsServerSimulator
{
    public partial class ServerForm : Form
    {
        private DlmsMeterServer _dlmsServer;
        private IGXMedia _media;
        private bool _isRunning;
        private bool _isRefreshingGrid;
        private readonly Dictionary<string, GXDLMSConnectionEventArgs> _connections = new Dictionary<string, GXDLMSConnectionEventArgs>();
        private readonly Random _random = new Random();

        public ServerForm()
        {
            InitializeComponent();
            InitializeConnectionControls();
            InitializeServerInstance(InterfaceType.WRAPPER);
            SetupGridColumns();
            RefreshObjectGrid();
            SyncSelectedRowToEditor();
        }

        private void InitializeConnectionControls()
        {
            cmbMedia.Items.Add("Ethernet");
            cmbMedia.Items.Add("Serial");
            cmbMedia.SelectedIndex = 0;

            int[] baudRates = new int[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 };
            foreach (int baud in baudRates)
            {
                cmbBaudRate.Items.Add(baud);
            }
            cmbBaudRate.SelectedItem = 9600;

            string[] dataBitPresets = new string[] { "8N1", "8N2", "8E1", "8O1", "7E1", "7O1" };
            foreach (string preset in dataBitPresets)
            {
                cmbDataBits.Items.Add(preset);
            }
            cmbDataBits.SelectedItem = "8N1";

            RefreshComPorts();
            UpdateMediaVisibility();
        }

        private void RefreshComPorts()
        {
            string previousPort = null;
            if (cmbComPort.SelectedItem != null)
            {
                previousPort = cmbComPort.SelectedItem.ToString();
            }

            cmbComPort.Items.Clear();
            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports, StringComparer.OrdinalIgnoreCase);
            foreach (string port in ports)
            {
                cmbComPort.Items.Add(port);
            }

            if (cmbComPort.Items.Count > 0)
            {
                if (!string.IsNullOrEmpty(previousPort) && cmbComPort.Items.Contains(previousPort))
                {
                    cmbComPort.SelectedItem = previousPort;
                }
                else
                {
                    cmbComPort.SelectedIndex = 0;
                }
            }
        }

        private void UpdateMediaVisibility()
        {
            bool isSerial = IsSerialSelected();

            lblPort.Visible = !isSerial;
            numPort.Visible = !isSerial;

            lblComPort.Visible = isSerial;
            cmbComPort.Visible = isSerial;
            btnRefreshCom.Visible = isSerial;
            lblBaudRate.Visible = isSerial;
            cmbBaudRate.Visible = isSerial;
            lblDataBits.Visible = isSerial;
            cmbDataBits.Visible = isSerial;
        }

        private bool IsSerialSelected()
        {
            if (cmbMedia.SelectedItem != null && cmbMedia.SelectedItem.ToString() == "Serial")
            {
                return true;
            }
            return false;
        }

        private void cmbMedia_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMediaVisibility();
        }

        private void btnRefreshCom_Click(object sender, EventArgs e)
        {
            RefreshComPorts();
        }

        private void InitializeServerInstance(InterfaceType interfaceType)
        {
            if (_dlmsServer != null)
            {
                _dlmsServer.OnLog -= AppendLogSafe;
            }
            _dlmsServer = new DlmsMeterServer(interfaceType);
            _dlmsServer.OnLog += AppendLogSafe;
        }

        private void SetupGridColumns()
        {
            dgvObjects.Columns.Clear();
            dgvObjects.Columns.Add("Obis", "OBIS Code");
            dgvObjects.Columns.Add("ClassId", "Class ID");
            dgvObjects.Columns.Add("Description", "Deskripsi");
            dgvObjects.Columns.Add("RawValue", "Raw Value");
            dgvObjects.Columns.Add("Scaler", "Scaler");
            dgvObjects.Columns.Add("Unit", "Unit");
            dgvObjects.Columns.Add("ScaledValue", "Nilai Terbaca");
        }

        private void RefreshObjectGrid()
        {
            int selectedIndex = -1;
            if (dgvObjects.SelectedRows.Count > 0)
            {
                selectedIndex = dgvObjects.SelectedRows[0].Index;
            }

            _isRefreshingGrid = true;
            try
            {
                dgvObjects.Rows.Clear();

                string clockStr = "-";
                if (_dlmsServer.ClockObj.Time != null && _dlmsServer.ClockObj.Time.Value.Year > 1)
                {
                    clockStr = _dlmsServer.ClockObj.Time.Value.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                }

                AddObjectRow(_dlmsServer.SerialNumberObj, _dlmsServer.SerialNumberObj.Value, "-", "-", Convert.ToString(_dlmsServer.SerialNumberObj.Value));
                AddObjectRow(_dlmsServer.ClockObj, clockStr, "-", "-", clockStr);
                AddRegisterRow(_dlmsServer.ActiveEnergyObj);
                AddRegisterRow(_dlmsServer.VoltageL1Obj);
                AddRegisterRow(_dlmsServer.CurrentL1Obj);
                AddRegisterRow(_dlmsServer.ActivePowerObj);

                if (selectedIndex >= 0 && selectedIndex < dgvObjects.Rows.Count)
                {
                    dgvObjects.ClearSelection();
                    dgvObjects.Rows[selectedIndex].Selected = true;
                    dgvObjects.CurrentCell = dgvObjects.Rows[selectedIndex].Cells[0];
                }
            }
            finally
            {
                _isRefreshingGrid = false;
            }
        }

        private void AddObjectRow(GXDLMSObject obj, object rawVal, string scaler, string unit, string scaledVal)
        {
            int idx = dgvObjects.Rows.Add(
                obj.LogicalName,
                ((int)obj.ObjectType).ToString() + " (" + obj.ObjectType.ToString() + ")",
                obj.Description,
                Convert.ToString(rawVal),
                scaler,
                unit,
                scaledVal);
            dgvObjects.Rows[idx].Tag = obj;
        }

        private void AddRegisterRow(GXDLMSRegister reg)
        {
            double rawNumeric = Convert.ToDouble(reg.Value);
            double scaled = rawNumeric * reg.Scaler;
            string unitText = reg.Unit.ToString();

            AddObjectRow(
                reg,
                reg.Value,
                reg.Scaler.ToString(),
                unitText,
                scaled.ToString("0.###") + " " + unitText);
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!_isRunning)
            {
                StartServer();
            }
            else
            {
                StopServer();
            }
        }

        private void StartServer()
        {
            try
            {
                bool isSerial = IsSerialSelected();
                InterfaceType protocolType = InterfaceType.WRAPPER;
                if (isSerial)
                {
                    if (cmbComPort.SelectedItem == null)
                    {
                        MessageBox.Show("Tidak ada port COM yang tersedia atau dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    protocolType = InterfaceType.HDLC;
                }

                InitializeServerInstance(protocolType);
                _dlmsServer.ConfiguredServerAddress = (int)numServerAddr.Value;
                _dlmsServer.LlsPassword = txtLlsPass.Text;
                RefreshObjectGrid();

                string statusLabel;
                if (isSerial)
                {
                    string comPort = cmbComPort.SelectedItem.ToString();
                    int baudRate = Convert.ToInt32(cmbBaudRate.SelectedItem);
                    string dataBitPreset = cmbDataBits.SelectedItem.ToString();

                    int dataBits;
                    Parity parity;
                    StopBits stopBits;
                    ParseSerialFraming(dataBitPreset, out dataBits, out parity, out stopBits);

                    GXSerial serialMedia = new GXSerial(comPort);
                    serialMedia.BaudRate = baudRate;
                    serialMedia.DataBits = dataBits;
                    serialMedia.Parity = parity;
                    serialMedia.StopBits = stopBits;
                    serialMedia.OnReceived += Media_OnReceived;
                    serialMedia.Open();
                    _media = serialMedia;

                    statusLabel = "RUNNING (" + comPort + ")";
                    AppendLogSafe("[SERVER] Listening pada Serial " + comPort + " (" + baudRate + ", " + dataBitPreset + ", HDLC, ServerAddr=" + _dlmsServer.ConfiguredServerAddress + ")");
                }
                else
                {
                    int port = (int)numPort.Value;
                    GXNet netMedia = new GXNet(NetworkType.Tcp, port);
                    netMedia.Server = true;
                    netMedia.OnReceived += Media_OnReceived;
                    netMedia.OnClientConnected += Media_OnClientConnected;
                    netMedia.OnClientDisconnected += Media_OnClientDisconnected;
                    netMedia.Open();
                    _media = netMedia;

                    statusLabel = "RUNNING (:" + port + ")";
                    AppendLogSafe("[SERVER] Listening pada TCP port " + port + " (WRAPPER, ServerAddr=" + _dlmsServer.ConfiguredServerAddress + ")");
                }

                _isRunning = true;
                btnStartStop.Text = "Stop Server";
                lblStatus.Text = statusLabel;
                lblStatus.ForeColor = Color.DarkGreen;

                cmbMedia.Enabled = false;
                numPort.Enabled = false;
                cmbComPort.Enabled = false;
                btnRefreshCom.Enabled = false;
                cmbBaudRate.Enabled = false;
                cmbDataBits.Enabled = false;
                numServerAddr.Enabled = false;
                txtLlsPass.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menjalankan server: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StopServer();
            }
        }

        private static void ParseSerialFraming(string preset, out int dataBits, out Parity parity, out StopBits stopBits)
        {
            dataBits = 8;
            if (preset.StartsWith("7"))
            {
                dataBits = 7;
            }

            char parityChar = preset[1];
            if (parityChar == 'E')
            {
                parity = Parity.Even;
            }
            else if (parityChar == 'O')
            {
                parity = Parity.Odd;
            }
            else
            {
                parity = Parity.None;
            }

            if (preset.EndsWith("2"))
            {
                stopBits = StopBits.Two;
            }
            else
            {
                stopBits = StopBits.One;
            }
        }

        private void StopServer()
        {
            try
            {
                if (_media != null)
                {
                    _media.OnReceived -= Media_OnReceived;
                    if (_media is GXNet netMedia)
                    {
                        netMedia.OnClientConnected -= Media_OnClientConnected;
                        netMedia.OnClientDisconnected -= Media_OnClientDisconnected;
                    }
                    _media.Close();
                    if (_media is IDisposable disposableMedia)
                    {
                        disposableMedia.Dispose();
                    }
                    _media = null;
                }

                _connections.Clear();
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] Saat stop server: " + ex.Message);
            }

            _isRunning = false;
            btnStartStop.Text = "Start Server";
            lblStatus.Text = "STOPPED";
            lblStatus.ForeColor = Color.DarkRed;

            cmbMedia.Enabled = true;
            numPort.Enabled = true;
            cmbComPort.Enabled = true;
            btnRefreshCom.Enabled = true;
            cmbBaudRate.Enabled = true;
            cmbDataBits.Enabled = true;
            numServerAddr.Enabled = true;
            txtLlsPass.Enabled = true;

            AppendLogSafe("[SERVER] Dihentikan.");
        }

        private void Media_OnClientConnected(object sender, ConnectionEventArgs e)
        {
            string clientKey = e.Info;
            lock (_connections)
            {
                if (!_connections.ContainsKey(clientKey))
                {
                    _connections[clientKey] = new GXDLMSConnectionEventArgs();
                }
            }
            AppendLogSafe("[TCP] Client TCP terhubung: " + clientKey);
        }

        private void Media_OnClientDisconnected(object sender, ConnectionEventArgs e)
        {
            string clientKey = e.Info;
            lock (_connections)
            {
                if (_connections.ContainsKey(clientKey))
                {
                    _connections.Remove(clientKey);
                }
            }
            AppendLogSafe("[TCP] Client TCP terputus: " + clientKey);
        }

        private void Media_OnReceived(object sender, ReceiveEventArgs e)
        {
            try
            {
                byte[] data = e.Data as byte[];
                if (data == null || data.Length == 0)
                {
                    return;
                }

                string senderKey = e.SenderInfo;
                if (string.IsNullOrEmpty(senderKey))
                {
                    senderKey = "SERIAL";
                }

                AppendLogSafe("[RX] (" + senderKey + ") " + GXCommon.ToHex(data, true));

                GXDLMSConnectionEventArgs connInfo;
                lock (_connections)
                {
                    if (!_connections.TryGetValue(senderKey, out connInfo))
                    {
                        connInfo = new GXDLMSConnectionEventArgs();
                        _connections[senderKey] = connInfo;
                    }
                }

                byte[] reply;
                lock (_dlmsServer)
                {
                    reply = _dlmsServer.HandleRequest(data, connInfo);
                }
                if (reply != null && reply.Length > 0)
                {
                    AppendLogSafe("[TX] (" + senderKey + ") " + GXCommon.ToHex(reply, true));
                    _media.Send(reply, e.SenderInfo);
                }
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] HandleRequest: " + ex.Message);
            }
        }

        private void dgvObjects_SelectionChanged(object sender, EventArgs e)
        {
            if (_isRefreshingGrid)
            {
                return;
            }

            SyncSelectedRowToEditor();
        }

        private void SyncSelectedRowToEditor()
        {
            DataGridViewRow targetRow = null;
            if (dgvObjects.SelectedRows.Count > 0)
            {
                targetRow = dgvObjects.SelectedRows[0];
            }
            else if (dgvObjects.Rows.Count > 0)
            {
                targetRow = dgvObjects.Rows[0];
            }

            if (targetRow == null)
            {
                return;
            }

            object rawCell = targetRow.Cells["RawValue"].Value;
            if (rawCell != null)
            {
                txtEditValue.Text = rawCell.ToString();
            }
        }

        private void btnApplyValue_Click(object sender, EventArgs e)
        {
            if (dgvObjects.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris objek terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            GXDLMSObject selectedObj = dgvObjects.SelectedRows[0].Tag as GXDLMSObject;
            if (selectedObj == null)
            {
                return;
            }

            try
            {
                if (selectedObj == _dlmsServer.SerialNumberObj)
                {
                    lock (_dlmsServer)
                    {
                        _dlmsServer.SerialNumberObj.Value = txtEditValue.Text;
                    }
                }
                else if (selectedObj is GXDLMSRegister reg)
                {
                    double parsedVal;
                    bool parsedOk = double.TryParse(txtEditValue.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out parsedVal);
                    if (!parsedOk)
                    {
                        parsedOk = double.TryParse(txtEditValue.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedVal);
                    }
                    if (!parsedOk)
                    {
                        MessageBox.Show("Nilai harus berupa angka untuk objek Register.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    lock (_dlmsServer)
                    {
                        reg.Value = parsedVal;
                    }
                }
                else
                {
                    MessageBox.Show("Objek Clock otomatis mengikuti waktu sistem.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                RefreshObjectGrid();
                AppendLogSafe("[SIM] Nilai " + selectedObj.LogicalName + " diubah menjadi " + txtEditValue.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah nilai: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkAutoSimulate_CheckedChanged(object sender, EventArgs e)
        {
            tmrSimulate.Enabled = chkAutoSimulate.Checked;
        }

        private void tmrSimulate_Tick(object sender, EventArgs e)
        {
            // Tambah energi aktif +A secara bertahap dan buat fluktuasi kecil pada tegangan/arus
            lock (_dlmsServer)
            {
                _dlmsServer.ClockObj.Time = DateTime.Now;

                double energy = Convert.ToDouble(_dlmsServer.ActiveEnergyObj.Value);
                energy += 1.0;
                _dlmsServer.ActiveEnergyObj.Value = energy;

                int voltageRaw = 2195 + _random.Next(0, 25); // 219.5V - 221.9V
                _dlmsServer.VoltageL1Obj.Value = voltageRaw;

                int currentRaw = 1480 + _random.Next(0, 80); // 14.80A - 15.59A
                _dlmsServer.CurrentL1Obj.Value = currentRaw;

                double powerW = (voltageRaw * 0.1) * (currentRaw * 0.01);
                _dlmsServer.ActivePowerObj.Value = Math.Round(powerW, 0);
            }

            RefreshObjectGrid();
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void AppendLogSafe(string message)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(AppendLogSafe), message);
                return;
            }

            string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + message + Environment.NewLine;
            txtLog.AppendText(line);
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrSimulate.Stop();
            StopServer();
        }
    }
}

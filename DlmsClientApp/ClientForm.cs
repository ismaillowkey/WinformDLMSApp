using System;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gurux.Common;
using Gurux.DLMS;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Secure;
using Gurux.Net;
using Gurux.Serial;

namespace DlmsClientApp
{
    public partial class ClientForm : Form
    {
        private GXDLMSSecureClient _client;
        private IGXMedia _media;
        private bool _isConnected;
        private readonly GXDLMSObjectCollection _objects = new GXDLMSObjectCollection();

        public ClientForm()
        {
            InitializeComponent();
            InitializeDropdowns();
            SetupGridColumns();
            UpdateActionButtons();
        }

        private void InitializeDropdowns()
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

            cmbAuth.Items.Add(Authentication.None);
            cmbAuth.Items.Add(Authentication.Low);
            cmbAuth.SelectedIndex = 0;

            cmbObjType.Items.Add(ObjectType.Data);
            cmbObjType.Items.Add(ObjectType.Register);
            cmbObjType.Items.Add(ObjectType.Clock);
            cmbObjType.SelectedIndex = 1;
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

            lblHost.Visible = !isSerial;
            txtHost.Visible = !isSerial;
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

        private void SetupGridColumns()
        {
            dgvObjects.Columns.Clear();
            dgvObjects.Columns.Add("Obis", "OBIS Code");
            dgvObjects.Columns.Add("ObjectType", "Object Type");
            dgvObjects.Columns.Add("Description", "Deskripsi");
            dgvObjects.Columns.Add("Value", "Nilai");
            dgvObjects.Columns.Add("Unit", "Scaler / Unit");
        }

        private void cmbAuth_SelectedIndexChanged(object sender, EventArgs e)
        {
            Authentication selectedAuth = (Authentication)cmbAuth.SelectedItem;
            if (selectedAuth == Authentication.None)
            {
                txtPassword.Enabled = false;
            }
            else
            {
                txtPassword.Enabled = true;
            }
        }

        private void UpdateActionButtons()
        {
            btnGetAssociation.Enabled = _isConnected;
            btnReadSelected.Enabled = _isConnected;
            btnReadAll.Enabled = _isConnected;
            btnReadManual.Enabled = _isConnected;
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!_isConnected)
            {
                await ConnectAsync();
            }
            else
            {
                await DisconnectAsync();
            }
        }

        private async System.Threading.Tasks.Task ConnectAsync()
        {
            bool isSerial = IsSerialSelected();
            if (isSerial && cmbComPort.SelectedItem == null)
            {
                MessageBox.Show("Tidak ada port COM yang tersedia atau dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            try
            {
                string host = txtHost.Text.Trim();
                int port = (int)numPort.Value;
                string comPort = string.Empty;
                int baudRate = 9600;
                string dataBitPreset = "8N1";
                if (isSerial)
                {
                    comPort = cmbComPort.SelectedItem.ToString();
                    baudRate = Convert.ToInt32(cmbBaudRate.SelectedItem);
                    dataBitPreset = cmbDataBits.SelectedItem.ToString();
                }

                int clientAddr = (int)numClientAddr.Value;
                int serverAddr = (int)numServerAddr.Value;
                Authentication auth = (Authentication)cmbAuth.SelectedItem;
                byte[] passwordBytes = null;
                if (auth == Authentication.Low)
                {
                    passwordBytes = Encoding.ASCII.GetBytes(txtPassword.Text);
                }

                await System.Threading.Tasks.Task.Run(() =>
                {
                    InterfaceType protocolType = InterfaceType.WRAPPER;
                    if (isSerial)
                    {
                        protocolType = InterfaceType.HDLC;
                    }

                    _client = new GXDLMSSecureClient(true, clientAddr, serverAddr, auth, null, protocolType);
                    if (passwordBytes != null)
                    {
                        _client.Password = passwordBytes;
                    }

                    if (isSerial)
                    {
                        int dataBits;
                        Parity parity;
                        StopBits stopBits;
                        ParseSerialFraming(dataBitPreset, out dataBits, out parity, out stopBits);

                        GXSerial serialMedia = new GXSerial(comPort);
                        serialMedia.BaudRate = baudRate;
                        serialMedia.DataBits = dataBits;
                        serialMedia.Parity = parity;
                        serialMedia.StopBits = stopBits;
                        serialMedia.Open();
                        _media = serialMedia;

                        AppendLogSafe("[SERIAL] Terhubung ke " + comPort + " (" + baudRate + ", " + dataBitPreset + ")");

                        // Handshake HDLC SNRM -> UA sebelum AARQ
                        byte[] snrmReq = _client.SNRMRequest();
                        if (snrmReq != null && snrmReq.Length > 0)
                        {
                            GXReplyData snrmReply = new GXReplyData();
                            ReadDLMSPacket(snrmReq, snrmReply);
                            _client.ParseUAResponse(snrmReply.Data);
                            AppendLogSafe("[DLMS] UA diterima -> HDLC link aktif.");
                        }
                    }
                    else
                    {
                        GXNet netMedia = new GXNet(NetworkType.Tcp, host, port);
                        netMedia.Open();
                        _media = netMedia;

                        AppendLogSafe("[TCP] Terhubung ke " + host + ":" + port);
                    }

                    // Kirim AARQ (Association Request)
                    GXReplyData reply = new GXReplyData();
                    byte[][] aarqRequests = _client.AARQRequest();
                    ReadDataBlock(aarqRequests, reply);
                    _client.ParseAAREResponse(reply.Data);
                    AppendLogSafe("[DLMS] AARE diterima -> Asosiasi berhasil dibuka.");
                });

                _isConnected = true;
                btnConnect.Text = "Disconnect";
                lblStatus.Text = "CONNECTED";
                lblStatus.ForeColor = Color.DarkGreen;

                cmbMedia.Enabled = false;
                txtHost.Enabled = false;
                numPort.Enabled = false;
                cmbComPort.Enabled = false;
                btnRefreshCom.Enabled = false;
                cmbBaudRate.Enabled = false;
                cmbDataBits.Enabled = false;
                numClientAddr.Enabled = false;
                numServerAddr.Enabled = false;
                cmbAuth.Enabled = false;
                txtPassword.Enabled = false;
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] Connect gagal: " + ex.Message);
                MessageBox.Show("Gagal terhubung ke server DLMS: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupMedia();
            }
            finally
            {
                btnConnect.Enabled = true;
                UpdateActionButtons();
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

        private async System.Threading.Tasks.Task DisconnectAsync()
        {
            btnConnect.Enabled = false;
            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    if (_client != null && _media != null && _media.IsOpen)
                    {
                        GXReplyData reply = new GXReplyData();

                        // Tutup asosiasi DLMS (RLRQ/RLRE) terlebih dahulu untuk TCP/IP Wrapper
                        byte[][] releaseReqs = _client.ReleaseRequest();
                        if (releaseReqs != null && releaseReqs.Length > 0)
                        {
                            ReadDataBlock(releaseReqs, reply);
                        }

                        byte[] discReq = _client.DisconnectRequest();
                        if (discReq != null && discReq.Length > 0)
                        {
                            reply.Clear();
                            ReadDLMSPacket(discReq, reply);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                AppendLogSafe("[WARN] Disconnect: " + ex.Message);
            }
            finally
            {
                CleanupMedia();
                _isConnected = false;
                btnConnect.Text = "Connect";
                lblStatus.Text = "DISCONNECTED";
                lblStatus.ForeColor = Color.DarkRed;

                cmbMedia.Enabled = true;
                txtHost.Enabled = true;
                numPort.Enabled = true;
                cmbComPort.Enabled = true;
                btnRefreshCom.Enabled = true;
                cmbBaudRate.Enabled = true;
                cmbDataBits.Enabled = true;
                numClientAddr.Enabled = true;
                numServerAddr.Enabled = true;
                cmbAuth.Enabled = true;
                cmbAuth_SelectedIndexChanged(null, EventArgs.Empty);

                btnConnect.Enabled = true;
                UpdateActionButtons();
                AppendLogSafe("[DLMS] Koneksi ditutup.");
            }
        }

        private void CleanupMedia()
        {
            if (_media != null)
            {
                try
                {
                    if (_media.IsOpen)
                    {
                        _media.Close();
                    }
                    if (_media is IDisposable disposableMedia)
                    {
                        disposableMedia.Dispose();
                    }
                }
                catch
                {
                }
                _media = null;
            }
            _client = null;
        }

        private async void btnGetAssociation_Click(object sender, EventArgs e)
        {
            SetBusyState(true);
            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    GXReplyData reply = new GXReplyData();
                    byte[][] requests = _client.GetObjectsRequest();
                    ReadDataBlock(requests, reply);
                    GXDLMSObjectCollection parsed = _client.ParseObjects(reply.Data, true);

                    _objects.Clear();
                    foreach (GXDLMSObject obj in parsed)
                    {
                        _objects.Add(obj);
                    }
                });

                RefreshGrid();
                AppendLogSafe("[DLMS] Association View selesai: ditemukan " + _objects.Count + " objek.");
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] Get Association gagal: " + ex.Message);
                MessageBox.Show("Gagal mengambil Association View: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private async void btnReadSelected_Click(object sender, EventArgs e)
        {
            if (dgvObjects.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih objek dari tabel terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            GXDLMSObject selectedObj = dgvObjects.SelectedRows[0].Tag as GXDLMSObject;
            if (selectedObj == null)
            {
                return;
            }

            SetBusyState(true);
            try
            {
                await System.Threading.Tasks.Task.Run(() => ReadSingleObject(selectedObj));
                RefreshGrid();
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] ReadSelected gagal: " + ex.Message);
                MessageBox.Show("Gagal membaca objek: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private async void btnReadAll_Click(object sender, EventArgs e)
        {
            if (_objects.Count == 0)
            {
                MessageBox.Show("Daftar objek kosong. Klik 'Get Association View' terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusyState(true);
            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    foreach (GXDLMSObject obj in _objects)
                    {
                        if (obj is GXDLMSData || obj is GXDLMSRegister || obj is GXDLMSClock)
                        {
                            ReadSingleObject(obj);
                        }
                    }
                });

                RefreshGrid();
                AppendLogSafe("[DLMS] Pembacaan seluruh objek selesai.");
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] ReadAll gagal: " + ex.Message);
                MessageBox.Show("Gagal membaca semua objek: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private async void btnReadManual_Click(object sender, EventArgs e)
        {
            string obis = txtManualObis.Text.Trim();
            if (string.IsNullOrEmpty(obis))
            {
                MessageBox.Show("Masukkan OBIS Code terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ObjectType objType = (ObjectType)cmbObjType.SelectedItem;
            int attrIndex = (int)numAttr.Value;

            SetBusyState(true);
            try
            {
                string resultText = await System.Threading.Tasks.Task.Run(() =>
                {
                    GXDLMSObject targetObj = CreateObjectByType(objType, obis);
                    if (targetObj is GXDLMSRegister && attrIndex == 2)
                    {
                        // Baca Attribute 3 (Scaler & Unit) terlebih dahulu agar nilai terhitung akurat
                        ReadAttribute(targetObj, 3);
                    }

                    ReadAttribute(targetObj, attrIndex);
                    return FormatAttributeResult(targetObj, attrIndex);
                });

                AppendLogSafe("[RESULT] OBIS=" + obis + " Attr=" + attrIndex + " -> " + resultText);
                MessageBox.Show("OBIS: " + obis + "\nNilai: " + resultText, "Hasil Baca DLMS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendLogSafe("[ERROR] Manual Read gagal: " + ex.Message);
                MessageBox.Show("Gagal membaca OBIS: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private GXDLMSObject CreateObjectByType(ObjectType objType, string obis)
        {
            if (objType == ObjectType.Data)
            {
                return new GXDLMSData(obis);
            }
            if (objType == ObjectType.Register)
            {
                return new GXDLMSRegister(obis);
            }
            if (objType == ObjectType.Clock)
            {
                return new GXDLMSClock(obis);
            }
            return new GXDLMSData(obis);
        }

        private void ReadSingleObject(GXDLMSObject obj)
        {
            if (obj is GXDLMSRegister)
            {
                // Baca Scaler & Unit (Attribute 3), lalu baca Value (Attribute 2)
                ReadAttribute(obj, 3);
                ReadAttribute(obj, 2);
            }
            else
            {
                ReadAttribute(obj, 2);
            }
        }

        private void ReadAttribute(GXDLMSObject obj, int attributeIndex)
        {
            GXReplyData reply = new GXReplyData();
            byte[][] requests = _client.Read(obj, attributeIndex);
            ReadDataBlock(requests, reply);
            _client.UpdateValue(obj, attributeIndex, reply.Value);
            string formatted = FormatAttributeResult(obj, attributeIndex);
            AppendLogSafe("[GET] OBIS=" + obj.LogicalName + " Attr=" + attributeIndex + " -> " + formatted);
        }

        private void ReadDataBlock(byte[][] data, GXReplyData reply)
        {
            if (data == null)
            {
                return;
            }

            foreach (byte[] item in data)
            {
                reply.Clear();
                ReadDLMSPacket(item, reply);
            }
        }

        private void ReadDLMSPacket(byte[] data, GXReplyData reply)
        {
            if (data == null || data.Length == 0)
            {
                return;
            }

            GXReplyData notify = new GXReplyData();
            reply.Error = 0;

            ReceiveParameters<byte[]> p = new ReceiveParameters<byte[]>();
            p.Eop = null;
            p.WaitTime = 5000;
            p.AllData = true;

            GXByteBuffer rd = new GXByteBuffer();
            byte[] currentRequest = data;

            while (true)
            {
                AppendLogSafe("[TX] " + GXCommon.ToHex(currentRequest, true));
                rd.Clear();

                lock (_media.Synchronous)
                {
                    _media.Send(currentRequest, null);

                    while (true)
                    {
                        // Reset Count di setiap iterasi karena Gurux.Common mengubah Count menjadi 0 setelah Receive
                        p.Count = 1;
                        if (!_media.Receive(p))
                        {
                            throw new TimeoutException("Timeout menunggu balasan dari DLMS Server.");
                        }

                        byte[] chunk = p.Reply;
                        if (chunk != null && chunk.Length > 0)
                        {
                            rd.Set(chunk);
                            p.Reply = null;
                        }

                        if (_client.GetData(rd, reply, notify))
                        {
                            AppendLogSafe("[RX] " + GXCommon.ToHex(rd.Array(), true));
                            break;
                        }
                    }
                }

                if (reply.Error != 0)
                {
                    throw new GXDLMSException(reply.Error);
                }

                // Tangani multi-block response jika meter mengirim data secara bertahap
                if (reply.IsMoreData)
                {
                    currentRequest = _client.ReceiverReady(reply);
                }
                else
                {
                    break;
                }
            }
        }

        private void RefreshGrid()
        {
            int selectedIndex = -1;
            if (dgvObjects.SelectedRows.Count > 0)
            {
                selectedIndex = dgvObjects.SelectedRows[0].Index;
            }

            dgvObjects.Rows.Clear();
            foreach (GXDLMSObject obj in _objects)
            {
                string valStr = FormatObjectValue(obj);
                string unitStr = FormatObjectUnit(obj);
                int idx = dgvObjects.Rows.Add(
                    obj.LogicalName,
                    obj.ObjectType.ToString(),
                    obj.Description,
                    valStr,
                    unitStr);
                dgvObjects.Rows[idx].Tag = obj;
            }

            if (selectedIndex >= 0 && selectedIndex < dgvObjects.Rows.Count)
            {
                dgvObjects.ClearSelection();
                dgvObjects.Rows[selectedIndex].Selected = true;
                dgvObjects.CurrentCell = dgvObjects.Rows[selectedIndex].Cells[0];
            }
        }

        private string FormatAttributeResult(GXDLMSObject obj, int attributeIndex)
        {
            if (attributeIndex == 1)
            {
                return obj.LogicalName;
            }

            if (attributeIndex == 2)
            {
                return FormatObjectValue(obj);
            }

            if (obj is GXDLMSRegister && attributeIndex == 3)
            {
                return FormatObjectUnit(obj);
            }

            object[] allValues = obj.GetValues();
            if (allValues != null && attributeIndex >= 1 && attributeIndex <= allValues.Length)
            {
                object rawAttrVal = allValues[attributeIndex - 1];
                if (rawAttrVal == null)
                {
                    return "-";
                }

                if (rawAttrVal is GXDateTime gxDt)
                {
                    if (gxDt.Value.Year > 1)
                    {
                        return gxDt.Value.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    return "-";
                }

                if (rawAttrVal is byte[] rawBytes)
                {
                    return GXCommon.ToHex(rawBytes, true);
                }

                return Convert.ToString(rawAttrVal);
            }

            return "-";
        }

        private string FormatObjectValue(GXDLMSObject obj)
        {
            if (obj is GXDLMSAssociationLogicalName assocObj)
            {
                if (assocObj.ObjectList != null && assocObj.ObjectList.Count > 0)
                {
                    return assocObj.ObjectList.Count + " objek";
                }
                return "-";
            }

            if (obj is GXDLMSData dataObj)
            {
                if (dataObj.Value == null)
                {
                    return "-";
                }

                if (dataObj.Value is byte[] rawBytes)
                {
                    return GXCommon.ToHex(rawBytes, true);
                }

                return Convert.ToString(dataObj.Value);
            }

            if (obj is GXDLMSClock clockObj)
            {
                // Hindari membandingkan DateTimeOffset dengan DateTime.MinValue karena memicu error offset pada zona waktu UTC+
                if (clockObj.Time != null && clockObj.Time.Value.Year > 1)
                {
                    return clockObj.Time.Value.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                return "-";
            }

            if (obj is GXDLMSRegister regObj)
            {
                if (regObj.Value == null)
                {
                    return "-";
                }

                // GXDLMSClient.UpdateValue sudah mengalikan nilai Register dengan Scaler
                double scaledValue = Convert.ToDouble(regObj.Value);
                if (regObj.Unit == Unit.None)
                {
                    return scaledValue.ToString("0.###");
                }
                return scaledValue.ToString("0.###") + " " + regObj.Unit.ToString();
            }

            return "-";
        }

        private string FormatObjectUnit(GXDLMSObject obj)
        {
            if (obj is GXDLMSRegister regObj)
            {
                return "Scaler=" + regObj.Scaler + ", Unit=" + regObj.Unit.ToString();
            }
            return "-";
        }

        private void SetBusyState(bool busy)
        {
            if (busy)
            {
                btnConnect.Enabled = false;
                btnGetAssociation.Enabled = false;
                btnReadSelected.Enabled = false;
                btnReadAll.Enabled = false;
                btnReadManual.Enabled = false;
                Cursor = Cursors.WaitCursor;
            }
            else
            {
                btnConnect.Enabled = true;
                UpdateActionButtons();
                Cursor = Cursors.Default;
            }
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

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CleanupMedia();
        }
    }
}

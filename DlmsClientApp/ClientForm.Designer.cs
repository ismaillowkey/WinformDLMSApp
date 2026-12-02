using System.Windows.Forms;

namespace DlmsClientApp
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpConnection;
        private Label lblMedia;
        private ComboBox cmbMedia;
        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private NumericUpDown numPort;
        private Label lblComPort;
        private ComboBox cmbComPort;
        private Button btnRefreshCom;
        private Label lblBaudRate;
        private ComboBox cmbBaudRate;
        private Label lblDataBits;
        private ComboBox cmbDataBits;
        private Label lblClientAddr;
        private NumericUpDown numClientAddr;
        private Label lblServerAddr;
        private NumericUpDown numServerAddr;
        private Label lblAuth;
        private ComboBox cmbAuth;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnConnect;
        private Label lblStatus;

        private GroupBox grpActions;
        private Button btnGetAssociation;
        private Button btnReadSelected;
        private Button btnReadAll;
        private Label lblObis;
        private TextBox txtManualObis;
        private Label lblObjType;
        private ComboBox cmbObjType;
        private Label lblAttr;
        private NumericUpDown numAttr;
        private Button btnReadManual;

        private GroupBox grpObjects;
        private DataGridView dgvObjects;

        private GroupBox grpLog;
        private TextBox txtLog;
        private Button btnClearLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpConnection = new GroupBox();
            lblMedia = new Label();
            cmbMedia = new ComboBox();
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            numPort = new NumericUpDown();
            lblComPort = new Label();
            cmbComPort = new ComboBox();
            btnRefreshCom = new Button();
            lblBaudRate = new Label();
            cmbBaudRate = new ComboBox();
            lblDataBits = new Label();
            cmbDataBits = new ComboBox();
            lblClientAddr = new Label();
            numClientAddr = new NumericUpDown();
            lblServerAddr = new Label();
            numServerAddr = new NumericUpDown();
            lblAuth = new Label();
            cmbAuth = new ComboBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnConnect = new Button();
            lblStatus = new Label();

            grpActions = new GroupBox();
            btnGetAssociation = new Button();
            btnReadSelected = new Button();
            btnReadAll = new Button();
            lblObis = new Label();
            txtManualObis = new TextBox();
            lblObjType = new Label();
            cmbObjType = new ComboBox();
            lblAttr = new Label();
            numAttr = new NumericUpDown();
            btnReadManual = new Button();

            grpObjects = new GroupBox();
            dgvObjects = new DataGridView();

            grpLog = new GroupBox();
            txtLog = new TextBox();
            btnClearLog = new Button();

            grpConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(numPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(numClientAddr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(numServerAddr)).BeginInit();
            grpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(numAttr)).BeginInit();
            grpObjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvObjects)).BeginInit();
            grpLog.SuspendLayout();
            SuspendLayout();

            // grpConnection
            grpConnection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpConnection.Controls.Add(lblMedia);
            grpConnection.Controls.Add(cmbMedia);
            grpConnection.Controls.Add(lblHost);
            grpConnection.Controls.Add(txtHost);
            grpConnection.Controls.Add(lblPort);
            grpConnection.Controls.Add(numPort);
            grpConnection.Controls.Add(lblComPort);
            grpConnection.Controls.Add(cmbComPort);
            grpConnection.Controls.Add(btnRefreshCom);
            grpConnection.Controls.Add(lblBaudRate);
            grpConnection.Controls.Add(cmbBaudRate);
            grpConnection.Controls.Add(lblDataBits);
            grpConnection.Controls.Add(cmbDataBits);
            grpConnection.Controls.Add(lblClientAddr);
            grpConnection.Controls.Add(numClientAddr);
            grpConnection.Controls.Add(lblServerAddr);
            grpConnection.Controls.Add(numServerAddr);
            grpConnection.Controls.Add(lblAuth);
            grpConnection.Controls.Add(cmbAuth);
            grpConnection.Controls.Add(lblPassword);
            grpConnection.Controls.Add(txtPassword);
            grpConnection.Controls.Add(btnConnect);
            grpConnection.Controls.Add(lblStatus);
            grpConnection.Location = new System.Drawing.Point(12, 12);
            grpConnection.Size = new System.Drawing.Size(860, 98);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "Koneksi DLMS Client";

            lblMedia.AutoSize = true;
            lblMedia.Location = new System.Drawing.Point(15, 27);
            lblMedia.Text = "Media:";

            cmbMedia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedia.Location = new System.Drawing.Point(65, 24);
            cmbMedia.Size = new System.Drawing.Size(95, 23);
            cmbMedia.SelectedIndexChanged += cmbMedia_SelectedIndexChanged;

            lblHost.AutoSize = true;
            lblHost.Location = new System.Drawing.Point(175, 27);
            lblHost.Text = "Host / IP:";

            txtHost.Location = new System.Drawing.Point(235, 24);
            txtHost.Size = new System.Drawing.Size(120, 22);
            txtHost.Text = "127.0.0.1";

            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(370, 27);
            lblPort.Text = "Port:";

            numPort.Location = new System.Drawing.Point(405, 24);
            numPort.Maximum = 65535;
            numPort.Minimum = 1;
            numPort.Size = new System.Drawing.Size(70, 22);
            numPort.Value = 4059;

            lblComPort.AutoSize = true;
            lblComPort.Location = new System.Drawing.Point(175, 27);
            lblComPort.Text = "COM:";

            cmbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComPort.Location = new System.Drawing.Point(217, 24);
            cmbComPort.Size = new System.Drawing.Size(90, 23);

            btnRefreshCom.Font = new System.Drawing.Font("Segoe UI Symbol", 9.5F, System.Drawing.FontStyle.Bold);
            btnRefreshCom.Location = new System.Drawing.Point(311, 23);
            btnRefreshCom.Size = new System.Drawing.Size(28, 25);
            btnRefreshCom.Text = "↻";
            btnRefreshCom.UseVisualStyleBackColor = true;
            btnRefreshCom.Click += btnRefreshCom_Click;

            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new System.Drawing.Point(350, 27);
            lblBaudRate.Text = "Baudrate:";

            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.Location = new System.Drawing.Point(413, 24);
            cmbBaudRate.Size = new System.Drawing.Size(85, 23);

            lblDataBits.AutoSize = true;
            lblDataBits.Location = new System.Drawing.Point(510, 27);
            lblDataBits.Text = "Data Bit:";

            cmbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataBits.Location = new System.Drawing.Point(568, 24);
            cmbDataBits.Size = new System.Drawing.Size(75, 23);

            lblClientAddr.AutoSize = true;
            lblClientAddr.Location = new System.Drawing.Point(15, 62);
            lblClientAddr.Text = "Client Addr:";

            numClientAddr.Location = new System.Drawing.Point(90, 59);
            numClientAddr.Maximum = 16383;
            numClientAddr.Minimum = 1;
            numClientAddr.Size = new System.Drawing.Size(65, 22);
            numClientAddr.Value = 16;

            lblServerAddr.AutoSize = true;
            lblServerAddr.Location = new System.Drawing.Point(175, 62);
            lblServerAddr.Text = "Server Addr:";

            numServerAddr.Location = new System.Drawing.Point(252, 59);
            numServerAddr.Maximum = 16383;
            numServerAddr.Minimum = 1;
            numServerAddr.Size = new System.Drawing.Size(65, 22);
            numServerAddr.Value = 1;

            lblAuth.AutoSize = true;
            lblAuth.Location = new System.Drawing.Point(332, 62);
            lblAuth.Text = "Auth:";

            cmbAuth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAuth.Location = new System.Drawing.Point(372, 59);
            cmbAuth.Size = new System.Drawing.Size(95, 23);
            cmbAuth.SelectedIndexChanged += cmbAuth_SelectedIndexChanged;

            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(480, 62);
            lblPassword.Text = "Password:";

            txtPassword.Location = new System.Drawing.Point(545, 59);
            txtPassword.Size = new System.Drawing.Size(110, 22);
            txtPassword.Text = "12345678";

            btnConnect.Location = new System.Drawing.Point(670, 23);
            btnConnect.Size = new System.Drawing.Size(110, 28);
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;

            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.DarkRed;
            lblStatus.Location = new System.Drawing.Point(670, 62);
            lblStatus.Text = "DISCONNECTED";

            // grpActions
            grpActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpActions.Controls.Add(btnGetAssociation);
            grpActions.Controls.Add(btnReadSelected);
            grpActions.Controls.Add(btnReadAll);
            grpActions.Controls.Add(lblObis);
            grpActions.Controls.Add(txtManualObis);
            grpActions.Controls.Add(lblObjType);
            grpActions.Controls.Add(cmbObjType);
            grpActions.Controls.Add(lblAttr);
            grpActions.Controls.Add(numAttr);
            grpActions.Controls.Add(btnReadManual);
            grpActions.Location = new System.Drawing.Point(12, 116);
            grpActions.Size = new System.Drawing.Size(860, 90);
            grpActions.TabIndex = 1;
            grpActions.TabStop = false;
            grpActions.Text = "Operasi Baca Data (GET)";

            btnGetAssociation.Location = new System.Drawing.Point(15, 22);
            btnGetAssociation.Size = new System.Drawing.Size(165, 28);
            btnGetAssociation.Text = "Get Association View";
            btnGetAssociation.UseVisualStyleBackColor = true;
            btnGetAssociation.Click += btnGetAssociation_Click;

            btnReadSelected.Location = new System.Drawing.Point(190, 22);
            btnReadSelected.Size = new System.Drawing.Size(145, 28);
            btnReadSelected.Text = "Read Selected";
            btnReadSelected.UseVisualStyleBackColor = true;
            btnReadSelected.Click += btnReadSelected_Click;

            btnReadAll.Location = new System.Drawing.Point(345, 22);
            btnReadAll.Size = new System.Drawing.Size(145, 28);
            btnReadAll.Text = "Read All Objects";
            btnReadAll.UseVisualStyleBackColor = true;
            btnReadAll.Click += btnReadAll_Click;

            lblObis.AutoSize = true;
            lblObis.Location = new System.Drawing.Point(15, 60);
            lblObis.Text = "Manual OBIS:";

            txtManualObis.Location = new System.Drawing.Point(100, 57);
            txtManualObis.Size = new System.Drawing.Size(130, 22);
            txtManualObis.Text = "1.0.1.8.0.255";

            lblObjType.AutoSize = true;
            lblObjType.Location = new System.Drawing.Point(242, 60);
            lblObjType.Text = "Type:";

            cmbObjType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbObjType.Location = new System.Drawing.Point(282, 57);
            cmbObjType.Size = new System.Drawing.Size(115, 23);

            lblAttr.AutoSize = true;
            lblAttr.Location = new System.Drawing.Point(410, 60);
            lblAttr.Text = "Attr:";

            numAttr.Location = new System.Drawing.Point(445, 57);
            numAttr.Maximum = 20;
            numAttr.Minimum = 1;
            numAttr.Size = new System.Drawing.Size(50, 22);
            numAttr.Value = 2;

            btnReadManual.Location = new System.Drawing.Point(510, 55);
            btnReadManual.Size = new System.Drawing.Size(120, 26);
            btnReadManual.Text = "Read OBIS";
            btnReadManual.UseVisualStyleBackColor = true;
            btnReadManual.Click += btnReadManual_Click;

            // grpObjects
            grpObjects.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpObjects.Controls.Add(dgvObjects);
            grpObjects.Location = new System.Drawing.Point(12, 212);
            grpObjects.Size = new System.Drawing.Size(860, 210);
            grpObjects.TabIndex = 2;
            grpObjects.TabStop = false;
            grpObjects.Text = "Daftar Objek COSEM & Hasil Baca";

            dgvObjects.AllowUserToAddRows = false;
            dgvObjects.AllowUserToDeleteRows = false;
            dgvObjects.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvObjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvObjects.Location = new System.Drawing.Point(15, 22);
            dgvObjects.MultiSelect = false;
            dgvObjects.ReadOnly = true;
            dgvObjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvObjects.Size = new System.Drawing.Size(830, 175);

            // grpLog
            grpLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpLog.Controls.Add(txtLog);
            grpLog.Controls.Add(btnClearLog);
            grpLog.Location = new System.Drawing.Point(12, 428);
            grpLog.Size = new System.Drawing.Size(860, 195);
            grpLog.TabIndex = 3;
            grpLog.TabStop = false;
            grpLog.Text = "Log Komunikasi Client";

            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            txtLog.Location = new System.Drawing.Point(15, 22);
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new System.Drawing.Size(830, 130);

            btnClearLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearLog.Location = new System.Drawing.Point(745, 158);
            btnClearLog.Size = new System.Drawing.Size(100, 26);
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;

            // ClientForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(884, 635);
            Controls.Add(grpConnection);
            Controls.Add(grpActions);
            Controls.Add(grpObjects);
            Controls.Add(grpLog);
            MinimumSize = new System.Drawing.Size(840, 560);
            Name = "ClientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DLMS/COSEM Client (.NET Framework 4.7.2)";
            FormClosing += ClientForm_FormClosing;

            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(numPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(numClientAddr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(numServerAddr)).EndInit();
            grpActions.ResumeLayout(false);
            grpActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(numAttr)).EndInit();
            grpObjects.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dgvObjects)).EndInit();
            grpLog.ResumeLayout(false);
            grpLog.PerformLayout();
            ResumeLayout(false);
        }
    }
}

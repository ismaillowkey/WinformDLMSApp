using System.Windows.Forms;

namespace DlmsServerSimulator
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpConfig;
        private Label lblMedia;
        private ComboBox cmbMedia;
        private Label lblPort;
        private NumericUpDown numPort;
        private Label lblComPort;
        private ComboBox cmbComPort;
        private Button btnRefreshCom;
        private Label lblBaudRate;
        private ComboBox cmbBaudRate;
        private Label lblDataBits;
        private ComboBox cmbDataBits;
        private Label lblServerAddr;
        private NumericUpDown numServerAddr;
        private Label lblLlsPass;
        private TextBox txtLlsPass;
        private Button btnStartStop;
        private Label lblStatus;

        private GroupBox grpObjects;
        private DataGridView dgvObjects;
        private CheckBox chkAutoSimulate;
        private Button btnApplyValue;
        private TextBox txtEditValue;
        private Label lblEditValue;

        private GroupBox grpLog;
        private TextBox txtLog;
        private Button btnClearLog;
        private Timer tmrSimulate;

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
            components = new System.ComponentModel.Container();
            grpConfig = new GroupBox();
            lblMedia = new Label();
            cmbMedia = new ComboBox();
            lblPort = new Label();
            numPort = new NumericUpDown();
            lblComPort = new Label();
            cmbComPort = new ComboBox();
            btnRefreshCom = new Button();
            lblBaudRate = new Label();
            cmbBaudRate = new ComboBox();
            lblDataBits = new Label();
            cmbDataBits = new ComboBox();
            lblServerAddr = new Label();
            numServerAddr = new NumericUpDown();
            lblLlsPass = new Label();
            txtLlsPass = new TextBox();
            btnStartStop = new Button();
            lblStatus = new Label();

            grpObjects = new GroupBox();
            dgvObjects = new DataGridView();
            chkAutoSimulate = new CheckBox();
            lblEditValue = new Label();
            txtEditValue = new TextBox();
            btnApplyValue = new Button();

            grpLog = new GroupBox();
            txtLog = new TextBox();
            btnClearLog = new Button();
            tmrSimulate = new Timer(components);

            grpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(numPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(numServerAddr)).BeginInit();
            grpObjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvObjects)).BeginInit();
            grpLog.SuspendLayout();
            SuspendLayout();

            // grpConfig
            grpConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpConfig.Controls.Add(lblMedia);
            grpConfig.Controls.Add(cmbMedia);
            grpConfig.Controls.Add(lblPort);
            grpConfig.Controls.Add(numPort);
            grpConfig.Controls.Add(lblComPort);
            grpConfig.Controls.Add(cmbComPort);
            grpConfig.Controls.Add(btnRefreshCom);
            grpConfig.Controls.Add(lblBaudRate);
            grpConfig.Controls.Add(cmbBaudRate);
            grpConfig.Controls.Add(lblDataBits);
            grpConfig.Controls.Add(cmbDataBits);
            grpConfig.Controls.Add(lblServerAddr);
            grpConfig.Controls.Add(numServerAddr);
            grpConfig.Controls.Add(lblLlsPass);
            grpConfig.Controls.Add(txtLlsPass);
            grpConfig.Controls.Add(btnStartStop);
            grpConfig.Controls.Add(lblStatus);
            grpConfig.Location = new System.Drawing.Point(12, 12);
            grpConfig.Name = "grpConfig";
            grpConfig.Size = new System.Drawing.Size(796, 98);
            grpConfig.TabIndex = 0;
            grpConfig.TabStop = false;
            grpConfig.Text = "Konfigurasi DLMS Server";

            lblMedia.AutoSize = true;
            lblMedia.Location = new System.Drawing.Point(15, 27);
            lblMedia.Text = "Media:";

            cmbMedia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedia.Location = new System.Drawing.Point(65, 24);
            cmbMedia.Size = new System.Drawing.Size(100, 23);
            cmbMedia.SelectedIndexChanged += cmbMedia_SelectedIndexChanged;

            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(180, 27);
            lblPort.Text = "TCP Port:";

            numPort.Location = new System.Drawing.Point(242, 24);
            numPort.Maximum = 65535;
            numPort.Minimum = 1;
            numPort.Size = new System.Drawing.Size(75, 22);
            numPort.Value = 4059;

            lblComPort.AutoSize = true;
            lblComPort.Location = new System.Drawing.Point(180, 27);
            lblComPort.Text = "COM:";

            cmbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComPort.Location = new System.Drawing.Point(222, 24);
            cmbComPort.Size = new System.Drawing.Size(90, 23);

            btnRefreshCom.Font = new System.Drawing.Font("Segoe UI Symbol", 9.5F, System.Drawing.FontStyle.Bold);
            btnRefreshCom.Location = new System.Drawing.Point(316, 23);
            btnRefreshCom.Size = new System.Drawing.Size(28, 25);
            btnRefreshCom.Text = "↻";
            btnRefreshCom.UseVisualStyleBackColor = true;
            btnRefreshCom.Click += btnRefreshCom_Click;

            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new System.Drawing.Point(355, 27);
            lblBaudRate.Text = "Baudrate:";

            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.Location = new System.Drawing.Point(418, 24);
            cmbBaudRate.Size = new System.Drawing.Size(85, 23);

            lblDataBits.AutoSize = true;
            lblDataBits.Location = new System.Drawing.Point(515, 27);
            lblDataBits.Text = "Data Bit:";

            cmbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataBits.Location = new System.Drawing.Point(573, 24);
            cmbDataBits.Size = new System.Drawing.Size(75, 23);

            lblServerAddr.AutoSize = true;
            lblServerAddr.Location = new System.Drawing.Point(15, 62);
            lblServerAddr.Text = "Server Addr:";

            numServerAddr.Location = new System.Drawing.Point(92, 59);
            numServerAddr.Maximum = 16383;
            numServerAddr.Minimum = 1;
            numServerAddr.Size = new System.Drawing.Size(73, 22);
            numServerAddr.Value = 1;

            lblLlsPass.AutoSize = true;
            lblLlsPass.Location = new System.Drawing.Point(180, 62);
            lblLlsPass.Text = "LLS Password:";

            txtLlsPass.Location = new System.Drawing.Point(272, 59);
            txtLlsPass.Size = new System.Drawing.Size(120, 22);
            txtLlsPass.Text = "12345678";

            btnStartStop.Location = new System.Drawing.Point(418, 56);
            btnStartStop.Size = new System.Drawing.Size(115, 28);
            btnStartStop.Text = "Start Server";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;

            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.DarkRed;
            lblStatus.Location = new System.Drawing.Point(548, 62);
            lblStatus.Text = "STOPPED";

            // grpObjects
            grpObjects.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpObjects.Controls.Add(dgvObjects);
            grpObjects.Controls.Add(chkAutoSimulate);
            grpObjects.Controls.Add(lblEditValue);
            grpObjects.Controls.Add(txtEditValue);
            grpObjects.Controls.Add(btnApplyValue);
            grpObjects.Location = new System.Drawing.Point(12, 116);
            grpObjects.Name = "grpObjects";
            grpObjects.Size = new System.Drawing.Size(796, 235);
            grpObjects.TabIndex = 1;
            grpObjects.TabStop = false;
            grpObjects.Text = "Objek COSEM Simulasi";

            dgvObjects.AllowUserToAddRows = false;
            dgvObjects.AllowUserToDeleteRows = false;
            dgvObjects.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvObjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvObjects.Location = new System.Drawing.Point(15, 24);
            dgvObjects.MultiSelect = false;
            dgvObjects.ReadOnly = true;
            dgvObjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvObjects.Size = new System.Drawing.Size(766, 165);
            dgvObjects.SelectionChanged += dgvObjects_SelectionChanged;

            chkAutoSimulate.AutoSize = true;
            chkAutoSimulate.Location = new System.Drawing.Point(15, 198);
            chkAutoSimulate.Text = "Auto-Simulasi Nilai Meter (per 1 detik)";
            chkAutoSimulate.CheckedChanged += chkAutoSimulate_CheckedChanged;

            lblEditValue.AutoSize = true;
            lblEditValue.Location = new System.Drawing.Point(330, 200);
            lblEditValue.Text = "Ubah Raw Value:";

            txtEditValue.Location = new System.Drawing.Point(430, 197);
            txtEditValue.Size = new System.Drawing.Size(180, 22);

            btnApplyValue.Location = new System.Drawing.Point(656, 195);
            btnApplyValue.Size = new System.Drawing.Size(125, 26);
            btnApplyValue.Text = "Update Nilai";
            btnApplyValue.UseVisualStyleBackColor = true;
            btnApplyValue.Click += btnApplyValue_Click;

            // grpLog
            grpLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpLog.Controls.Add(txtLog);
            grpLog.Controls.Add(btnClearLog);
            grpLog.Location = new System.Drawing.Point(12, 357);
            grpLog.Name = "grpLog";
            grpLog.Size = new System.Drawing.Size(796, 205);
            grpLog.TabIndex = 2;
            grpLog.TabStop = false;
            grpLog.Text = "Log Komunikasi Server";

            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            txtLog.Location = new System.Drawing.Point(15, 22);
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new System.Drawing.Size(766, 140);

            btnClearLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearLog.Location = new System.Drawing.Point(681, 168);
            btnClearLog.Size = new System.Drawing.Size(100, 26);
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;

            // tmrSimulate
            tmrSimulate.Interval = 1000;
            tmrSimulate.Tick += tmrSimulate_Tick;

            // ServerForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(820, 574);
            Controls.Add(grpConfig);
            Controls.Add(grpObjects);
            Controls.Add(grpLog);
            MinimumSize = new System.Drawing.Size(800, 500);
            Name = "ServerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DLMS/COSEM Server Simulator (.NET Framework 4.7.2)";
            FormClosing += ServerForm_FormClosing;

            grpConfig.ResumeLayout(false);
            grpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(numPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(numServerAddr)).EndInit();
            grpObjects.ResumeLayout(false);
            grpObjects.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvObjects)).EndInit();
            grpLog.ResumeLayout(false);
            grpLog.PerformLayout();
            ResumeLayout(false);
        }
    }
}

namespace UaConnect
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlConnection = new Panel();
            lblConnectionStatus = new Label();
            btnConnect = new Button();
            btnDisconnect = new Button();
            txbEndpoint = new TextBox();
            lblEndpoint = new Label();
            grpAddressSpace = new GroupBox();
            tvAddressSpace = new TreeView();
            grpNodeDetails = new GroupBox();
            btnReadValue = new Button();
            pgNodeDetails = new PropertyGrid();
            btnSubscribe = new Button();
            grpMonitoredItems = new GroupBox();
            lblSamplingInterval = new Label();
            nudSamplingInterval = new NumericUpDown();
            btnUnsubscribe = new Button();
            dgvMonitoredItems = new DataGridView();
            colDisplayName = new DataGridViewTextBoxColumn();
            colNodeId = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colStatusCode = new DataGridViewTextBoxColumn();
            colSourceTimestamp = new DataGridViewTextBoxColumn();
            colServerTimestamp = new DataGridViewTextBoxColumn();
            grpActivityLog = new GroupBox();
            btnClearLog = new Button();
            rtbActivityLog = new RichTextBox();
            StatusStrip = new StatusStrip();
            tslConnectionStatus = new ToolStripStatusLabel();
            tslMonitoredItems = new ToolStripStatusLabel();
            pnlConnection.SuspendLayout();
            grpAddressSpace.SuspendLayout();
            grpNodeDetails.SuspendLayout();
            grpMonitoredItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSamplingInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonitoredItems).BeginInit();
            grpActivityLog.SuspendLayout();
            StatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlConnection
            // 
            pnlConnection.Controls.Add(lblConnectionStatus);
            pnlConnection.Controls.Add(btnConnect);
            pnlConnection.Controls.Add(btnDisconnect);
            pnlConnection.Controls.Add(txbEndpoint);
            pnlConnection.Controls.Add(lblEndpoint);
            pnlConnection.Location = new Point(12, 12);
            pnlConnection.Name = "pnlConnection";
            pnlConnection.Size = new Size(1160, 70);
            pnlConnection.TabIndex = 0;
            // 
            // lblConnectionStatus
            // 
            lblConnectionStatus.AutoSize = true;
            lblConnectionStatus.ForeColor = Color.Red;
            lblConnectionStatus.Location = new Point(3, 44);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Size = new Size(79, 15);
            lblConnectionStatus.TabIndex = 4;
            lblConnectionStatus.Text = "Disconnected";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(1001, 18);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 3;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(1082, 18);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(75, 23);
            btnDisconnect.TabIndex = 2;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // txbEndpoint
            // 
            txbEndpoint.Location = new Point(3, 18);
            txbEndpoint.Name = "txbEndpoint";
            txbEndpoint.Size = new Size(992, 23);
            txbEndpoint.TabIndex = 1;
            txbEndpoint.Text = "opc.tcp://desktop-e0sqvqs:62541/Quickstarts/ReferenceServer";
            // 
            // lblEndpoint
            // 
            lblEndpoint.AutoSize = true;
            lblEndpoint.Location = new Point(3, 0);
            lblEndpoint.Name = "lblEndpoint";
            lblEndpoint.Size = new Size(90, 15);
            lblEndpoint.TabIndex = 0;
            lblEndpoint.Text = "Server endpoint";
            // 
            // grpAddressSpace
            // 
            grpAddressSpace.Controls.Add(tvAddressSpace);
            grpAddressSpace.Location = new Point(15, 88);
            grpAddressSpace.Name = "grpAddressSpace";
            grpAddressSpace.Size = new Size(291, 468);
            grpAddressSpace.TabIndex = 1;
            grpAddressSpace.TabStop = false;
            grpAddressSpace.Text = "Address Space";
            // 
            // tvAddressSpace
            // 
            tvAddressSpace.Enabled = false;
            tvAddressSpace.Location = new Point(6, 22);
            tvAddressSpace.Name = "tvAddressSpace";
            tvAddressSpace.Size = new Size(279, 437);
            tvAddressSpace.TabIndex = 0;
            tvAddressSpace.BeforeExpand += tvAddressSpace_BeforeExpand;
            tvAddressSpace.AfterSelect += tvAddressSpace_AfterSelect;
            // 
            // grpNodeDetails
            // 
            grpNodeDetails.Controls.Add(btnReadValue);
            grpNodeDetails.Controls.Add(pgNodeDetails);
            grpNodeDetails.Controls.Add(btnSubscribe);
            grpNodeDetails.Location = new Point(312, 88);
            grpNodeDetails.Name = "grpNodeDetails";
            grpNodeDetails.Size = new Size(857, 219);
            grpNodeDetails.TabIndex = 2;
            grpNodeDetails.TabStop = false;
            grpNodeDetails.Text = "Node Details";
            // 
            // btnReadValue
            // 
            btnReadValue.Enabled = false;
            btnReadValue.Location = new Point(6, 191);
            btnReadValue.Name = "btnReadValue";
            btnReadValue.Size = new Size(75, 23);
            btnReadValue.TabIndex = 6;
            btnReadValue.Text = "Read value";
            btnReadValue.UseVisualStyleBackColor = true;
            btnReadValue.Click += btnReadValue_Click;
            // 
            // pgNodeDetails
            // 
            pgNodeDetails.BackColor = SystemColors.Control;
            pgNodeDetails.Enabled = false;
            pgNodeDetails.HelpVisible = false;
            pgNodeDetails.Location = new Point(3, 19);
            pgNodeDetails.Name = "pgNodeDetails";
            pgNodeDetails.PropertySort = PropertySort.Categorized;
            pgNodeDetails.Size = new Size(942, 166);
            pgNodeDetails.TabIndex = 0;
            pgNodeDetails.ToolbarVisible = false;
            // 
            // btnSubscribe
            // 
            btnSubscribe.Enabled = false;
            btnSubscribe.Location = new Point(87, 191);
            btnSubscribe.Name = "btnSubscribe";
            btnSubscribe.Size = new Size(75, 23);
            btnSubscribe.TabIndex = 5;
            btnSubscribe.Text = "Subscribe";
            btnSubscribe.UseVisualStyleBackColor = true;
            // 
            // grpMonitoredItems
            // 
            grpMonitoredItems.Controls.Add(lblSamplingInterval);
            grpMonitoredItems.Controls.Add(nudSamplingInterval);
            grpMonitoredItems.Controls.Add(btnUnsubscribe);
            grpMonitoredItems.Controls.Add(dgvMonitoredItems);
            grpMonitoredItems.Location = new Point(312, 313);
            grpMonitoredItems.Name = "grpMonitoredItems";
            grpMonitoredItems.Size = new Size(857, 246);
            grpMonitoredItems.TabIndex = 3;
            grpMonitoredItems.TabStop = false;
            grpMonitoredItems.Text = "Monitored Items";
            // 
            // lblSamplingInterval
            // 
            lblSamplingInterval.AutoSize = true;
            lblSamplingInterval.Location = new Point(235, 219);
            lblSamplingInterval.Name = "lblSamplingInterval";
            lblSamplingInterval.Size = new Size(126, 15);
            lblSamplingInterval.TabIndex = 9;
            lblSamplingInterval.Text = "Sampling interval (ms)";
            // 
            // nudSamplingInterval
            // 
            nudSamplingInterval.Location = new Point(109, 215);
            nudSamplingInterval.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            nudSamplingInterval.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudSamplingInterval.Name = "nudSamplingInterval";
            nudSamplingInterval.Size = new Size(120, 23);
            nudSamplingInterval.TabIndex = 8;
            nudSamplingInterval.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // btnUnsubscribe
            // 
            btnUnsubscribe.Enabled = false;
            btnUnsubscribe.Location = new Point(7, 215);
            btnUnsubscribe.Name = "btnUnsubscribe";
            btnUnsubscribe.Size = new Size(86, 23);
            btnUnsubscribe.TabIndex = 7;
            btnUnsubscribe.Text = "Unsubscribe";
            btnUnsubscribe.UseVisualStyleBackColor = true;
            // 
            // dgvMonitoredItems
            // 
            dgvMonitoredItems.AllowUserToAddRows = false;
            dgvMonitoredItems.AllowUserToDeleteRows = false;
            dgvMonitoredItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonitoredItems.BackgroundColor = Color.White;
            dgvMonitoredItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonitoredItems.Columns.AddRange(new DataGridViewColumn[] { colDisplayName, colNodeId, colValue, colStatusCode, colSourceTimestamp, colServerTimestamp });
            dgvMonitoredItems.Location = new Point(6, 22);
            dgvMonitoredItems.MultiSelect = false;
            dgvMonitoredItems.Name = "dgvMonitoredItems";
            dgvMonitoredItems.ReadOnly = true;
            dgvMonitoredItems.RowHeadersVisible = false;
            dgvMonitoredItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonitoredItems.Size = new Size(936, 187);
            dgvMonitoredItems.TabIndex = 0;
            // 
            // colDisplayName
            // 
            colDisplayName.HeaderText = "Display Name";
            colDisplayName.Name = "colDisplayName";
            colDisplayName.ReadOnly = true;
            // 
            // colNodeId
            // 
            colNodeId.HeaderText = "Node ID";
            colNodeId.Name = "colNodeId";
            colNodeId.ReadOnly = true;
            // 
            // colValue
            // 
            colValue.HeaderText = "Value";
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            // 
            // colStatusCode
            // 
            colStatusCode.HeaderText = "Status Code";
            colStatusCode.Name = "colStatusCode";
            colStatusCode.ReadOnly = true;
            // 
            // colSourceTimestamp
            // 
            colSourceTimestamp.HeaderText = "Source Timestamp";
            colSourceTimestamp.Name = "colSourceTimestamp";
            colSourceTimestamp.ReadOnly = true;
            // 
            // colServerTimestamp
            // 
            colServerTimestamp.HeaderText = "Server Timestamp";
            colServerTimestamp.Name = "colServerTimestamp";
            colServerTimestamp.ReadOnly = true;
            // 
            // grpActivityLog
            // 
            grpActivityLog.Controls.Add(btnClearLog);
            grpActivityLog.Controls.Add(rtbActivityLog);
            grpActivityLog.Location = new Point(12, 553);
            grpActivityLog.Name = "grpActivityLog";
            grpActivityLog.Size = new Size(1154, 183);
            grpActivityLog.TabIndex = 4;
            grpActivityLog.TabStop = false;
            grpActivityLog.Text = "Activity Log";
            // 
            // btnClearLog
            // 
            btnClearLog.Location = new Point(6, 154);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(86, 23);
            btnClearLog.TabIndex = 10;
            btnClearLog.Text = "Clear";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // rtbActivityLog
            // 
            rtbActivityLog.Location = new Point(6, 22);
            rtbActivityLog.Name = "rtbActivityLog";
            rtbActivityLog.ReadOnly = true;
            rtbActivityLog.Size = new Size(1142, 127);
            rtbActivityLog.TabIndex = 0;
            rtbActivityLog.Text = "";
            // 
            // StatusStrip
            // 
            StatusStrip.Items.AddRange(new ToolStripItem[] { tslConnectionStatus, tslMonitoredItems });
            StatusStrip.Location = new Point(0, 739);
            StatusStrip.Name = "StatusStrip";
            StatusStrip.Size = new Size(1184, 22);
            StatusStrip.TabIndex = 5;
            StatusStrip.Text = "statusStrip1";
            // 
            // tslConnectionStatus
            // 
            tslConnectionStatus.ForeColor = Color.Red;
            tslConnectionStatus.Name = "tslConnectionStatus";
            tslConnectionStatus.Size = new Size(79, 17);
            tslConnectionStatus.Text = "Disconnected";
            tslConnectionStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tslMonitoredItems
            // 
            tslMonitoredItems.Name = "tslMonitoredItems";
            tslMonitoredItems.Size = new Size(1090, 17);
            tslMonitoredItems.Spring = true;
            tslMonitoredItems.Text = "Monitored items: 0";
            tslMonitoredItems.TextAlign = ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(StatusStrip);
            Controls.Add(grpActivityLog);
            Controls.Add(grpMonitoredItems);
            Controls.Add(grpNodeDetails);
            Controls.Add(grpAddressSpace);
            Controls.Add(pnlConnection);
            MinimumSize = new Size(1000, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UaConnect";
            pnlConnection.ResumeLayout(false);
            pnlConnection.PerformLayout();
            grpAddressSpace.ResumeLayout(false);
            grpNodeDetails.ResumeLayout(false);
            grpMonitoredItems.ResumeLayout(false);
            grpMonitoredItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSamplingInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonitoredItems).EndInit();
            grpActivityLog.ResumeLayout(false);
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlConnection;
        private Label lblConnectionStatus;
        private Button btnConnect;
        private Button btnDisconnect;
        private TextBox txbEndpoint;
        private Label lblEndpoint;
        private GroupBox grpAddressSpace;
        private TreeView tvAddressSpace;
        private GroupBox grpNodeDetails;
        private GroupBox grpMonitoredItems;
        private GroupBox grpActivityLog;
        private Button btnReadValue;
        private PropertyGrid pgNodeDetails;
        private Button btnSubscribe;
        private Label lblSamplingInterval;
        private NumericUpDown nudSamplingInterval;
        private Button btnUnsubscribe;
        private DataGridView dgvMonitoredItems;
        private DataGridViewTextBoxColumn colDisplayName;
        private DataGridViewTextBoxColumn colNodeId;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colStatusCode;
        private DataGridViewTextBoxColumn colSourceTimestamp;
        private DataGridViewTextBoxColumn colServerTimestamp;
        private RichTextBox rtbActivityLog;
        private Button btnClearLog;
        private StatusStrip StatusStrip;
        private ToolStripStatusLabel tslConnectionStatus;
        private ToolStripStatusLabel tslMonitoredItems;
    }
}

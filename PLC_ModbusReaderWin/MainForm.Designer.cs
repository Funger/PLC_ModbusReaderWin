namespace PLC_ModbusReaderWin
{
    partial class MainForm
    {
        /// <summary>设计器生成的控件都声明在这里，可在 VS 设计视图中直接拖拽调整。</summary>
        private System.ComponentModel.IContainer components = null;

        private PLC_ModbusReaderWin.TechGroup grpTop, grpL, grpR, grpPair, grpLog;
        private System.Windows.Forms.Label lblConn, lblStatus, lblPlcState, lblCurrentPair;
        private System.Windows.Forms.CheckBox chkShieldMES;
        private System.Windows.Forms.Label lblLeftProg, lblRightProg;
        private System.Windows.Forms.DataGridView _leftGrid, _rightGrid;
        private System.Windows.Forms.Button btnSettings, btnStart, btnStop, btnClear, btnLoadCsv, btnPair;
        private System.Windows.Forms.Button btnTestPair;
        private System.Windows.Forms.Label lblTestSta, lblTestLay, lblTestHole, lblTestResult;
        private System.Windows.Forms.TextBox txtTestSta, txtTestLay, txtTestHole;
        private System.Windows.Forms.TextBox txtTestStation;
        private System.Windows.Forms.Label lblTestStation;
        private System.Windows.Forms.Label lblGroup1, lblGroup2;
        private System.Windows.Forms.Label lblTest2Station, lblTest2Sta, lblTest2Lay, lblTest2Hole;
        private System.Windows.Forms.TextBox txtTest2Station, txtTest2Sta, txtTest2Lay, txtTest2Hole;
        private System.Windows.Forms.TextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpTop = new PLC_ModbusReaderWin.TechGroup();
            this.lblPlcState = new System.Windows.Forms.Label();
            this.lblConn = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            this.grpL = new PLC_ModbusReaderWin.TechGroup();
            this._leftGrid = new System.Windows.Forms.DataGridView();
            this.lblLeftProg = new System.Windows.Forms.Label();
            this.grpR = new PLC_ModbusReaderWin.TechGroup();
            this._rightGrid = new System.Windows.Forms.DataGridView();
            this.lblRightProg = new System.Windows.Forms.Label();
            this.grpPair = new PLC_ModbusReaderWin.TechGroup();
            this.chkShieldMES = new System.Windows.Forms.CheckBox();
            this.lblCurrentPair = new System.Windows.Forms.Label();
            this.txtTestSta = new System.Windows.Forms.TextBox();
            this.txtTestStation = new System.Windows.Forms.TextBox();
            this.lblTestStation = new System.Windows.Forms.Label();
            this.lblGroup1 = new System.Windows.Forms.Label();
            this.lblGroup2 = new System.Windows.Forms.Label();
            this.lblTest2Station = new System.Windows.Forms.Label();
            this.lblTest2Sta = new System.Windows.Forms.Label();
            this.lblTest2Lay = new System.Windows.Forms.Label();
            this.lblTest2Hole = new System.Windows.Forms.Label();
            this.txtTest2Station = new System.Windows.Forms.TextBox();
            this.txtTest2Sta = new System.Windows.Forms.TextBox();
            this.txtTest2Lay = new System.Windows.Forms.TextBox();
            this.txtTest2Hole = new System.Windows.Forms.TextBox();
            this.txtTestLay = new System.Windows.Forms.TextBox();
            this.txtTestHole = new System.Windows.Forms.TextBox();
            this.lblTestSta = new System.Windows.Forms.Label();
            this.lblTestLay = new System.Windows.Forms.Label();
            this.lblTestHole = new System.Windows.Forms.Label();
            this.btnTestPair = new System.Windows.Forms.Button();
            this.lblTestResult = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.btnPair = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpLog = new PLC_ModbusReaderWin.TechGroup();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.colStaLeft = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStaRight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTop.SuspendLayout();
            this.grpL.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._leftGrid)).BeginInit();
            this.grpR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._rightGrid)).BeginInit();
            this.grpPair.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpTop
            // 
            this.grpTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTop.Controls.Add(this.lblPlcState);
            this.grpTop.Controls.Add(this.lblConn);
            this.grpTop.Controls.Add(this.btnSettings);
            this.grpTop.Location = new System.Drawing.Point(12, 10);
            this.grpTop.Name = "grpTop";
            this.grpTop.Size = new System.Drawing.Size(796, 52);
            this.grpTop.TabIndex = 0;
            this.grpTop.TabStop = false;
            this.grpTop.Text = "PLC 连接";
            // 
            // lblPlcState
            // 
            this.lblPlcState.AutoSize = true;
            this.lblPlcState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlcState.ForeColor = System.Drawing.Color.Red;
            this.lblPlcState.Location = new System.Drawing.Point(539, 17);
            this.lblPlcState.Name = "lblPlcState";
            this.lblPlcState.Size = new System.Drawing.Size(74, 17);
            this.lblPlcState.TabIndex = 0;
            this.lblPlcState.Text = "PLC: 未连接";
            // 
            // lblConn
            // 
            this.lblConn.AutoSize = true;
            this.lblConn.Location = new System.Drawing.Point(12, 20);
            this.lblConn.Name = "lblConn";
            this.lblConn.Size = new System.Drawing.Size(155, 12);
            this.lblConn.TabIndex = 1;
            this.lblConn.Text = "IP:- 端口:- 站号:- 轮询:-";
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(660, 12);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(120, 28);
            this.btnSettings.TabIndex = 2;
            this.btnSettings.Text = "地址设置...";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // grpL
            // 
            this.grpL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.grpL.Controls.Add(this._leftGrid);
            this.grpL.Controls.Add(this.lblLeftProg);
            this.grpL.Location = new System.Drawing.Point(12, 70);
            this.grpL.Name = "grpL";
            this.grpL.Size = new System.Drawing.Size(392, 330);
            this.grpL.TabIndex = 1;
            this.grpL.TabStop = false;
            this.grpL.Text = "左眼二维码记录";
            // 
            // _leftGrid
            // 
            this._leftGrid.AllowUserToAddRows = false;
            this._leftGrid.AllowUserToDeleteRows = false;
            this._leftGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._leftGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._leftGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.colStaLeft,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this._leftGrid.Location = new System.Drawing.Point(10, 25);
            this._leftGrid.Name = "_leftGrid";
            this._leftGrid.ReadOnly = true;
            this._leftGrid.RowHeadersVisible = false;
            this._leftGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._leftGrid.Size = new System.Drawing.Size(372, 270);
            this._leftGrid.TabIndex = 0;
            // 
            // lblLeftProg
            // 
            this.lblLeftProg.AutoSize = true;
            this.lblLeftProg.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLeftProg.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblLeftProg.Location = new System.Drawing.Point(10, 330);
            this.lblLeftProg.Name = "lblLeftProg";
            this.lblLeftProg.Size = new System.Drawing.Size(77, 19);
            this.lblLeftProg.TabIndex = 1;
            this.lblLeftProg.Text = "左眼 已读 0";
            // 
            // grpR
            // 
            this.grpR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.grpR.Controls.Add(this._rightGrid);
            this.grpR.Controls.Add(this.lblRightProg);
            this.grpR.Location = new System.Drawing.Point(416, 70);
            this.grpR.Name = "grpR";
            this.grpR.Size = new System.Drawing.Size(392, 330);
            this.grpR.TabIndex = 2;
            this.grpR.TabStop = false;
            this.grpR.Text = "右眼二维码记录";
            // 
            // _rightGrid
            // 
            this._rightGrid.AllowUserToAddRows = false;
            this._rightGrid.AllowUserToDeleteRows = false;
            this._rightGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._rightGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._rightGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn7,
            this.colStaRight,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12});
            this._rightGrid.Location = new System.Drawing.Point(10, 25);
            this._rightGrid.Name = "_rightGrid";
            this._rightGrid.ReadOnly = true;
            this._rightGrid.RowHeadersVisible = false;
            this._rightGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._rightGrid.Size = new System.Drawing.Size(372, 270);
            this._rightGrid.TabIndex = 0;
            // 
            // lblRightProg
            // 
            this.lblRightProg.AutoSize = true;
            this.lblRightProg.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRightProg.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblRightProg.Location = new System.Drawing.Point(10, 330);
            this.lblRightProg.Name = "lblRightProg";
            this.lblRightProg.Size = new System.Drawing.Size(77, 19);
            this.lblRightProg.TabIndex = 1;
            this.lblRightProg.Text = "右眼 已读 0";
            // 
            // grpPair
            // 
            this.grpPair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpPair.Controls.Add(this.chkShieldMES);
            this.grpPair.Controls.Add(this.lblCurrentPair);
            this.grpPair.Controls.Add(this.lblGroup1);
            this.grpPair.Controls.Add(this.lblGroup2);
            this.grpPair.Controls.Add(this.lblTest2Station);
            this.grpPair.Controls.Add(this.txtTest2Station);
            this.grpPair.Controls.Add(this.lblTest2Sta);
            this.grpPair.Controls.Add(this.txtTest2Sta);
            this.grpPair.Controls.Add(this.lblTest2Lay);
            this.grpPair.Controls.Add(this.txtTest2Lay);
            this.grpPair.Controls.Add(this.lblTest2Hole);
            this.grpPair.Controls.Add(this.txtTest2Hole);
            this.grpPair.Controls.Add(this.lblTestStation);
            this.grpPair.Controls.Add(this.txtTestStation);
            this.grpPair.Controls.Add(this.txtTestSta);
            this.grpPair.Controls.Add(this.txtTestLay);
            this.grpPair.Controls.Add(this.txtTestHole);
            this.grpPair.Controls.Add(this.lblTestSta);
            this.grpPair.Controls.Add(this.lblTestLay);
            this.grpPair.Controls.Add(this.lblTestHole);
            this.grpPair.Controls.Add(this.btnTestPair);
            this.grpPair.Controls.Add(this.lblTestResult);
            this.grpPair.Location = new System.Drawing.Point(12, 410);
            this.grpPair.Name = "grpPair";
            this.grpPair.Size = new System.Drawing.Size(796, 144);
            this.grpPair.TabIndex = 3;
            this.grpPair.TabStop = false;
            this.grpPair.Text = "左右眼配对";
            // 
            // chkShieldMES
            // 
            this.chkShieldMES.AutoSize = true;
            this.chkShieldMES.Location = new System.Drawing.Point(430, 8);
            this.chkShieldMES.Name = "chkShieldMES";
            this.chkShieldMES.Size = new System.Drawing.Size(66, 16);
            this.chkShieldMES.TabIndex = 0;
            this.chkShieldMES.Text = "屏蔽MES";
            this.chkShieldMES.CheckedChanged += new System.EventHandler(this.chkShieldMES_CheckedChanged);
            // 
            // lblCurrentPair
            // 
            this.lblCurrentPair.AutoSize = true;
            this.lblCurrentPair.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPair.Location = new System.Drawing.Point(12, 16);
            this.lblCurrentPair.MaximumSize = new System.Drawing.Size(410, 0);
            this.lblCurrentPair.Name = "lblCurrentPair";
            this.lblCurrentPair.Size = new System.Drawing.Size(73, 17);
            this.lblCurrentPair.TabIndex = 1;
            this.lblCurrentPair.Text = "当前配对: --";
            // 
            // 
            // 
            // lblGroup1
            // 
            this.lblGroup1.AutoSize = true;
            this.lblGroup1.Location = new System.Drawing.Point(430, 32);
            this.lblGroup1.Name = "lblGroup1";
            this.lblGroup1.Size = new System.Drawing.Size(23, 12);
            this.lblGroup1.TabIndex = 0;
            this.lblGroup1.Text = "组1";
            // 
            // lblGroup2
            // 
            this.lblGroup2.AutoSize = true;
            this.lblGroup2.Location = new System.Drawing.Point(430, 58);
            this.lblGroup2.Name = "lblGroup2";
            this.lblGroup2.Size = new System.Drawing.Size(23, 12);
            this.lblGroup2.TabIndex = 0;
            this.lblGroup2.Text = "组2";
            // 
            // lblTest2Station
            // 
            this.lblTest2Station.AutoSize = true;
            this.lblTest2Station.Location = new System.Drawing.Point(456, 58);
            this.lblTest2Station.Name = "lblTest2Station";
            this.lblTest2Station.Size = new System.Drawing.Size(29, 12);
            this.lblTest2Station.TabIndex = 0;
            this.lblTest2Station.Text = "工位";
            // 
            // txtTest2Station
            // 
            this.txtTest2Station.Location = new System.Drawing.Point(487, 54);
            this.txtTest2Station.Name = "txtTest2Station";
            this.txtTest2Station.Size = new System.Drawing.Size(32, 21);
            this.txtTest2Station.TabIndex = 0;
            // 
            // lblTest2Sta
            // 
            this.lblTest2Sta.AutoSize = true;
            this.lblTest2Sta.Location = new System.Drawing.Point(523, 58);
            this.lblTest2Sta.Name = "lblTest2Sta";
            this.lblTest2Sta.Size = new System.Drawing.Size(17, 12);
            this.lblTest2Sta.TabIndex = 0;
            this.lblTest2Sta.Text = "层";
            // 
            // txtTest2Sta
            // 
            this.txtTest2Sta.Location = new System.Drawing.Point(542, 54);
            this.txtTest2Sta.Name = "txtTest2Sta";
            this.txtTest2Sta.Size = new System.Drawing.Size(32, 21);
            this.txtTest2Sta.TabIndex = 0;
            // 
            // lblTest2Lay
            // 
            this.lblTest2Lay.AutoSize = true;
            this.lblTest2Lay.Location = new System.Drawing.Point(578, 58);
            this.lblTest2Lay.Name = "lblTest2Lay";
            this.lblTest2Lay.Size = new System.Drawing.Size(17, 12);
            this.lblTest2Lay.TabIndex = 0;
            this.lblTest2Lay.Text = "行";
            // 
            // txtTest2Lay
            // 
            this.txtTest2Lay.Location = new System.Drawing.Point(597, 54);
            this.txtTest2Lay.Name = "txtTest2Lay";
            this.txtTest2Lay.Size = new System.Drawing.Size(32, 21);
            this.txtTest2Lay.TabIndex = 0;
            // 
            // lblTest2Hole
            // 
            this.lblTest2Hole.AutoSize = true;
            this.lblTest2Hole.Location = new System.Drawing.Point(633, 58);
            this.lblTest2Hole.Name = "lblTest2Hole";
            this.lblTest2Hole.Size = new System.Drawing.Size(17, 12);
            this.lblTest2Hole.TabIndex = 0;
            this.lblTest2Hole.Text = "列";
            // 
            // txtTest2Hole
            // 
            this.txtTest2Hole.Location = new System.Drawing.Point(652, 54);
            this.txtTest2Hole.Name = "txtTest2Hole";
            this.txtTest2Hole.Size = new System.Drawing.Size(32, 21);
            this.txtTest2Hole.TabIndex = 0;
            // lblTestStation
            // 
            this.lblTestStation.AutoSize = true;
            this.lblTestStation.Location = new System.Drawing.Point(456, 32);
            this.lblTestStation.Name = "lblTestStation";
            this.lblTestStation.Size = new System.Drawing.Size(29, 12);
            this.lblTestStation.TabIndex = 0;
            this.lblTestStation.Text = "工位";
            // 
            // txtTestStation
            // 
            this.txtTestStation.Location = new System.Drawing.Point(487, 28);
            this.txtTestStation.Name = "txtTestStation";
            this.txtTestStation.Size = new System.Drawing.Size(32, 21);
            this.txtTestStation.TabIndex = 1;
            // txtTestSta
            // 
            this.txtTestSta.Location = new System.Drawing.Point(542, 28);
            this.txtTestSta.Name = "txtTestSta";
            this.txtTestSta.Size = new System.Drawing.Size(32, 21);
            this.txtTestSta.TabIndex = 2;
            // 
            // txtTestLay
            // 
            this.txtTestLay.Location = new System.Drawing.Point(597, 28);
            this.txtTestLay.Name = "txtTestLay";
            this.txtTestLay.Size = new System.Drawing.Size(32, 21);
            this.txtTestLay.TabIndex = 3;
            // 
            // txtTestHole
            // 
            this.txtTestHole.Location = new System.Drawing.Point(652, 28);
            this.txtTestHole.Name = "txtTestHole";
            this.txtTestHole.Size = new System.Drawing.Size(32, 21);
            this.txtTestHole.TabIndex = 4;
            // 
            // lblTestSta
            // 
            this.lblTestSta.AutoSize = true;
            this.lblTestSta.Location = new System.Drawing.Point(523, 32);
            this.lblTestSta.Name = "lblTestSta";
            this.lblTestSta.Size = new System.Drawing.Size(41, 12);
            this.lblTestSta.TabIndex = 5;
            this.lblTestSta.Text = "层";
            // 
            // lblTestLay
            // 
            this.lblTestLay.AutoSize = true;
            this.lblTestLay.Location = new System.Drawing.Point(578, 32);
            this.lblTestLay.Name = "lblTestLay";
            this.lblTestLay.Size = new System.Drawing.Size(17, 12);
            this.lblTestLay.TabIndex = 6;
            this.lblTestLay.Text = "行";
            // 
            // lblTestHole
            // 
            this.lblTestHole.AutoSize = true;
            this.lblTestHole.Location = new System.Drawing.Point(633, 32);
            this.lblTestHole.Name = "lblTestHole";
            this.lblTestHole.Size = new System.Drawing.Size(17, 12);
            this.lblTestHole.TabIndex = 7;
            this.lblTestHole.Text = "列";
            // 
            // btnTestPair
            // 
            this.btnTestPair.Location = new System.Drawing.Point(690, 30);
            this.btnTestPair.Name = "btnTestPair";
            this.btnTestPair.Size = new System.Drawing.Size(96, 46);
            this.btnTestPair.TabIndex = 8;
            this.btnTestPair.Text = "手动配对";
            this.btnTestPair.Click += new System.EventHandler(this.btnTestPair_Click);
            // 
            // lblTestResult
            // 
            this.lblTestResult.AutoSize = true;
            this.lblTestResult.Location = new System.Drawing.Point(430, 84);
            this.lblTestResult.Name = "lblTestResult";
            this.lblTestResult.Size = new System.Drawing.Size(77, 12);
            this.lblTestResult.TabIndex = 9;
            this.lblTestResult.Text = "匹配右眼: --";
            // 
            // btnStart
            // 
            this.btnStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStart.Location = new System.Drawing.Point(12, 562);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 34);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "开始";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(130, 562);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(100, 34);
            this.btnStop.TabIndex = 5;
            this.btnStop.Text = "停止";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnLoadCsv
            // 
            this.btnLoadCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadCsv.Location = new System.Drawing.Point(250, 562);
            this.btnLoadCsv.Name = "btnLoadCsv";
            this.btnLoadCsv.Size = new System.Drawing.Size(110, 34);
            this.btnLoadCsv.TabIndex = 6;
            this.btnLoadCsv.Text = "加载CSV(测试)";
            this.btnLoadCsv.Click += new System.EventHandler(this.btnLoadCsv_Click);
            // 
            // btnPair
            // 
            this.btnPair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPair.Location = new System.Drawing.Point(510, 562);
            this.btnPair.Name = "btnPair";
            this.btnPair.Size = new System.Drawing.Size(110, 34);
            this.btnPair.TabIndex = 8;
            this.btnPair.Text = "一键配对";
            this.btnPair.Click += new System.EventHandler(this.btnPair_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClear.Location = new System.Drawing.Point(390, 562);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 34);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "清空显示+CSV";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(530, 572);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 12);
            this.lblStatus.TabIndex = 9;
            // 
            // grpLog
            // 
            this.grpLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Location = new System.Drawing.Point(831, 12);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(285, 584);
            this.grpLog.TabIndex = 10;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "日志";
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.ForeColor = System.Drawing.Color.White;
            this.txtLog.Location = new System.Drawing.Point(6, 20);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(273, 556);
            this.txtLog.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "序号";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 40;
            // 
            // 
            // colStaLeft
            // 
            this.colStaLeft.HeaderText = "工位";
            this.colStaLeft.Name = "colStaLeft";
            this.colStaLeft.ReadOnly = true;
            this.colStaLeft.Width = 50;
            // 
            // colStaRight
            // 
            this.colStaRight.HeaderText = "工位";
            this.colStaRight.Name = "colStaRight";
            this.colStaRight.ReadOnly = true;
            this.colStaRight.Width = 50;
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "层";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 45;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "行";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 40;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "列";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 45;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.HeaderText = "SN码";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dataGridViewTextBoxColumn6.HeaderText = "是否可配对";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 50;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "列";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 40;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "层";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 45;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "行";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 40;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.HeaderText = "列";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.Width = 45;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn11.HeaderText = "SN码";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dataGridViewTextBoxColumn12.HeaderText = "是否可配对";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            this.dataGridViewTextBoxColumn12.Width = 50;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1128, 700);
            this.Controls.Add(this.grpTop);
            this.Controls.Add(this.grpL);
            this.Controls.Add(this.grpR);
            this.Controls.Add(this.grpPair);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnLoadCsv);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnPair);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpLog);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "眼镜层/行/列二维码读取 (L1/L2/R1/R2)";
            this.grpTop.ResumeLayout(false);
            this.grpTop.PerformLayout();
            this.grpL.ResumeLayout(false);
            this.grpL.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._leftGrid)).EndInit();
            this.grpR.ResumeLayout(false);
            this.grpR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._rightGrid)).EndInit();
            this.grpPair.ResumeLayout(false);
            this.grpPair.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridViewTextBoxColumn colStaLeft, colStaRight;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
    }
}

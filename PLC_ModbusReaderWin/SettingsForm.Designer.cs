namespace PLC_ModbusReaderWin
{
    partial class SettingsForm
    {
        /// <summary>设计器生成的控件都声明在这里，可在 VS 设计视图中直接拖拽调整。</summary>
        private System.ComponentModel.IContainer components = null;

        private PLC_ModbusReaderWin.TechGroup grpConn, grpMes, grpL1, grpL2, grpR1, grpR2;
        private System.Windows.Forms.TextBox txtIp, txtPort, txtUnit;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Label lblIp, lblPort, lblUnit, lblInterval;
        private System.Windows.Forms.CheckBox chkSnSwapBytes;
        private System.Windows.Forms.Label lblPairAllDone;
        private System.Windows.Forms.TextBox txtPairAllDone;
        private System.Windows.Forms.TextBox txtL1Trigger, txtL1Ceng, txtL1Hang, txtL1Lie, txtL1SnAddr, txtL1SnCount;
        private System.Windows.Forms.Label lblL1Trigger, lblL1Ceng, lblL1Hang, lblL1Lie, lblL1SnAddr, lblL1SnCount;
        private System.Windows.Forms.TextBox txtR1Trigger, txtR1Ceng, txtR1Hang, txtR1Lie, txtR1SnAddr, txtR1SnCount;
        private System.Windows.Forms.Label lblR1Trigger, lblR1Ceng, lblR1Hang, lblR1Lie, lblR1SnAddr, lblR1SnCount;
        private System.Windows.Forms.TextBox txtL2Trigger, txtL2Ceng, txtL2Hang, txtL2Lie, txtL2SnAddr, txtL2SnCount;
        private System.Windows.Forms.Label lblL2Trigger, lblL2Ceng, lblL2Hang, lblL2Lie, lblL2SnAddr, lblL2SnCount;
        private System.Windows.Forms.TextBox txtR2Trigger, txtR2Ceng, txtR2Hang, txtR2Lie, txtR2SnAddr, txtR2SnCount;
        private System.Windows.Forms.Label lblR2Trigger, lblR2Ceng, lblR2Hang, lblR2Lie, lblR2SnAddr, lblR2SnCount;
        private PLC_ModbusReaderWin.TechGroup grpPair;
        private System.Windows.Forms.TextBox txtPairTrigger, txtStatTrigger, txtDoneTrigger, txtKeySta1, txtKeyCeng, txtKeyHang, txtKeyLie, txtKeySta2, txtKey2Ceng, txtKey2Hang, txtKey2Lie, txtPairTotalAddr, txtPairUnpairedAddr, txtROutStation, txtROutCeng, txtROutHang, txtROutLie, txtROutSn, txtROut2Station, txtROut2Ceng, txtROut2Hang, txtROut2Lie, txtROut2Sn;
        private System.Windows.Forms.Label lblPairTrig, lblStatTrig, lblDoneTrig, lblKeySta1, lblKeyCeng, lblKeyHang, lblKeyLie, lblKeySta2, lblKey2Ceng, lblKey2Hang, lblKey2Lie, lblPairTotalAddr, lblPairUnpairedAddr, lblROutStation, lblROutCeng, lblROutHang, lblROutLie, lblROutSn, lblROut2Station, lblROut2Ceng, lblROut2Hang, lblROut2Lie, lblROut2Sn, lblPairTip, lblROutTip, lblROut2Tip;
        private System.Windows.Forms.TextBox txtL1Done, txtL2Done, txtR1Done, txtR2Done;
        private System.Windows.Forms.Label lblL1Done, lblL2Done, lblR1Done, lblR2Done;
        private System.Windows.Forms.TextBox txtLOutSn1, txtLOutSn2;
        private System.Windows.Forms.Label lblLOutSn1, lblLOutSn2;
        private System.Windows.Forms.Button btnOk, btnCancel, btnChangePwd;
        private System.Windows.Forms.TextBox txtMesUrl;
        private System.Windows.Forms.Label lblMesUrl;
        private System.Windows.Forms.Button btnMesSetting;
        private PLC_ModbusReaderWin.TechGroup grpRes;
        private System.Windows.Forms.TextBox txtResL1, txtResL2, txtResR1, txtResR2, txtResRows, txtResCols;
        private System.Windows.Forms.Label lblResL1, lblResL2, lblResR1, lblResR2, lblResRows, lblResCols, lblResTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpConn = new PLC_ModbusReaderWin.TechGroup();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblIp = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblInterval = new System.Windows.Forms.Label();
            this.chkSnSwapBytes = new System.Windows.Forms.CheckBox();
            this.lblPairAllDone = new System.Windows.Forms.Label();
            this.txtPairAllDone = new System.Windows.Forms.TextBox();
            this.grpL1 = new PLC_ModbusReaderWin.TechGroup();
            this.txtL1Trigger = new System.Windows.Forms.TextBox();
            this.txtL1Ceng = new System.Windows.Forms.TextBox();
            this.txtL1Hang = new System.Windows.Forms.TextBox();
            this.txtL1Lie = new System.Windows.Forms.TextBox();
            this.txtL1SnAddr = new System.Windows.Forms.TextBox();
            this.txtL1SnCount = new System.Windows.Forms.TextBox();
            this.lblL1Done = new System.Windows.Forms.Label();
            this.txtL1Done = new System.Windows.Forms.TextBox();
            this.lblL1Trigger = new System.Windows.Forms.Label();
            this.lblL1Ceng = new System.Windows.Forms.Label();
            this.lblL1Hang = new System.Windows.Forms.Label();
            this.lblL1Lie = new System.Windows.Forms.Label();
            this.lblL1SnAddr = new System.Windows.Forms.Label();
            this.lblL1SnCount = new System.Windows.Forms.Label();
            this.lblL2Done = new System.Windows.Forms.Label();
            this.txtL2Done = new System.Windows.Forms.TextBox();
            this.lblR1Done = new System.Windows.Forms.Label();
            this.txtR1Done = new System.Windows.Forms.TextBox();
            this.lblR2Done = new System.Windows.Forms.Label();
            this.txtR2Done = new System.Windows.Forms.TextBox();
            this.grpR1 = new PLC_ModbusReaderWin.TechGroup();
            this.txtR1Trigger = new System.Windows.Forms.TextBox();
            this.txtR1Ceng = new System.Windows.Forms.TextBox();
            this.txtR1Hang = new System.Windows.Forms.TextBox();
            this.txtR1Lie = new System.Windows.Forms.TextBox();
            this.txtR1SnAddr = new System.Windows.Forms.TextBox();
            this.txtR1SnCount = new System.Windows.Forms.TextBox();
            this.lblR1Trigger = new System.Windows.Forms.Label();
            this.lblR1Ceng = new System.Windows.Forms.Label();
            this.lblR1Hang = new System.Windows.Forms.Label();
            this.lblR1Lie = new System.Windows.Forms.Label();
            this.lblR1SnAddr = new System.Windows.Forms.Label();
            this.lblR1SnCount = new System.Windows.Forms.Label();
            this.grpL2 = new PLC_ModbusReaderWin.TechGroup();
            this.txtL2Trigger = new System.Windows.Forms.TextBox();
            this.txtL2Ceng = new System.Windows.Forms.TextBox();
            this.txtL2Hang = new System.Windows.Forms.TextBox();
            this.txtL2Lie = new System.Windows.Forms.TextBox();
            this.txtL2SnAddr = new System.Windows.Forms.TextBox();
            this.txtL2SnCount = new System.Windows.Forms.TextBox();
            this.lblL2Trigger = new System.Windows.Forms.Label();
            this.lblL2Ceng = new System.Windows.Forms.Label();
            this.lblL2Hang = new System.Windows.Forms.Label();
            this.lblL2Lie = new System.Windows.Forms.Label();
            this.lblL2SnAddr = new System.Windows.Forms.Label();
            this.lblL2SnCount = new System.Windows.Forms.Label();
            this.grpR2 = new PLC_ModbusReaderWin.TechGroup();
            this.txtR2Trigger = new System.Windows.Forms.TextBox();
            this.txtR2Ceng = new System.Windows.Forms.TextBox();
            this.txtR2Hang = new System.Windows.Forms.TextBox();
            this.txtR2Lie = new System.Windows.Forms.TextBox();
            this.txtR2SnAddr = new System.Windows.Forms.TextBox();
            this.txtR2SnCount = new System.Windows.Forms.TextBox();
            this.lblR2Trigger = new System.Windows.Forms.Label();
            this.lblR2Ceng = new System.Windows.Forms.Label();
            this.lblR2Hang = new System.Windows.Forms.Label();
            this.lblR2Lie = new System.Windows.Forms.Label();
            this.lblR2SnAddr = new System.Windows.Forms.Label();
            this.lblR2SnCount = new System.Windows.Forms.Label();
            this.grpPair = new PLC_ModbusReaderWin.TechGroup();
            this.lblPairTrig = new System.Windows.Forms.Label();
            this.txtPairTrigger = new System.Windows.Forms.TextBox();
            this.lblStatTrig = new System.Windows.Forms.Label();
            this.txtStatTrigger = new System.Windows.Forms.TextBox();
            this.lblDoneTrig = new System.Windows.Forms.Label();
            this.txtDoneTrigger = new System.Windows.Forms.TextBox();
            this.lblKeySta1 = new System.Windows.Forms.Label();
            this.txtKeySta1 = new System.Windows.Forms.TextBox();
            this.lblKeyCeng = new System.Windows.Forms.Label();
            this.txtKeyCeng = new System.Windows.Forms.TextBox();
            this.lblKeyHang = new System.Windows.Forms.Label();
            this.txtKeyHang = new System.Windows.Forms.TextBox();
            this.lblKeyLie = new System.Windows.Forms.Label();
            this.txtKeyLie = new System.Windows.Forms.TextBox();
            this.lblPairTotalAddr = new System.Windows.Forms.Label();
            this.txtPairTotalAddr = new System.Windows.Forms.TextBox();
            this.lblPairUnpairedAddr = new System.Windows.Forms.Label();
            this.txtPairUnpairedAddr = new System.Windows.Forms.TextBox();
            this.lblROutStation = new System.Windows.Forms.Label();
            this.txtROutStation = new System.Windows.Forms.TextBox();
            this.lblROutCeng = new System.Windows.Forms.Label();
            this.txtROutCeng = new System.Windows.Forms.TextBox();
            this.lblROutHang = new System.Windows.Forms.Label();
            this.txtROutHang = new System.Windows.Forms.TextBox();
            this.lblROutLie = new System.Windows.Forms.Label();
            this.txtROutLie = new System.Windows.Forms.TextBox();
            this.lblROutSn = new System.Windows.Forms.Label();
            this.txtROutSn = new System.Windows.Forms.TextBox();
            this.lblPairTip = new System.Windows.Forms.Label();
            this.lblROutTip = new System.Windows.Forms.Label();
            this.lblKeySta2 = new System.Windows.Forms.Label();
            this.txtKeySta2 = new System.Windows.Forms.TextBox();
            this.lblKey2Ceng = new System.Windows.Forms.Label();
            this.txtKey2Ceng = new System.Windows.Forms.TextBox();
            this.lblKey2Hang = new System.Windows.Forms.Label();
            this.txtKey2Hang = new System.Windows.Forms.TextBox();
            this.lblKey2Lie = new System.Windows.Forms.Label();
            this.txtKey2Lie = new System.Windows.Forms.TextBox();
            this.lblROut2Tip = new System.Windows.Forms.Label();
            this.lblROut2Station = new System.Windows.Forms.Label();
            this.txtROut2Station = new System.Windows.Forms.TextBox();
            this.lblROut2Ceng = new System.Windows.Forms.Label();
            this.txtROut2Ceng = new System.Windows.Forms.TextBox();
            this.lblROut2Hang = new System.Windows.Forms.Label();
            this.txtROut2Hang = new System.Windows.Forms.TextBox();
            this.lblROut2Lie = new System.Windows.Forms.Label();
            this.txtROut2Lie = new System.Windows.Forms.TextBox();
            this.lblROut2Sn = new System.Windows.Forms.Label();
            this.lblLOutSn1 = new System.Windows.Forms.Label();
            this.txtLOutSn1 = new System.Windows.Forms.TextBox();
            this.lblLOutSn2 = new System.Windows.Forms.Label();
            this.txtLOutSn2 = new System.Windows.Forms.TextBox();
            this.txtROut2Sn = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnChangePwd = new System.Windows.Forms.Button();
            this.grpMes = new PLC_ModbusReaderWin.TechGroup();
            this.btnMesSetting = new System.Windows.Forms.Button();
            this.lblMesUrl = new System.Windows.Forms.Label();
            this.grpRes = new PLC_ModbusReaderWin.TechGroup();
            this.lblResTip = new System.Windows.Forms.Label();
            this.txtResCols = new System.Windows.Forms.TextBox();
            this.lblResCols = new System.Windows.Forms.Label();
            this.txtResRows = new System.Windows.Forms.TextBox();
            this.lblResRows = new System.Windows.Forms.Label();
            this.txtResR2 = new System.Windows.Forms.TextBox();
            this.lblResR2 = new System.Windows.Forms.Label();
            this.txtResR1 = new System.Windows.Forms.TextBox();
            this.lblResR1 = new System.Windows.Forms.Label();
            this.txtResL2 = new System.Windows.Forms.TextBox();
            this.lblResL2 = new System.Windows.Forms.Label();
            this.txtResL1 = new System.Windows.Forms.TextBox();
            this.lblResL1 = new System.Windows.Forms.Label();
            this.txtMesUrl = new System.Windows.Forms.TextBox();
            this.grpConn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.grpL1.SuspendLayout();
            this.grpR1.SuspendLayout();
            this.grpL2.SuspendLayout();
            this.grpR2.SuspendLayout();
            this.grpPair.SuspendLayout();
            this.grpMes.SuspendLayout();
            this.grpRes.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpConn
            // 
            this.grpConn.Controls.Add(this.txtIp);
            this.grpConn.Controls.Add(this.txtPort);
            this.grpConn.Controls.Add(this.txtUnit);
            this.grpConn.Controls.Add(this.numInterval);
            this.grpConn.Controls.Add(this.lblIp);
            this.grpConn.Controls.Add(this.lblPort);
            this.grpConn.Controls.Add(this.lblUnit);
            this.grpConn.Controls.Add(this.lblInterval);
            this.grpConn.Controls.Add(this.chkSnSwapBytes);
            this.grpConn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpConn.Location = new System.Drawing.Point(12, 10);
            this.grpConn.Name = "grpConn";
            this.grpConn.Size = new System.Drawing.Size(576, 84);
            this.grpConn.TabIndex = 0;
            this.grpConn.TabStop = false;
            this.grpConn.Text = "PLC 连接";
            // 
            // txtIp
            // 
            this.txtIp.Location = new System.Drawing.Point(90, 22);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(130, 23);
            this.txtIp.TabIndex = 0;
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(300, 22);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(60, 23);
            this.txtPort.TabIndex = 1;
            // 
            // txtUnit
            // 
            this.txtUnit.Location = new System.Drawing.Point(440, 22);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(50, 23);
            this.txtUnit.TabIndex = 2;
            // 
            // numInterval
            // 
            this.numInterval.Location = new System.Drawing.Point(100, 54);
            this.numInterval.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(80, 23);
            this.numInterval.TabIndex = 3;
            this.numInterval.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // lblIp
            // 
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new System.Drawing.Point(12, 24);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(47, 17);
            this.lblIp.TabIndex = 4;
            this.lblIp.Text = "PLC IP";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(250, 24);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(32, 17);
            this.lblPort.TabIndex = 5;
            this.lblPort.Text = "端口";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(390, 24);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(32, 17);
            this.lblUnit.TabIndex = 6;
            this.lblUnit.Text = "站号";
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(12, 56);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(74, 17);
            this.lblInterval.TabIndex = 7;
            this.lblInterval.Text = "轮询间隔ms";
            // 
            // chkSnSwapBytes
            // 
            this.chkSnSwapBytes.AutoSize = true;
            this.chkSnSwapBytes.Location = new System.Drawing.Point(200, 55);
            this.chkSnSwapBytes.Name = "chkSnSwapBytes";
            this.chkSnSwapBytes.Size = new System.Drawing.Size(192, 21);
            this.chkSnSwapBytes.TabIndex = 0;
            this.chkSnSwapBytes.Text = "SN 低字节在前（交换高低位）";
            this.chkSnSwapBytes.UseVisualStyleBackColor = true;
            // 
            // lblPairAllDone
            // 
            this.lblPairAllDone.AutoSize = true;
            this.lblPairAllDone.Location = new System.Drawing.Point(532, 84);
            this.lblPairAllDone.Name = "lblPairAllDone";
            this.lblPairAllDone.Size = new System.Drawing.Size(80, 17);
            this.lblPairAllDone.TabIndex = 0;
            this.lblPairAllDone.Text = "一键配对完成";
            // 
            // txtPairAllDone
            // 
            this.txtPairAllDone.Location = new System.Drawing.Point(615, 82);
            this.txtPairAllDone.Name = "txtPairAllDone";
            this.txtPairAllDone.Size = new System.Drawing.Size(60, 23);
            this.txtPairAllDone.TabIndex = 0;
            // 
            // grpL1
            // 
            this.grpL1.Controls.Add(this.txtL1Trigger);
            this.grpL1.Controls.Add(this.txtL1Ceng);
            this.grpL1.Controls.Add(this.txtL1Hang);
            this.grpL1.Controls.Add(this.txtL1Lie);
            this.grpL1.Controls.Add(this.txtL1SnAddr);
            this.grpL1.Controls.Add(this.txtL1SnCount);
            this.grpL1.Controls.Add(this.lblL1Done);
            this.grpL1.Controls.Add(this.txtL1Done);
            this.grpL1.Controls.Add(this.lblL1Trigger);
            this.grpL1.Controls.Add(this.lblL1Ceng);
            this.grpL1.Controls.Add(this.lblL1Hang);
            this.grpL1.Controls.Add(this.lblL1Lie);
            this.grpL1.Controls.Add(this.lblL1SnAddr);
            this.grpL1.Controls.Add(this.lblL1SnCount);
            this.grpL1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpL1.Location = new System.Drawing.Point(12, 100);
            this.grpL1.Name = "grpL1";
            this.grpL1.Size = new System.Drawing.Size(345, 128);
            this.grpL1.TabIndex = 1;
            this.grpL1.TabStop = false;
            this.grpL1.Text = "L1 工位地址";
            // 
            // txtL1Trigger
            // 
            this.txtL1Trigger.Location = new System.Drawing.Point(90, 22);
            this.txtL1Trigger.Name = "txtL1Trigger";
            this.txtL1Trigger.Size = new System.Drawing.Size(70, 23);
            this.txtL1Trigger.TabIndex = 0;
            // 
            // txtL1Ceng
            // 
            this.txtL1Ceng.Location = new System.Drawing.Point(255, 22);
            this.txtL1Ceng.Name = "txtL1Ceng";
            this.txtL1Ceng.Size = new System.Drawing.Size(70, 23);
            this.txtL1Ceng.TabIndex = 1;
            // 
            // txtL1Hang
            // 
            this.txtL1Hang.Location = new System.Drawing.Point(90, 48);
            this.txtL1Hang.Name = "txtL1Hang";
            this.txtL1Hang.Size = new System.Drawing.Size(70, 23);
            this.txtL1Hang.TabIndex = 2;
            // 
            // txtL1Lie
            // 
            this.txtL1Lie.Location = new System.Drawing.Point(255, 48);
            this.txtL1Lie.Name = "txtL1Lie";
            this.txtL1Lie.Size = new System.Drawing.Size(70, 23);
            this.txtL1Lie.TabIndex = 3;
            // 
            // txtL1SnAddr
            // 
            this.txtL1SnAddr.Location = new System.Drawing.Point(104, 74);
            this.txtL1SnAddr.Name = "txtL1SnAddr";
            this.txtL1SnAddr.Size = new System.Drawing.Size(70, 23);
            this.txtL1SnAddr.TabIndex = 4;
            // 
            // txtL1SnCount
            // 
            this.txtL1SnCount.Location = new System.Drawing.Point(255, 74);
            this.txtL1SnCount.Name = "txtL1SnCount";
            this.txtL1SnCount.Size = new System.Drawing.Size(70, 23);
            this.txtL1SnCount.TabIndex = 5;
            // 
            // lblL1Done
            // 
            this.lblL1Done.AutoSize = true;
            this.lblL1Done.Location = new System.Drawing.Point(12, 102);
            this.lblL1Done.Name = "lblL1Done";
            this.lblL1Done.Size = new System.Drawing.Size(80, 17);
            this.lblL1Done.TabIndex = 0;
            this.lblL1Done.Text = "完成信号地址";
            // 
            // txtL1Done
            // 
            this.txtL1Done.Location = new System.Drawing.Point(104, 100);
            this.txtL1Done.Name = "txtL1Done";
            this.txtL1Done.Size = new System.Drawing.Size(70, 23);
            this.txtL1Done.TabIndex = 0;
            // 
            // lblL1Trigger
            // 
            this.lblL1Trigger.AutoSize = true;
            this.lblL1Trigger.Location = new System.Drawing.Point(12, 22);
            this.lblL1Trigger.Name = "lblL1Trigger";
            this.lblL1Trigger.Size = new System.Drawing.Size(56, 17);
            this.lblL1Trigger.TabIndex = 10;
            this.lblL1Trigger.Text = "触发地址";
            // 
            // lblL1Ceng
            // 
            this.lblL1Ceng.AutoSize = true;
            this.lblL1Ceng.Location = new System.Drawing.Point(180, 22);
            this.lblL1Ceng.Name = "lblL1Ceng";
            this.lblL1Ceng.Size = new System.Drawing.Size(44, 17);
            this.lblL1Ceng.TabIndex = 11;
            this.lblL1Ceng.Text = "层地址";
            // 
            // lblL1Hang
            // 
            this.lblL1Hang.AutoSize = true;
            this.lblL1Hang.Location = new System.Drawing.Point(12, 48);
            this.lblL1Hang.Name = "lblL1Hang";
            this.lblL1Hang.Size = new System.Drawing.Size(44, 17);
            this.lblL1Hang.TabIndex = 12;
            this.lblL1Hang.Text = "行地址";
            // 
            // lblL1Lie
            // 
            this.lblL1Lie.AutoSize = true;
            this.lblL1Lie.Location = new System.Drawing.Point(180, 48);
            this.lblL1Lie.Name = "lblL1Lie";
            this.lblL1Lie.Size = new System.Drawing.Size(44, 17);
            this.lblL1Lie.TabIndex = 13;
            this.lblL1Lie.Text = "列地址";
            // 
            // lblL1SnAddr
            // 
            this.lblL1SnAddr.AutoSize = true;
            this.lblL1SnAddr.Location = new System.Drawing.Point(12, 74);
            this.lblL1SnAddr.Name = "lblL1SnAddr";
            this.lblL1SnAddr.Size = new System.Drawing.Size(92, 17);
            this.lblL1SnAddr.TabIndex = 14;
            this.lblL1SnAddr.Text = "二维码起始地址";
            // 
            // lblL1SnCount
            // 
            this.lblL1SnCount.AutoSize = true;
            this.lblL1SnCount.Location = new System.Drawing.Point(180, 74);
            this.lblL1SnCount.Name = "lblL1SnCount";
            this.lblL1SnCount.Size = new System.Drawing.Size(56, 17);
            this.lblL1SnCount.TabIndex = 15;
            this.lblL1SnCount.Text = "寄存器数";
            // 
            // lblL2Done
            // 
            this.lblL2Done.AutoSize = true;
            this.lblL2Done.Location = new System.Drawing.Point(12, 102);
            this.lblL2Done.Name = "lblL2Done";
            this.lblL2Done.Size = new System.Drawing.Size(80, 17);
            this.lblL2Done.TabIndex = 0;
            this.lblL2Done.Text = "完成信号地址";
            // 
            // txtL2Done
            // 
            this.txtL2Done.Location = new System.Drawing.Point(104, 100);
            this.txtL2Done.Name = "txtL2Done";
            this.txtL2Done.Size = new System.Drawing.Size(70, 23);
            this.txtL2Done.TabIndex = 0;
            // 
            // lblR1Done
            // 
            this.lblR1Done.AutoSize = true;
            this.lblR1Done.Location = new System.Drawing.Point(12, 102);
            this.lblR1Done.Name = "lblR1Done";
            this.lblR1Done.Size = new System.Drawing.Size(80, 17);
            this.lblR1Done.TabIndex = 0;
            this.lblR1Done.Text = "完成信号地址";
            // 
            // txtR1Done
            // 
            this.txtR1Done.Location = new System.Drawing.Point(104, 100);
            this.txtR1Done.Name = "txtR1Done";
            this.txtR1Done.Size = new System.Drawing.Size(70, 23);
            this.txtR1Done.TabIndex = 0;
            // 
            // lblR2Done
            // 
            this.lblR2Done.AutoSize = true;
            this.lblR2Done.Location = new System.Drawing.Point(12, 102);
            this.lblR2Done.Name = "lblR2Done";
            this.lblR2Done.Size = new System.Drawing.Size(80, 17);
            this.lblR2Done.TabIndex = 0;
            this.lblR2Done.Text = "完成信号地址";
            // 
            // txtR2Done
            // 
            this.txtR2Done.Location = new System.Drawing.Point(104, 100);
            this.txtR2Done.Name = "txtR2Done";
            this.txtR2Done.Size = new System.Drawing.Size(70, 23);
            this.txtR2Done.TabIndex = 0;
            // 
            // grpR1
            // 
            this.grpR1.Controls.Add(this.txtR1Trigger);
            this.grpR1.Controls.Add(this.txtR1Ceng);
            this.grpR1.Controls.Add(this.txtR1Hang);
            this.grpR1.Controls.Add(this.txtR1Lie);
            this.grpR1.Controls.Add(this.txtR1SnAddr);
            this.grpR1.Controls.Add(this.txtR1SnCount);
            this.grpR1.Controls.Add(this.lblR1Done);
            this.grpR1.Controls.Add(this.txtR1Done);
            this.grpR1.Controls.Add(this.lblR1Trigger);
            this.grpR1.Controls.Add(this.lblR1Ceng);
            this.grpR1.Controls.Add(this.lblR1Hang);
            this.grpR1.Controls.Add(this.lblR1Lie);
            this.grpR1.Controls.Add(this.lblR1SnAddr);
            this.grpR1.Controls.Add(this.lblR1SnCount);
            this.grpR1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpR1.Location = new System.Drawing.Point(363, 100);
            this.grpR1.Name = "grpR1";
            this.grpR1.Size = new System.Drawing.Size(340, 128);
            this.grpR1.TabIndex = 2;
            this.grpR1.TabStop = false;
            this.grpR1.Text = "R1 工位地址";
            // 
            // txtR1Trigger
            // 
            this.txtR1Trigger.Location = new System.Drawing.Point(90, 22);
            this.txtR1Trigger.Name = "txtR1Trigger";
            this.txtR1Trigger.Size = new System.Drawing.Size(70, 23);
            this.txtR1Trigger.TabIndex = 0;
            // 
            // txtR1Ceng
            // 
            this.txtR1Ceng.Location = new System.Drawing.Point(255, 22);
            this.txtR1Ceng.Name = "txtR1Ceng";
            this.txtR1Ceng.Size = new System.Drawing.Size(70, 23);
            this.txtR1Ceng.TabIndex = 1;
            // 
            // txtR1Hang
            // 
            this.txtR1Hang.Location = new System.Drawing.Point(90, 48);
            this.txtR1Hang.Name = "txtR1Hang";
            this.txtR1Hang.Size = new System.Drawing.Size(70, 23);
            this.txtR1Hang.TabIndex = 2;
            // 
            // txtR1Lie
            // 
            this.txtR1Lie.Location = new System.Drawing.Point(255, 48);
            this.txtR1Lie.Name = "txtR1Lie";
            this.txtR1Lie.Size = new System.Drawing.Size(70, 23);
            this.txtR1Lie.TabIndex = 3;
            // 
            // txtR1SnAddr
            // 
            this.txtR1SnAddr.Location = new System.Drawing.Point(104, 74);
            this.txtR1SnAddr.Name = "txtR1SnAddr";
            this.txtR1SnAddr.Size = new System.Drawing.Size(70, 23);
            this.txtR1SnAddr.TabIndex = 4;
            // 
            // txtR1SnCount
            // 
            this.txtR1SnCount.Location = new System.Drawing.Point(255, 74);
            this.txtR1SnCount.Name = "txtR1SnCount";
            this.txtR1SnCount.Size = new System.Drawing.Size(70, 23);
            this.txtR1SnCount.TabIndex = 5;
            // 
            // lblR1Trigger
            // 
            this.lblR1Trigger.AutoSize = true;
            this.lblR1Trigger.Location = new System.Drawing.Point(12, 22);
            this.lblR1Trigger.Name = "lblR1Trigger";
            this.lblR1Trigger.Size = new System.Drawing.Size(56, 17);
            this.lblR1Trigger.TabIndex = 10;
            this.lblR1Trigger.Text = "触发地址";
            // 
            // lblR1Ceng
            // 
            this.lblR1Ceng.AutoSize = true;
            this.lblR1Ceng.Location = new System.Drawing.Point(180, 22);
            this.lblR1Ceng.Name = "lblR1Ceng";
            this.lblR1Ceng.Size = new System.Drawing.Size(44, 17);
            this.lblR1Ceng.TabIndex = 11;
            this.lblR1Ceng.Text = "层地址";
            // 
            // lblR1Hang
            // 
            this.lblR1Hang.AutoSize = true;
            this.lblR1Hang.Location = new System.Drawing.Point(12, 48);
            this.lblR1Hang.Name = "lblR1Hang";
            this.lblR1Hang.Size = new System.Drawing.Size(44, 17);
            this.lblR1Hang.TabIndex = 12;
            this.lblR1Hang.Text = "行地址";
            // 
            // lblR1Lie
            // 
            this.lblR1Lie.AutoSize = true;
            this.lblR1Lie.Location = new System.Drawing.Point(180, 48);
            this.lblR1Lie.Name = "lblR1Lie";
            this.lblR1Lie.Size = new System.Drawing.Size(44, 17);
            this.lblR1Lie.TabIndex = 13;
            this.lblR1Lie.Text = "列地址";
            // 
            // lblR1SnAddr
            // 
            this.lblR1SnAddr.AutoSize = true;
            this.lblR1SnAddr.Location = new System.Drawing.Point(12, 74);
            this.lblR1SnAddr.Name = "lblR1SnAddr";
            this.lblR1SnAddr.Size = new System.Drawing.Size(92, 17);
            this.lblR1SnAddr.TabIndex = 14;
            this.lblR1SnAddr.Text = "二维码起始地址";
            // 
            // lblR1SnCount
            // 
            this.lblR1SnCount.AutoSize = true;
            this.lblR1SnCount.Location = new System.Drawing.Point(180, 74);
            this.lblR1SnCount.Name = "lblR1SnCount";
            this.lblR1SnCount.Size = new System.Drawing.Size(56, 17);
            this.lblR1SnCount.TabIndex = 15;
            this.lblR1SnCount.Text = "寄存器数";
            // 
            // grpL2
            // 
            this.grpL2.Controls.Add(this.txtL2Trigger);
            this.grpL2.Controls.Add(this.txtL2Ceng);
            this.grpL2.Controls.Add(this.txtL2Hang);
            this.grpL2.Controls.Add(this.txtL2Lie);
            this.grpL2.Controls.Add(this.txtL2SnAddr);
            this.grpL2.Controls.Add(this.txtL2SnCount);
            this.grpL2.Controls.Add(this.lblL2Done);
            this.grpL2.Controls.Add(this.txtL2Done);
            this.grpL2.Controls.Add(this.lblL2Trigger);
            this.grpL2.Controls.Add(this.lblL2Ceng);
            this.grpL2.Controls.Add(this.lblL2Hang);
            this.grpL2.Controls.Add(this.lblL2Lie);
            this.grpL2.Controls.Add(this.lblL2SnAddr);
            this.grpL2.Controls.Add(this.lblL2SnCount);
            this.grpL2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpL2.Location = new System.Drawing.Point(12, 234);
            this.grpL2.Name = "grpL2";
            this.grpL2.Size = new System.Drawing.Size(345, 128);
            this.grpL2.TabIndex = 3;
            this.grpL2.TabStop = false;
            this.grpL2.Text = "L2 工位地址";
            // 
            // txtL2Trigger
            // 
            this.txtL2Trigger.Location = new System.Drawing.Point(90, 22);
            this.txtL2Trigger.Name = "txtL2Trigger";
            this.txtL2Trigger.Size = new System.Drawing.Size(70, 23);
            this.txtL2Trigger.TabIndex = 0;
            // 
            // txtL2Ceng
            // 
            this.txtL2Ceng.Location = new System.Drawing.Point(255, 22);
            this.txtL2Ceng.Name = "txtL2Ceng";
            this.txtL2Ceng.Size = new System.Drawing.Size(70, 23);
            this.txtL2Ceng.TabIndex = 1;
            // 
            // txtL2Hang
            // 
            this.txtL2Hang.Location = new System.Drawing.Point(90, 48);
            this.txtL2Hang.Name = "txtL2Hang";
            this.txtL2Hang.Size = new System.Drawing.Size(70, 23);
            this.txtL2Hang.TabIndex = 2;
            // 
            // txtL2Lie
            // 
            this.txtL2Lie.Location = new System.Drawing.Point(255, 48);
            this.txtL2Lie.Name = "txtL2Lie";
            this.txtL2Lie.Size = new System.Drawing.Size(70, 23);
            this.txtL2Lie.TabIndex = 3;
            // 
            // txtL2SnAddr
            // 
            this.txtL2SnAddr.Location = new System.Drawing.Point(104, 74);
            this.txtL2SnAddr.Name = "txtL2SnAddr";
            this.txtL2SnAddr.Size = new System.Drawing.Size(70, 23);
            this.txtL2SnAddr.TabIndex = 4;
            // 
            // txtL2SnCount
            // 
            this.txtL2SnCount.Location = new System.Drawing.Point(255, 74);
            this.txtL2SnCount.Name = "txtL2SnCount";
            this.txtL2SnCount.Size = new System.Drawing.Size(70, 23);
            this.txtL2SnCount.TabIndex = 5;
            // 
            // lblL2Trigger
            // 
            this.lblL2Trigger.AutoSize = true;
            this.lblL2Trigger.Location = new System.Drawing.Point(12, 22);
            this.lblL2Trigger.Name = "lblL2Trigger";
            this.lblL2Trigger.Size = new System.Drawing.Size(56, 17);
            this.lblL2Trigger.TabIndex = 10;
            this.lblL2Trigger.Text = "触发地址";
            // 
            // lblL2Ceng
            // 
            this.lblL2Ceng.AutoSize = true;
            this.lblL2Ceng.Location = new System.Drawing.Point(180, 22);
            this.lblL2Ceng.Name = "lblL2Ceng";
            this.lblL2Ceng.Size = new System.Drawing.Size(44, 17);
            this.lblL2Ceng.TabIndex = 11;
            this.lblL2Ceng.Text = "层地址";
            // 
            // lblL2Hang
            // 
            this.lblL2Hang.AutoSize = true;
            this.lblL2Hang.Location = new System.Drawing.Point(12, 48);
            this.lblL2Hang.Name = "lblL2Hang";
            this.lblL2Hang.Size = new System.Drawing.Size(44, 17);
            this.lblL2Hang.TabIndex = 12;
            this.lblL2Hang.Text = "行地址";
            // 
            // lblL2Lie
            // 
            this.lblL2Lie.AutoSize = true;
            this.lblL2Lie.Location = new System.Drawing.Point(180, 48);
            this.lblL2Lie.Name = "lblL2Lie";
            this.lblL2Lie.Size = new System.Drawing.Size(44, 17);
            this.lblL2Lie.TabIndex = 13;
            this.lblL2Lie.Text = "列地址";
            // 
            // lblL2SnAddr
            // 
            this.lblL2SnAddr.AutoSize = true;
            this.lblL2SnAddr.Location = new System.Drawing.Point(12, 74);
            this.lblL2SnAddr.Name = "lblL2SnAddr";
            this.lblL2SnAddr.Size = new System.Drawing.Size(92, 17);
            this.lblL2SnAddr.TabIndex = 14;
            this.lblL2SnAddr.Text = "二维码起始地址";
            // 
            // lblL2SnCount
            // 
            this.lblL2SnCount.AutoSize = true;
            this.lblL2SnCount.Location = new System.Drawing.Point(180, 74);
            this.lblL2SnCount.Name = "lblL2SnCount";
            this.lblL2SnCount.Size = new System.Drawing.Size(56, 17);
            this.lblL2SnCount.TabIndex = 15;
            this.lblL2SnCount.Text = "寄存器数";
            // 
            // grpR2
            // 
            this.grpR2.Controls.Add(this.txtR2Trigger);
            this.grpR2.Controls.Add(this.txtR2Ceng);
            this.grpR2.Controls.Add(this.txtR2Hang);
            this.grpR2.Controls.Add(this.txtR2Lie);
            this.grpR2.Controls.Add(this.txtR2SnAddr);
            this.grpR2.Controls.Add(this.txtR2SnCount);
            this.grpR2.Controls.Add(this.lblR2Done);
            this.grpR2.Controls.Add(this.txtR2Done);
            this.grpR2.Controls.Add(this.lblR2Trigger);
            this.grpR2.Controls.Add(this.lblR2Ceng);
            this.grpR2.Controls.Add(this.lblR2Hang);
            this.grpR2.Controls.Add(this.lblR2Lie);
            this.grpR2.Controls.Add(this.lblR2SnAddr);
            this.grpR2.Controls.Add(this.lblR2SnCount);
            this.grpR2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpR2.Location = new System.Drawing.Point(363, 234);
            this.grpR2.Name = "grpR2";
            this.grpR2.Size = new System.Drawing.Size(340, 128);
            this.grpR2.TabIndex = 4;
            this.grpR2.TabStop = false;
            this.grpR2.Text = "R2 工位地址";
            // 
            // txtR2Trigger
            // 
            this.txtR2Trigger.Location = new System.Drawing.Point(90, 22);
            this.txtR2Trigger.Name = "txtR2Trigger";
            this.txtR2Trigger.Size = new System.Drawing.Size(70, 23);
            this.txtR2Trigger.TabIndex = 0;
            // 
            // txtR2Ceng
            // 
            this.txtR2Ceng.Location = new System.Drawing.Point(255, 22);
            this.txtR2Ceng.Name = "txtR2Ceng";
            this.txtR2Ceng.Size = new System.Drawing.Size(70, 23);
            this.txtR2Ceng.TabIndex = 1;
            // 
            // txtR2Hang
            // 
            this.txtR2Hang.Location = new System.Drawing.Point(90, 48);
            this.txtR2Hang.Name = "txtR2Hang";
            this.txtR2Hang.Size = new System.Drawing.Size(70, 23);
            this.txtR2Hang.TabIndex = 2;
            // 
            // txtR2Lie
            // 
            this.txtR2Lie.Location = new System.Drawing.Point(255, 48);
            this.txtR2Lie.Name = "txtR2Lie";
            this.txtR2Lie.Size = new System.Drawing.Size(70, 23);
            this.txtR2Lie.TabIndex = 3;
            // 
            // txtR2SnAddr
            // 
            this.txtR2SnAddr.Location = new System.Drawing.Point(104, 74);
            this.txtR2SnAddr.Name = "txtR2SnAddr";
            this.txtR2SnAddr.Size = new System.Drawing.Size(70, 23);
            this.txtR2SnAddr.TabIndex = 4;
            // 
            // txtR2SnCount
            // 
            this.txtR2SnCount.Location = new System.Drawing.Point(255, 74);
            this.txtR2SnCount.Name = "txtR2SnCount";
            this.txtR2SnCount.Size = new System.Drawing.Size(70, 23);
            this.txtR2SnCount.TabIndex = 5;
            // 
            // lblR2Trigger
            // 
            this.lblR2Trigger.AutoSize = true;
            this.lblR2Trigger.Location = new System.Drawing.Point(12, 22);
            this.lblR2Trigger.Name = "lblR2Trigger";
            this.lblR2Trigger.Size = new System.Drawing.Size(56, 17);
            this.lblR2Trigger.TabIndex = 10;
            this.lblR2Trigger.Text = "触发地址";
            // 
            // lblR2Ceng
            // 
            this.lblR2Ceng.AutoSize = true;
            this.lblR2Ceng.Location = new System.Drawing.Point(180, 22);
            this.lblR2Ceng.Name = "lblR2Ceng";
            this.lblR2Ceng.Size = new System.Drawing.Size(44, 17);
            this.lblR2Ceng.TabIndex = 11;
            this.lblR2Ceng.Text = "层地址";
            // 
            // lblR2Hang
            // 
            this.lblR2Hang.AutoSize = true;
            this.lblR2Hang.Location = new System.Drawing.Point(12, 48);
            this.lblR2Hang.Name = "lblR2Hang";
            this.lblR2Hang.Size = new System.Drawing.Size(44, 17);
            this.lblR2Hang.TabIndex = 12;
            this.lblR2Hang.Text = "行地址";
            // 
            // lblR2Lie
            // 
            this.lblR2Lie.AutoSize = true;
            this.lblR2Lie.Location = new System.Drawing.Point(180, 48);
            this.lblR2Lie.Name = "lblR2Lie";
            this.lblR2Lie.Size = new System.Drawing.Size(44, 17);
            this.lblR2Lie.TabIndex = 13;
            this.lblR2Lie.Text = "列地址";
            // 
            // lblR2SnAddr
            // 
            this.lblR2SnAddr.AutoSize = true;
            this.lblR2SnAddr.Location = new System.Drawing.Point(12, 74);
            this.lblR2SnAddr.Name = "lblR2SnAddr";
            this.lblR2SnAddr.Size = new System.Drawing.Size(92, 17);
            this.lblR2SnAddr.TabIndex = 14;
            this.lblR2SnAddr.Text = "二维码起始地址";
            // 
            // lblR2SnCount
            // 
            this.lblR2SnCount.AutoSize = true;
            this.lblR2SnCount.Location = new System.Drawing.Point(180, 74);
            this.lblR2SnCount.Name = "lblR2SnCount";
            this.lblR2SnCount.Size = new System.Drawing.Size(56, 17);
            this.lblR2SnCount.TabIndex = 15;
            this.lblR2SnCount.Text = "寄存器数";
            // 
            // grpPair
            // 
            this.grpPair.Controls.Add(this.lblPairTrig);
            this.grpPair.Controls.Add(this.txtPairTrigger);
            this.grpPair.Controls.Add(this.lblStatTrig);
            this.grpPair.Controls.Add(this.txtStatTrigger);
            this.grpPair.Controls.Add(this.lblDoneTrig);
            this.grpPair.Controls.Add(this.txtDoneTrigger);
            this.grpPair.Controls.Add(this.lblKeySta1);
            this.grpPair.Controls.Add(this.txtKeySta1);
            this.grpPair.Controls.Add(this.lblKeyCeng);
            this.grpPair.Controls.Add(this.txtKeyCeng);
            this.grpPair.Controls.Add(this.lblKeyHang);
            this.grpPair.Controls.Add(this.txtKeyHang);
            this.grpPair.Controls.Add(this.lblKeyLie);
            this.grpPair.Controls.Add(this.txtKeyLie);
            this.grpPair.Controls.Add(this.lblPairTotalAddr);
            this.grpPair.Controls.Add(this.txtPairTotalAddr);
            this.grpPair.Controls.Add(this.lblPairUnpairedAddr);
            this.grpPair.Controls.Add(this.txtPairUnpairedAddr);
            this.grpPair.Controls.Add(this.lblPairAllDone);
            this.grpPair.Controls.Add(this.txtPairAllDone);
            this.grpPair.Controls.Add(this.lblROutStation);
            this.grpPair.Controls.Add(this.txtROutStation);
            this.grpPair.Controls.Add(this.lblROutCeng);
            this.grpPair.Controls.Add(this.txtROutCeng);
            this.grpPair.Controls.Add(this.lblROutHang);
            this.grpPair.Controls.Add(this.txtROutHang);
            this.grpPair.Controls.Add(this.lblROutLie);
            this.grpPair.Controls.Add(this.txtROutLie);
            this.grpPair.Controls.Add(this.lblROutSn);
            this.grpPair.Controls.Add(this.txtROutSn);
            this.grpPair.Controls.Add(this.lblPairTip);
            this.grpPair.Controls.Add(this.lblROutTip);
            this.grpPair.Controls.Add(this.lblKeySta2);
            this.grpPair.Controls.Add(this.txtKeySta2);
            this.grpPair.Controls.Add(this.lblKey2Ceng);
            this.grpPair.Controls.Add(this.txtKey2Ceng);
            this.grpPair.Controls.Add(this.lblKey2Hang);
            this.grpPair.Controls.Add(this.txtKey2Hang);
            this.grpPair.Controls.Add(this.lblKey2Lie);
            this.grpPair.Controls.Add(this.txtKey2Lie);
            this.grpPair.Controls.Add(this.lblROut2Tip);
            this.grpPair.Controls.Add(this.lblROut2Station);
            this.grpPair.Controls.Add(this.txtROut2Station);
            this.grpPair.Controls.Add(this.lblROut2Ceng);
            this.grpPair.Controls.Add(this.txtROut2Ceng);
            this.grpPair.Controls.Add(this.lblROut2Hang);
            this.grpPair.Controls.Add(this.txtROut2Hang);
            this.grpPair.Controls.Add(this.lblROut2Lie);
            this.grpPair.Controls.Add(this.txtROut2Lie);
            this.grpPair.Controls.Add(this.lblROut2Sn);
            this.grpPair.Controls.Add(this.lblLOutSn1);
            this.grpPair.Controls.Add(this.txtLOutSn1);
            this.grpPair.Controls.Add(this.lblLOutSn2);
            this.grpPair.Controls.Add(this.txtLOutSn2);
            this.grpPair.Controls.Add(this.txtROut2Sn);
            this.grpPair.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPair.Location = new System.Drawing.Point(12, 368);
            this.grpPair.Name = "grpPair";
            this.grpPair.Size = new System.Drawing.Size(700, 300);
            this.grpPair.TabIndex = 5;
            this.grpPair.TabStop = false;
            this.grpPair.Text = "左右眼配对与写回";
            // 
            // lblPairTrig
            // 
            this.lblPairTrig.AutoSize = true;
            this.lblPairTrig.Location = new System.Drawing.Point(12, 24);
            this.lblPairTrig.Name = "lblPairTrig";
            this.lblPairTrig.Size = new System.Drawing.Size(80, 17);
            this.lblPairTrig.TabIndex = 0;
            this.lblPairTrig.Text = "配对触发地址";
            // 
            // txtPairTrigger
            // 
            this.txtPairTrigger.Location = new System.Drawing.Point(100, 22);
            this.txtPairTrigger.Name = "txtPairTrigger";
            this.txtPairTrigger.Size = new System.Drawing.Size(70, 23);
            this.txtPairTrigger.TabIndex = 0;
            // 
            // lblStatTrig
            // 
            this.lblStatTrig.AutoSize = true;
            this.lblStatTrig.Location = new System.Drawing.Point(250, 24);
            this.lblStatTrig.Name = "lblStatTrig";
            this.lblStatTrig.Size = new System.Drawing.Size(80, 17);
            this.lblStatTrig.TabIndex = 0;
            this.lblStatTrig.Text = "一键配对触发";
            // 
            // txtStatTrigger
            // 
            this.txtStatTrigger.Location = new System.Drawing.Point(345, 22);
            this.txtStatTrigger.Name = "txtStatTrigger";
            this.txtStatTrigger.Size = new System.Drawing.Size(60, 23);
            this.txtStatTrigger.TabIndex = 0;
            // 
            // lblDoneTrig
            // 
            this.lblDoneTrig.AutoSize = true;
            this.lblDoneTrig.Location = new System.Drawing.Point(455, 24);
            this.lblDoneTrig.Name = "lblDoneTrig";
            this.lblDoneTrig.Size = new System.Drawing.Size(80, 17);
            this.lblDoneTrig.TabIndex = 0;
            this.lblDoneTrig.Text = "配对完成事件";
            // 
            // txtDoneTrigger
            // 
            this.txtDoneTrigger.Location = new System.Drawing.Point(545, 22);
            this.txtDoneTrigger.Name = "txtDoneTrigger";
            this.txtDoneTrigger.Size = new System.Drawing.Size(60, 23);
            this.txtDoneTrigger.TabIndex = 0;
            // 
            // lblKeySta1
            // 
            this.lblKeySta1.AutoSize = true;
            this.lblKeySta1.Location = new System.Drawing.Point(12, 54);
            this.lblKeySta1.Name = "lblKeySta1";
            this.lblKeySta1.Size = new System.Drawing.Size(80, 17);
            this.lblKeySta1.TabIndex = 0;
            this.lblKeySta1.Text = "配对键1-工位";
            // 
            // txtKeySta1
            // 
            this.txtKeySta1.Location = new System.Drawing.Point(100, 52);
            this.txtKeySta1.Name = "txtKeySta1";
            this.txtKeySta1.Size = new System.Drawing.Size(40, 23);
            this.txtKeySta1.TabIndex = 0;
            // 
            // lblKeyCeng
            // 
            this.lblKeyCeng.AutoSize = true;
            this.lblKeyCeng.Location = new System.Drawing.Point(150, 54);
            this.lblKeyCeng.Name = "lblKeyCeng";
            this.lblKeyCeng.Size = new System.Drawing.Size(20, 17);
            this.lblKeyCeng.TabIndex = 0;
            this.lblKeyCeng.Text = "层";
            // 
            // txtKeyCeng
            // 
            this.txtKeyCeng.Location = new System.Drawing.Point(170, 52);
            this.txtKeyCeng.Name = "txtKeyCeng";
            this.txtKeyCeng.Size = new System.Drawing.Size(45, 23);
            this.txtKeyCeng.TabIndex = 0;
            // 
            // lblKeyHang
            // 
            this.lblKeyHang.AutoSize = true;
            this.lblKeyHang.Location = new System.Drawing.Point(225, 54);
            this.lblKeyHang.Name = "lblKeyHang";
            this.lblKeyHang.Size = new System.Drawing.Size(20, 17);
            this.lblKeyHang.TabIndex = 0;
            this.lblKeyHang.Text = "行";
            // 
            // txtKeyHang
            // 
            this.txtKeyHang.Location = new System.Drawing.Point(245, 52);
            this.txtKeyHang.Name = "txtKeyHang";
            this.txtKeyHang.Size = new System.Drawing.Size(45, 23);
            this.txtKeyHang.TabIndex = 0;
            // 
            // lblKeyLie
            // 
            this.lblKeyLie.AutoSize = true;
            this.lblKeyLie.Location = new System.Drawing.Point(300, 54);
            this.lblKeyLie.Name = "lblKeyLie";
            this.lblKeyLie.Size = new System.Drawing.Size(20, 17);
            this.lblKeyLie.TabIndex = 0;
            this.lblKeyLie.Text = "列";
            // 
            // txtKeyLie
            // 
            this.txtKeyLie.Location = new System.Drawing.Point(320, 52);
            this.txtKeyLie.Name = "txtKeyLie";
            this.txtKeyLie.Size = new System.Drawing.Size(45, 23);
            this.txtKeyLie.TabIndex = 0;
            // 
            // lblPairTotalAddr
            // 
            this.lblPairTotalAddr.AutoSize = true;
            this.lblPairTotalAddr.Location = new System.Drawing.Point(380, 54);
            this.lblPairTotalAddr.Name = "lblPairTotalAddr";
            this.lblPairTotalAddr.Size = new System.Drawing.Size(80, 17);
            this.lblPairTotalAddr.TabIndex = 0;
            this.lblPairTotalAddr.Text = "配对总数地址";
            // 
            // txtPairTotalAddr
            // 
            this.txtPairTotalAddr.Location = new System.Drawing.Point(465, 52);
            this.txtPairTotalAddr.Name = "txtPairTotalAddr";
            this.txtPairTotalAddr.Size = new System.Drawing.Size(60, 23);
            this.txtPairTotalAddr.TabIndex = 0;
            // 
            // lblPairUnpairedAddr
            // 
            this.lblPairUnpairedAddr.AutoSize = true;
            this.lblPairUnpairedAddr.Location = new System.Drawing.Point(380, 84);
            this.lblPairUnpairedAddr.Name = "lblPairUnpairedAddr";
            this.lblPairUnpairedAddr.Size = new System.Drawing.Size(80, 17);
            this.lblPairUnpairedAddr.TabIndex = 0;
            this.lblPairUnpairedAddr.Text = "未配对数地址";
            // 
            // txtPairUnpairedAddr
            // 
            this.txtPairUnpairedAddr.Location = new System.Drawing.Point(465, 82);
            this.txtPairUnpairedAddr.Name = "txtPairUnpairedAddr";
            this.txtPairUnpairedAddr.Size = new System.Drawing.Size(60, 23);
            this.txtPairUnpairedAddr.TabIndex = 0;
            // 
            // lblROutStation
            // 
            this.lblROutStation.AutoSize = true;
            this.lblROutStation.Location = new System.Drawing.Point(12, 164);
            this.lblROutStation.Name = "lblROutStation";
            this.lblROutStation.Size = new System.Drawing.Size(61, 17);
            this.lblROutStation.TabIndex = 0;
            this.lblROutStation.Text = "工位(1-4)";
            // 
            // txtROutStation
            // 
            this.txtROutStation.Location = new System.Drawing.Point(85, 162);
            this.txtROutStation.Name = "txtROutStation";
            this.txtROutStation.Size = new System.Drawing.Size(45, 23);
            this.txtROutStation.TabIndex = 0;
            // 
            // lblROutCeng
            // 
            this.lblROutCeng.AutoSize = true;
            this.lblROutCeng.Location = new System.Drawing.Point(150, 164);
            this.lblROutCeng.Name = "lblROutCeng";
            this.lblROutCeng.Size = new System.Drawing.Size(20, 17);
            this.lblROutCeng.TabIndex = 0;
            this.lblROutCeng.Text = "层";
            // 
            // txtROutCeng
            // 
            this.txtROutCeng.Location = new System.Drawing.Point(175, 162);
            this.txtROutCeng.Name = "txtROutCeng";
            this.txtROutCeng.Size = new System.Drawing.Size(45, 23);
            this.txtROutCeng.TabIndex = 0;
            // 
            // lblROutHang
            // 
            this.lblROutHang.AutoSize = true;
            this.lblROutHang.Location = new System.Drawing.Point(240, 164);
            this.lblROutHang.Name = "lblROutHang";
            this.lblROutHang.Size = new System.Drawing.Size(20, 17);
            this.lblROutHang.TabIndex = 0;
            this.lblROutHang.Text = "行";
            // 
            // txtROutHang
            // 
            this.txtROutHang.Location = new System.Drawing.Point(265, 162);
            this.txtROutHang.Name = "txtROutHang";
            this.txtROutHang.Size = new System.Drawing.Size(45, 23);
            this.txtROutHang.TabIndex = 0;
            // 
            // lblROutLie
            // 
            this.lblROutLie.AutoSize = true;
            this.lblROutLie.Location = new System.Drawing.Point(330, 164);
            this.lblROutLie.Name = "lblROutLie";
            this.lblROutLie.Size = new System.Drawing.Size(20, 17);
            this.lblROutLie.TabIndex = 0;
            this.lblROutLie.Text = "列";
            // 
            // txtROutLie
            // 
            this.txtROutLie.Location = new System.Drawing.Point(355, 162);
            this.txtROutLie.Name = "txtROutLie";
            this.txtROutLie.Size = new System.Drawing.Size(45, 23);
            this.txtROutLie.TabIndex = 0;
            // 
            // lblROutSn
            // 
            this.lblROutSn.AutoSize = true;
            this.lblROutSn.Location = new System.Drawing.Point(415, 164);
            this.lblROutSn.Name = "lblROutSn";
            this.lblROutSn.Size = new System.Drawing.Size(92, 17);
            this.lblROutSn.TabIndex = 0;
            this.lblROutSn.Text = "二维码起始地址";
            // 
            // txtROutSn
            // 
            this.txtROutSn.Location = new System.Drawing.Point(510, 162);
            this.txtROutSn.Name = "txtROutSn";
            this.txtROutSn.Size = new System.Drawing.Size(70, 23);
            this.txtROutSn.TabIndex = 0;
            // 
            // lblPairTip
            // 
            this.lblPairTip.AutoSize = true;
            this.lblPairTip.Location = new System.Drawing.Point(12, 112);
            this.lblPairTip.Name = "lblPairTip";
            this.lblPairTip.Size = new System.Drawing.Size(686, 17);
            this.lblPairTip.TabIndex = 30;
            this.lblPairTip.Text = "配对触发=1：一次配两组，各组按自己的 工位(1=L1 2=L2 3=R1 4=R2)+层/行/列 键定位左眼镜片，左右只按 SN/MES 配对";
            // 
            // lblROutTip
            // 
            this.lblROutTip.AutoSize = true;
            this.lblROutTip.Location = new System.Drawing.Point(12, 138);
            this.lblROutTip.Name = "lblROutTip";
            this.lblROutTip.Size = new System.Drawing.Size(444, 17);
            this.lblROutTip.TabIndex = 31;
            this.lblROutTip.Text = "写回第1组：右眼 工位(1=L1 2=L2 3=R1 4=R2)/层/行/列/二维码 + 左眼二维码";
            // 
            // lblKeySta2
            // 
            this.lblKeySta2.AutoSize = true;
            this.lblKeySta2.Location = new System.Drawing.Point(12, 84);
            this.lblKeySta2.Name = "lblKeySta2";
            this.lblKeySta2.Size = new System.Drawing.Size(80, 17);
            this.lblKeySta2.TabIndex = 0;
            this.lblKeySta2.Text = "配对键2-工位";
            // 
            // txtKeySta2
            // 
            this.txtKeySta2.Location = new System.Drawing.Point(100, 82);
            this.txtKeySta2.Name = "txtKeySta2";
            this.txtKeySta2.Size = new System.Drawing.Size(40, 23);
            this.txtKeySta2.TabIndex = 0;
            // 
            // lblKey2Ceng
            // 
            this.lblKey2Ceng.AutoSize = true;
            this.lblKey2Ceng.Location = new System.Drawing.Point(150, 84);
            this.lblKey2Ceng.Name = "lblKey2Ceng";
            this.lblKey2Ceng.Size = new System.Drawing.Size(20, 17);
            this.lblKey2Ceng.TabIndex = 0;
            this.lblKey2Ceng.Text = "层";
            // 
            // txtKey2Ceng
            // 
            this.txtKey2Ceng.Location = new System.Drawing.Point(170, 82);
            this.txtKey2Ceng.Name = "txtKey2Ceng";
            this.txtKey2Ceng.Size = new System.Drawing.Size(45, 23);
            this.txtKey2Ceng.TabIndex = 0;
            // 
            // lblKey2Hang
            // 
            this.lblKey2Hang.AutoSize = true;
            this.lblKey2Hang.Location = new System.Drawing.Point(225, 84);
            this.lblKey2Hang.Name = "lblKey2Hang";
            this.lblKey2Hang.Size = new System.Drawing.Size(20, 17);
            this.lblKey2Hang.TabIndex = 0;
            this.lblKey2Hang.Text = "行";
            // 
            // txtKey2Hang
            // 
            this.txtKey2Hang.Location = new System.Drawing.Point(245, 82);
            this.txtKey2Hang.Name = "txtKey2Hang";
            this.txtKey2Hang.Size = new System.Drawing.Size(45, 23);
            this.txtKey2Hang.TabIndex = 0;
            // 
            // lblKey2Lie
            // 
            this.lblKey2Lie.AutoSize = true;
            this.lblKey2Lie.Location = new System.Drawing.Point(300, 84);
            this.lblKey2Lie.Name = "lblKey2Lie";
            this.lblKey2Lie.Size = new System.Drawing.Size(20, 17);
            this.lblKey2Lie.TabIndex = 0;
            this.lblKey2Lie.Text = "列";
            // 
            // txtKey2Lie
            // 
            this.txtKey2Lie.Location = new System.Drawing.Point(320, 82);
            this.txtKey2Lie.Name = "txtKey2Lie";
            this.txtKey2Lie.Size = new System.Drawing.Size(45, 23);
            this.txtKey2Lie.TabIndex = 0;
            // 
            // lblROut2Tip
            // 
            this.lblROut2Tip.AutoSize = true;
            this.lblROut2Tip.Location = new System.Drawing.Point(12, 218);
            this.lblROut2Tip.Name = "lblROut2Tip";
            this.lblROut2Tip.Size = new System.Drawing.Size(444, 17);
            this.lblROut2Tip.TabIndex = 0;
            this.lblROut2Tip.Text = "写回第2组：右眼 工位(1=L1 2=L2 3=R1 4=R2)/层/行/列/二维码 + 左眼二维码";
            // 
            // lblROut2Station
            // 
            this.lblROut2Station.AutoSize = true;
            this.lblROut2Station.Location = new System.Drawing.Point(12, 244);
            this.lblROut2Station.Name = "lblROut2Station";
            this.lblROut2Station.Size = new System.Drawing.Size(61, 17);
            this.lblROut2Station.TabIndex = 0;
            this.lblROut2Station.Text = "工位(1-4)";
            // 
            // txtROut2Station
            // 
            this.txtROut2Station.Location = new System.Drawing.Point(85, 244);
            this.txtROut2Station.Name = "txtROut2Station";
            this.txtROut2Station.Size = new System.Drawing.Size(45, 23);
            this.txtROut2Station.TabIndex = 0;
            // 
            // lblROut2Ceng
            // 
            this.lblROut2Ceng.AutoSize = true;
            this.lblROut2Ceng.Location = new System.Drawing.Point(150, 244);
            this.lblROut2Ceng.Name = "lblROut2Ceng";
            this.lblROut2Ceng.Size = new System.Drawing.Size(20, 17);
            this.lblROut2Ceng.TabIndex = 0;
            this.lblROut2Ceng.Text = "层";
            // 
            // txtROut2Ceng
            // 
            this.txtROut2Ceng.Location = new System.Drawing.Point(175, 244);
            this.txtROut2Ceng.Name = "txtROut2Ceng";
            this.txtROut2Ceng.Size = new System.Drawing.Size(45, 23);
            this.txtROut2Ceng.TabIndex = 0;
            // 
            // lblROut2Hang
            // 
            this.lblROut2Hang.AutoSize = true;
            this.lblROut2Hang.Location = new System.Drawing.Point(240, 244);
            this.lblROut2Hang.Name = "lblROut2Hang";
            this.lblROut2Hang.Size = new System.Drawing.Size(20, 17);
            this.lblROut2Hang.TabIndex = 0;
            this.lblROut2Hang.Text = "行";
            // 
            // txtROut2Hang
            // 
            this.txtROut2Hang.Location = new System.Drawing.Point(265, 244);
            this.txtROut2Hang.Name = "txtROut2Hang";
            this.txtROut2Hang.Size = new System.Drawing.Size(45, 23);
            this.txtROut2Hang.TabIndex = 0;
            // 
            // lblROut2Lie
            // 
            this.lblROut2Lie.AutoSize = true;
            this.lblROut2Lie.Location = new System.Drawing.Point(330, 244);
            this.lblROut2Lie.Name = "lblROut2Lie";
            this.lblROut2Lie.Size = new System.Drawing.Size(20, 17);
            this.lblROut2Lie.TabIndex = 0;
            this.lblROut2Lie.Text = "列";
            // 
            // txtROut2Lie
            // 
            this.txtROut2Lie.Location = new System.Drawing.Point(355, 244);
            this.txtROut2Lie.Name = "txtROut2Lie";
            this.txtROut2Lie.Size = new System.Drawing.Size(45, 23);
            this.txtROut2Lie.TabIndex = 0;
            // 
            // lblROut2Sn
            // 
            this.lblROut2Sn.AutoSize = true;
            this.lblROut2Sn.Location = new System.Drawing.Point(415, 244);
            this.lblROut2Sn.Name = "lblROut2Sn";
            this.lblROut2Sn.Size = new System.Drawing.Size(92, 17);
            this.lblROut2Sn.TabIndex = 0;
            this.lblROut2Sn.Text = "二维码起始地址";
            // 
            // lblLOutSn1
            // 
            this.lblLOutSn1.AutoSize = true;
            this.lblLOutSn1.Location = new System.Drawing.Point(12, 190);
            this.lblLOutSn1.Name = "lblLOutSn1";
            this.lblLOutSn1.Size = new System.Drawing.Size(92, 17);
            this.lblLOutSn1.TabIndex = 0;
            this.lblLOutSn1.Text = "左眼二维码起始";
            // 
            // txtLOutSn1
            // 
            this.txtLOutSn1.Location = new System.Drawing.Point(110, 188);
            this.txtLOutSn1.Name = "txtLOutSn1";
            this.txtLOutSn1.Size = new System.Drawing.Size(60, 23);
            this.txtLOutSn1.TabIndex = 0;
            // 
            // lblLOutSn2
            // 
            this.lblLOutSn2.AutoSize = true;
            this.lblLOutSn2.Location = new System.Drawing.Point(12, 270);
            this.lblLOutSn2.Name = "lblLOutSn2";
            this.lblLOutSn2.Size = new System.Drawing.Size(92, 17);
            this.lblLOutSn2.TabIndex = 0;
            this.lblLOutSn2.Text = "左眼二维码起始";
            // 
            // txtLOutSn2
            // 
            this.txtLOutSn2.Location = new System.Drawing.Point(110, 268);
            this.txtLOutSn2.Name = "txtLOutSn2";
            this.txtLOutSn2.Size = new System.Drawing.Size(60, 23);
            this.txtLOutSn2.TabIndex = 0;
            // 
            // txtROut2Sn
            // 
            this.txtROut2Sn.Location = new System.Drawing.Point(510, 244);
            this.txtROut2Sn.Name = "txtROut2Sn";
            this.txtROut2Sn.Size = new System.Drawing.Size(70, 23);
            this.txtROut2Sn.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(390, 816);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 34);
            this.btnOk.TabIndex = 8;
            this.btnOk.Text = "确定";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(500, 816);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 34);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnChangePwd
            // 
            this.btnChangePwd.Location = new System.Drawing.Point(12, 816);
            this.btnChangePwd.Name = "btnChangePwd";
            this.btnChangePwd.Size = new System.Drawing.Size(90, 34);
            this.btnChangePwd.TabIndex = 7;
            this.btnChangePwd.Text = "修改密码";
            this.btnChangePwd.UseVisualStyleBackColor = true;
            this.btnChangePwd.Click += new System.EventHandler(this.btnChangePwd_Click);
            // 
            // grpMes
            // 
            this.grpMes.Controls.Add(this.btnMesSetting);
            this.grpMes.Controls.Add(this.lblMesUrl);
            this.grpMes.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpMes.Location = new System.Drawing.Point(12, 752);
            this.grpMes.Name = "grpMes";
            this.grpMes.Size = new System.Drawing.Size(700, 58);
            this.grpMes.TabIndex = 6;
            this.grpMes.TabStop = false;
            this.grpMes.Text = "MES 配置";
            // 
            // btnMesSetting
            // 
            this.btnMesSetting.Location = new System.Drawing.Point(560, 20);
            this.btnMesSetting.Name = "btnMesSetting";
            this.btnMesSetting.Size = new System.Drawing.Size(122, 30);
            this.btnMesSetting.TabIndex = 1;
            this.btnMesSetting.Text = "MES 设置…";
            this.btnMesSetting.UseVisualStyleBackColor = true;
            this.btnMesSetting.Click += new System.EventHandler(this.btnMesSetting_Click);
            // 
            // lblMesUrl
            // 
            this.lblMesUrl.AutoSize = true;
            this.lblMesUrl.Location = new System.Drawing.Point(12, 28);
            this.lblMesUrl.Name = "lblMesUrl";
            this.lblMesUrl.Size = new System.Drawing.Size(481, 17);
            this.lblMesUrl.TabIndex = 0;
            this.lblMesUrl.Text = "MES 参数（左右眼查询接口地址、TYPE 等）在独立窗口中设置，后续新增参数也在那里";
            // 
            // grpRes
            // 
            this.grpRes.Controls.Add(this.lblResTip);
            this.grpRes.Controls.Add(this.txtResCols);
            this.grpRes.Controls.Add(this.lblResCols);
            this.grpRes.Controls.Add(this.txtResRows);
            this.grpRes.Controls.Add(this.lblResRows);
            this.grpRes.Controls.Add(this.txtResR2);
            this.grpRes.Controls.Add(this.lblResR2);
            this.grpRes.Controls.Add(this.txtResR1);
            this.grpRes.Controls.Add(this.lblResR1);
            this.grpRes.Controls.Add(this.txtResL2);
            this.grpRes.Controls.Add(this.lblResL2);
            this.grpRes.Controls.Add(this.txtResL1);
            this.grpRes.Controls.Add(this.lblResL1);
            this.grpRes.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRes.Location = new System.Drawing.Point(12, 674);
            this.grpRes.Name = "grpRes";
            this.grpRes.Size = new System.Drawing.Size(700, 70);
            this.grpRes.TabIndex = 7;
            this.grpRes.TabStop = false;
            this.grpRes.Text = "一键配对结果写回（BOOL，1=可配对 0=不可配对）";
            // 
            // lblResTip
            // 
            this.lblResTip.AutoSize = true;
            this.lblResTip.Location = new System.Drawing.Point(10, 50);
            this.lblResTip.Name = "lblResTip";
            this.lblResTip.Size = new System.Drawing.Size(439, 17);
            this.lblResTip.TabIndex = 12;
            this.lblResTip.Text = "地址 = 起址 + (层-1)*行数*列数 + (行-1)*列数 + (列-1)，每个元素占 1 个地址";
            // 
            // txtResCols
            // 
            this.txtResCols.Location = new System.Drawing.Point(626, 23);
            this.txtResCols.Name = "txtResCols";
            this.txtResCols.Size = new System.Drawing.Size(34, 23);
            this.txtResCols.TabIndex = 11;
            // 
            // lblResCols
            // 
            this.lblResCols.AutoSize = true;
            this.lblResCols.Location = new System.Drawing.Point(584, 26);
            this.lblResCols.Name = "lblResCols";
            this.lblResCols.Size = new System.Drawing.Size(32, 17);
            this.lblResCols.TabIndex = 10;
            this.lblResCols.Text = "列数";
            // 
            // txtResRows
            // 
            this.txtResRows.Location = new System.Drawing.Point(538, 23);
            this.txtResRows.Name = "txtResRows";
            this.txtResRows.Size = new System.Drawing.Size(34, 23);
            this.txtResRows.TabIndex = 9;
            // 
            // lblResRows
            // 
            this.lblResRows.AutoSize = true;
            this.lblResRows.Location = new System.Drawing.Point(496, 26);
            this.lblResRows.Name = "lblResRows";
            this.lblResRows.Size = new System.Drawing.Size(32, 17);
            this.lblResRows.TabIndex = 8;
            this.lblResRows.Text = "行数";
            // 
            // txtResR2
            // 
            this.txtResR2.Location = new System.Drawing.Point(422, 23);
            this.txtResR2.Name = "txtResR2";
            this.txtResR2.Size = new System.Drawing.Size(56, 23);
            this.txtResR2.TabIndex = 7;
            // 
            // lblResR2
            // 
            this.lblResR2.AutoSize = true;
            this.lblResR2.Location = new System.Drawing.Point(370, 26);
            this.lblResR2.Name = "lblResR2";
            this.lblResR2.Size = new System.Drawing.Size(47, 17);
            this.lblResR2.TabIndex = 6;
            this.lblResR2.Text = "R2起址";
            // 
            // txtResR1
            // 
            this.txtResR1.Location = new System.Drawing.Point(302, 23);
            this.txtResR1.Name = "txtResR1";
            this.txtResR1.Size = new System.Drawing.Size(56, 23);
            this.txtResR1.TabIndex = 5;
            // 
            // lblResR1
            // 
            this.lblResR1.AutoSize = true;
            this.lblResR1.Location = new System.Drawing.Point(250, 26);
            this.lblResR1.Name = "lblResR1";
            this.lblResR1.Size = new System.Drawing.Size(47, 17);
            this.lblResR1.TabIndex = 4;
            this.lblResR1.Text = "R1起址";
            // 
            // txtResL2
            // 
            this.txtResL2.Location = new System.Drawing.Point(182, 23);
            this.txtResL2.Name = "txtResL2";
            this.txtResL2.Size = new System.Drawing.Size(56, 23);
            this.txtResL2.TabIndex = 3;
            // 
            // lblResL2
            // 
            this.lblResL2.AutoSize = true;
            this.lblResL2.Location = new System.Drawing.Point(130, 26);
            this.lblResL2.Name = "lblResL2";
            this.lblResL2.Size = new System.Drawing.Size(46, 17);
            this.lblResL2.TabIndex = 2;
            this.lblResL2.Text = "L2起址";
            // 
            // txtResL1
            // 
            this.txtResL1.Location = new System.Drawing.Point(62, 23);
            this.txtResL1.Name = "txtResL1";
            this.txtResL1.Size = new System.Drawing.Size(56, 23);
            this.txtResL1.TabIndex = 1;
            // 
            // lblResL1
            // 
            this.lblResL1.AutoSize = true;
            this.lblResL1.Location = new System.Drawing.Point(10, 26);
            this.lblResL1.Name = "lblResL1";
            this.lblResL1.Size = new System.Drawing.Size(46, 17);
            this.lblResL1.TabIndex = 0;
            this.lblResL1.Text = "L1起址";
            // 
            // txtMesUrl
            // 
            this.txtMesUrl.Location = new System.Drawing.Point(0, 0);
            this.txtMesUrl.Name = "txtMesUrl";
            this.txtMesUrl.Size = new System.Drawing.Size(100, 21);
            this.txtMesUrl.TabIndex = 0;
            // 
            // SettingsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(784, 860);
            this.Controls.Add(this.grpConn);
            this.Controls.Add(this.grpL1);
            this.Controls.Add(this.grpR1);
            this.Controls.Add(this.grpL2);
            this.Controls.Add(this.grpR2);
            this.Controls.Add(this.grpPair);
            this.Controls.Add(this.grpMes);
            this.Controls.Add(this.grpRes);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnChangePwd);
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "地址设置";
            this.grpConn.ResumeLayout(false);
            this.grpConn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.grpL1.ResumeLayout(false);
            this.grpL1.PerformLayout();
            this.grpR1.ResumeLayout(false);
            this.grpR1.PerformLayout();
            this.grpL2.ResumeLayout(false);
            this.grpL2.PerformLayout();
            this.grpR2.ResumeLayout(false);
            this.grpR2.PerformLayout();
            this.grpPair.ResumeLayout(false);
            this.grpPair.PerformLayout();
            this.grpMes.ResumeLayout(false);
            this.grpMes.PerformLayout();
            this.grpRes.ResumeLayout(false);
            this.grpRes.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
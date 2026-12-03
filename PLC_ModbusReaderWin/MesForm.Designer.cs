namespace PLC_ModbusReaderWin
{
    partial class MesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            this.grpQuery = new PLC_ModbusReaderWin.TechGroup();
            this.lblMesType = new System.Windows.Forms.Label();
            this.txtMesType = new System.Windows.Forms.TextBox();
            this.txtMesUrl = new System.Windows.Forms.TextBox();
            this.lblMesUrl = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpQuery.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpQuery
            // 
            this.grpQuery.Controls.Add(this.lblTip);
            this.grpQuery.Controls.Add(this.lblMesType);
            this.grpQuery.Controls.Add(this.txtMesType);
            this.grpQuery.Controls.Add(this.txtMesUrl);
            this.grpQuery.Controls.Add(this.lblMesUrl);
            this.grpQuery.Location = new System.Drawing.Point(12, 12);
            this.grpQuery.Name = "grpQuery";
            this.grpQuery.Size = new System.Drawing.Size(616, 160);
            this.grpQuery.TabIndex = 0;
            this.grpQuery.TabStop = false;
            this.grpQuery.Text = "左右眼查询";
            // 
            // lblMesUrl
            // 
            this.lblMesUrl.AutoSize = true;
            this.lblMesUrl.Location = new System.Drawing.Point(14, 34);
            this.lblMesUrl.Name = "lblMesUrl";
            this.lblMesUrl.Size = new System.Drawing.Size(113, 12);
            this.lblMesUrl.TabIndex = 0;
            this.lblMesUrl.Text = "左右眼查询接口地址";
            // 
            // txtMesUrl
            // 
            this.txtMesUrl.Location = new System.Drawing.Point(140, 31);
            this.txtMesUrl.Name = "txtMesUrl";
            this.txtMesUrl.Size = new System.Drawing.Size(458, 21);
            this.txtMesUrl.TabIndex = 1;
            // 
            // lblMesType
            // 
            this.lblMesType.AutoSize = true;
            this.lblMesType.Location = new System.Drawing.Point(14, 76);
            this.lblMesType.Name = "lblMesType";
            this.lblMesType.Size = new System.Drawing.Size(53, 12);
            this.lblMesType.TabIndex = 2;
            this.lblMesType.Text = "TYPE参数";
            // 
            // txtMesType
            // 
            this.txtMesType.Location = new System.Drawing.Point(140, 73);
            this.txtMesType.Name = "txtMesType";
            this.txtMesType.Size = new System.Drawing.Size(120, 21);
            this.txtMesType.TabIndex = 3;
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(14, 112);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(455, 36);
            this.lblTip.TabIndex = 4;
            this.lblTip.Text = "TYPE 是组件类型（如 VD1 / VD2 / WG），会以 {\"SN\":\"...\",\"TYPE\":\"...\"} 发送给 MES；\r\n留空则只发 SN。后续新增的 MES 参数继续加在本窗口。";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(428, 190);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 34);
            this.btnOk.TabIndex = 1;
            this.btnOk.Text = "确定";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(528, 190);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 34);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // MesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(640, 240);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.grpQuery);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MES 设置";
            this.grpQuery.ResumeLayout(false);
            this.grpQuery.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private PLC_ModbusReaderWin.TechGroup grpQuery;
        private System.Windows.Forms.Label lblMesUrl;
        private System.Windows.Forms.TextBox txtMesUrl;
        private System.Windows.Forms.Label lblMesType;
        private System.Windows.Forms.TextBox txtMesType;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}

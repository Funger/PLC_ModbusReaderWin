namespace PLC_ModbusReaderWin
{
    partial class PasswordForm
    {
        /// <summary>设计器生成的控件都声明在这里，可在 VS 设计视图中直接拖拽调整。</summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpPwd;
        private System.Windows.Forms.Label lblOld, lblNew, lblConfirm;
        private System.Windows.Forms.TextBox txtOld, txtNew, txtConfirm;
        private System.Windows.Forms.Button btnOk, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPwd = new System.Windows.Forms.GroupBox();
            this.grpPwd.SuspendLayout();
            this.grpPwd.Text = "请输入密码";
            this.grpPwd.Location = new System.Drawing.Point(12, 10);
            this.grpPwd.Size = new System.Drawing.Size(296, 120);

            this.lblOld = new System.Windows.Forms.Label();
            this.lblOld.Text = "原密码：";
            this.lblOld.AutoSize = true;
            this.lblOld.Location = new System.Drawing.Point(12, 24);

            this.txtOld = new System.Windows.Forms.TextBox();
            this.txtOld.Location = new System.Drawing.Point(90, 22);
            this.txtOld.Size = new System.Drawing.Size(180, 21);
            this.txtOld.PasswordChar = '*';

            this.lblNew = new System.Windows.Forms.Label();
            this.lblNew.Text = "新密码：";
            this.lblNew.AutoSize = true;
            this.lblNew.Location = new System.Drawing.Point(12, 56);

            this.txtNew = new System.Windows.Forms.TextBox();
            this.txtNew.Location = new System.Drawing.Point(90, 54);
            this.txtNew.Size = new System.Drawing.Size(180, 21);
            this.txtNew.PasswordChar = '*';

            this.lblConfirm = new System.Windows.Forms.Label();
            this.lblConfirm.Text = "确认新密码：";
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(12, 88);

            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.txtConfirm.Location = new System.Drawing.Point(90, 86);
            this.txtConfirm.Size = new System.Drawing.Size(180, 21);
            this.txtConfirm.PasswordChar = '*';

            this.grpPwd.Controls.Add(this.lblOld);
            this.grpPwd.Controls.Add(this.txtOld);
            this.grpPwd.Controls.Add(this.lblNew);
            this.grpPwd.Controls.Add(this.txtNew);
            this.grpPwd.Controls.Add(this.lblConfirm);
            this.grpPwd.Controls.Add(this.txtConfirm);

            this.btnOk = new System.Windows.Forms.Button();
            this.btnOk.Text = "确定";
            this.btnOk.Location = new System.Drawing.Point(110, 142);
            this.btnOk.Size = new System.Drawing.Size(90, 34);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);

            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCancel.Text = "取消";
            this.btnCancel.Location = new System.Drawing.Point(210, 142);
            this.btnCancel.Size = new System.Drawing.Size(90, 34);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.Text = "请输入密码";
            this.ClientSize = new System.Drawing.Size(320, 190);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.Controls.Add(this.grpPwd);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);

            this.grpPwd.ResumeLayout(false);
            this.grpPwd.PerformLayout();
        }
    }
}

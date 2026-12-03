using System;
using System.Windows.Forms;

namespace PLC_ModbusReaderWin
{
    /// <summary>密码输入/修改对话框（逻辑部分）。控件在设计器文件 PasswordForm.Designer.cs 中。</summary>
    public partial class PasswordForm : Form
    {
        public enum Mode { Verify, Change }

        private readonly Mode _mode;

        /// <summary>校验模式：输入的旧密码；修改模式：输入的原密码</summary>
        public string OldPassword => txtOld.Text;

        /// <summary>修改模式：新密码</summary>
        public string NewPassword => txtNew.Text;

        /// <summary>窗口标题（外部设置）</summary>
        public string TitleText
        {
            get => grpPwd.Text;
            set { grpPwd.Text = value; Text = value; }
        }

        public PasswordForm(Mode mode)
        {
            InitializeComponent();
            _mode = mode;
            ApplyMode();
        }

        private void ApplyMode()
        {
            if (_mode == Mode.Verify)
            {
                grpPwd.Text = "请输入密码";
                lblOld.Text = "密码：";
                lblNew.Visible = false;
                txtNew.Visible = false;
                lblConfirm.Visible = false;
                txtConfirm.Visible = false;
                ClientSize = new System.Drawing.Size(320, 130);
                grpPwd.Size = new System.Drawing.Size(296, 70);
                btnOk.Location = new System.Drawing.Point(110, 88);
                btnCancel.Location = new System.Drawing.Point(210, 88);
            }
            else
            {
                grpPwd.Text = "修改密码";
                lblOld.Text = "原密码：";
                lblNew.Text = "新密码：";
                lblConfirm.Text = "确认新密码：";
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (_mode == Mode.Change)
            {
                if (string.IsNullOrEmpty(txtNew.Text) || txtNew.Text != txtConfirm.Text)
                {
                    MessageBox.Show("两次输入的新密码不一致或为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}

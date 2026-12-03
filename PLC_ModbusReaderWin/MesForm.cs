using System;
using System.Windows.Forms;

namespace PLC_ModbusReaderWin
{
    /// <summary>
    /// MES 参数设置独立窗口（逻辑部分）。
    /// 后续新增 MES 参数时：在 MesForm.Designer.cs 里加控件，在 LoadValues / SaveValues 里加一行即可。
    /// </summary>
    public partial class MesForm : Form
    {
        private readonly AppConfig _cfg;

        public MesForm(AppConfig cfg)
        {
            InitializeComponent();
            _cfg = cfg;
            ApplyTheme();
            LoadValues();
        }

        // ==================== 界面主题（与主界面/设置窗一致） ====================
        private static readonly System.Drawing.Color TH_Bg = System.Drawing.Color.FromArgb(0x0A, 0x10, 0x1B);
        private static readonly System.Drawing.Color TH_Card = System.Drawing.Color.FromArgb(0x11, 0x1A, 0x2B);
        private static readonly System.Drawing.Color TH_Line = System.Drawing.Color.FromArgb(0x24, 0x36, 0x52);
        private static readonly System.Drawing.Color TH_Primary = System.Drawing.Color.FromArgb(0x16, 0x77, 0xFF);
        private static readonly System.Drawing.Color TH_Text = System.Drawing.Color.FromArgb(0xDC, 0xE6, 0xF5);
        private static readonly System.Drawing.Color TH_Sub = System.Drawing.Color.FromArgb(0x7C, 0x8D, 0xA6);
        private const string TH_Font = "微软雅黑";

        private void ApplyTheme()
        {
            BackColor = TH_Bg;
            Font = new System.Drawing.Font(TH_Font, 9F);
            ThemeChildren(this);
            StyleButton(btnOk, TH_Primary, System.Drawing.Color.White, true);
            StyleButton(btnCancel, TH_Card, TH_Text, false);
        }

        private void ThemeChildren(System.Windows.Forms.Control c)
        {
            foreach (System.Windows.Forms.Control x in c.Controls)
            {
                if (x is GroupBox)
                {
                    x.BackColor = TH_Card;
                    x.ForeColor = TH_Text;
                    x.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
                }
                else if (x is Button)
                {
                    StyleButton((Button)x, TH_Card, TH_Text, false);
                }
                else if (x is TextBox)
                {
                    var tb = (TextBox)x;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = System.Drawing.Color.FromArgb(0x0B, 0x16, 0x26);
                    tb.ForeColor = TH_Text;
                    tb.Font = new System.Drawing.Font(TH_Font, 9F);
                }
                else if (x is Label)
                {
                    x.ForeColor = TH_Text;
                    x.BackColor = TH_Card;
                    x.Font = new System.Drawing.Font(TH_Font, 9F);
                }
                ThemeChildren(x);
            }
        }

        private static void StyleButton(Button b, System.Drawing.Color back, System.Drawing.Color fore, bool filled)
        {
            if (b == null) return;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = filled ? 0 : 1;
            b.FlatAppearance.BorderColor = TH_Line;
            b.BackColor = back;
            b.ForeColor = fore;
            b.Font = new System.Drawing.Font(TH_Font, 9.5F);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        // ==================== 事件 ====================
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!SaveValues()) return;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        // ==================== 读写配置 ====================
        private void LoadValues()
        {
            txtMesUrl.Text = _cfg.MesApiUrl ?? "";
            txtMesType.Text = string.IsNullOrEmpty(_cfg.MesType) ? "VD1" : _cfg.MesType;
        }

        private bool SaveValues()
        {
            string url = (txtMesUrl.Text ?? "").Trim();
            if (url.Length > 0)
            {
                Uri u;
                if (!Uri.TryCreate(url, UriKind.Absolute, out u) ||
                    (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps))
                {
                    MessageBox.Show("左右眼查询接口地址格式有误，需以 http:// 或 https:// 开头。",
                                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMesUrl.Focus();
                    return false;
                }
            }

            _cfg.MesApiUrl = url;
            _cfg.MesType = (txtMesType.Text ?? "").Trim();
            return true;
        }
    }
}

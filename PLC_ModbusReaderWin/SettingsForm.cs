using System;
using System.Windows.Forms;

namespace PLC_ModbusReaderWin
{
    /// <summary>独立地址设置窗口（逻辑部分）。控件在设计器文件 SettingsForm.Designer.cs 中，可直接拖拽调整。</summary>
    public partial class SettingsForm : Form
    {
        private readonly AppConfig _cfg;

        public SettingsForm(AppConfig cfg)
        {
            InitializeComponent();
            _cfg = cfg;
            ApplyTheme();        // 与主界面同一套外观
            LoadValues();


        }

        // ==================== 自适应：窗口缩放时所有控件等比缩放（unknown 字体不再固定） ====================
        private System.Drawing.SizeF _designSize;
        private System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Rectangle> _baseBounds;
        private System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Font> _baseFonts;
        private System.Windows.Forms.Timer _resizeTimer;
        private bool _scaling;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 以打开时的大小为基准尺寸，之后所有控件位置/大小/字体按比例缩放
            _designSize = new System.Drawing.SizeF(ClientSize.Width, ClientSize.Height);
            _baseBounds = new System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Rectangle>();
            _baseFonts = new System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Font>();
            SaveBase(this);

            _resizeTimer = new System.Windows.Forms.Timer();
            _resizeTimer.Interval = 60;   // 拖动过程中防抖，停手后再重排
            _resizeTimer.Tick += (s, ev) => { _resizeTimer.Stop(); DoScale(); };

            MinimumSize = new System.Drawing.Size(560, 520);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_scaling || _baseBounds == null || _resizeTimer == null) return;
            _resizeTimer.Stop();
            _resizeTimer.Start();
        }

        /// <summary>记录每个子控件的基准位置/字体（窗体自身不记录，否则还原时窗口大小会被拉回）</summary>
        private void SaveBase(System.Windows.Forms.Control c)
        {
            if (!ReferenceEquals(c, this))
            {
                _baseBounds[c] = c.Bounds;
                _baseFonts[c] = c.Font;
            }
            foreach (System.Windows.Forms.Control child in c.Controls) SaveBase(child);
        }

        private void RestoreBase(System.Windows.Forms.Control c)
        {
            if (!ReferenceEquals(c, this))
            {
                System.Drawing.Rectangle r;
                if (_baseBounds.TryGetValue(c, out r)) c.Bounds = r;
                System.Drawing.Font f;
                if (_baseFonts.TryGetValue(c, out f)) c.Font = f;
            }
            foreach (System.Windows.Forms.Control child in c.Controls) RestoreBase(child);
        }

        /// <summary>按当前客户区相对基准尺寸的倍数缩放全部控件（以基准重算，反复缩放不累积误差）</summary>
        private void DoScale()
        {
            if (_baseBounds == null || _baseFonts == null || _designSize.Width <= 0 || _designSize.Height <= 0) return;
            float sx = (float)ClientSize.Width / _designSize.Width;
            float sy = (float)ClientSize.Height / _designSize.Height;
            if (sx <= 0.05f || sy <= 0.05f) return;
            _scaling = true;
            SuspendLayout();
            try
            {
                UiScaler.Apply(this, _baseBounds, _baseFonts, sx, sy, Math.Min(sx, sy));
            }
            finally
            {
                ResumeLayout(true);
                _scaling = false;
            }
        }

        // ==================== 界面主题（与主界面一致） ====================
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
            StyleButton(btnChangePwd, TH_Card, TH_Primary, false);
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
                    StyleButton((Button)x, TH_Card, System.Drawing.Color.FromArgb(0xC6, 0xD4, 0xE6), false);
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
                else if (x is CheckBox)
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
            if (SaveValues()) DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        /// <summary>打开独立的 MES 参数设置窗口</summary>
        private void btnMesSetting_Click(object sender, EventArgs e)
        {
            using (var dlg = new MesForm(_cfg))
            {
                dlg.ShowDialog(this);   // 确定即写回 _cfg，随本窗口“确定”一起存盘
            }
        }

        /// <summary>修改地址设置密码（先验证原密码）</summary>
        private void btnChangePwd_Click(object sender, EventArgs e)
        {
            using (var dlg = new PasswordForm(PasswordForm.Mode.Change))
            {
                dlg.TitleText = "修改密码";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (dlg.OldPassword != _cfg.Password)
                {
                    MessageBox.Show("原密码错误！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _cfg.Password = dlg.NewPassword;
                MessageBox.Show("密码修改成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==================== 读写配置 ====================
        private void LoadValues()
        {
            txtIp.Text = _cfg.Ip;
            txtPort.Text = _cfg.Port.ToString();
            txtUnit.Text = _cfg.Unit.ToString();
            numInterval.Value = Math.Max(50, _cfg.Interval);
            chkSnSwapBytes.Checked = _cfg.SnSwapBytes;

            LoadEye(_cfg.L1, txtL1Trigger, txtL1Ceng, txtL1Hang, txtL1Lie, txtL1SnAddr, txtL1SnCount, txtL1Done);
            LoadEye(_cfg.L2, txtL2Trigger, txtL2Ceng, txtL2Hang, txtL2Lie, txtL2SnAddr, txtL2SnCount, txtL2Done);
            LoadEye(_cfg.R1, txtR1Trigger, txtR1Ceng, txtR1Hang, txtR1Lie, txtR1SnAddr, txtR1SnCount, txtR1Done);
            LoadEye(_cfg.R2, txtR2Trigger, txtR2Ceng, txtR2Hang, txtR2Lie, txtR2SnAddr, txtR2SnCount, txtR2Done);

            txtPairTrigger.Text = _cfg.PairTrigger.ToString();
            txtKeySta1.Text = _cfg.PairKeySta1.ToString();
            txtKeyCeng.Text = _cfg.PairKeyCeng.ToString();
            txtKeyHang.Text = _cfg.PairKeyHang.ToString();
            txtKeyLie.Text = _cfg.PairKeyLie.ToString();
            txtKeySta2.Text = _cfg.PairKey2Sta.ToString();
            txtKey2Ceng.Text = _cfg.PairKey2Ceng.ToString();
            txtKey2Hang.Text = _cfg.PairKey2Hang.ToString();
            txtKey2Lie.Text = _cfg.PairKey2Lie.ToString();
            txtStatTrigger.Text = _cfg.PairAllTrigger.ToString();
            txtDoneTrigger.Text = _cfg.PairDoneTrigger.ToString();
            txtPairTotalAddr.Text = _cfg.PairTotalAddr.ToString();
            txtPairUnpairedAddr.Text = _cfg.PairUnpairedAddr.ToString();
            txtPairAllDone.Text = _cfg.PairAllDone.ToString();

            txtROutStation.Text = _cfg.ROutStation.ToString();
            txtROutCeng.Text = _cfg.ROutCeng.ToString();
            txtROutHang.Text = _cfg.ROutHang.ToString();
            txtROutLie.Text = _cfg.ROutLie.ToString();
            txtROutSn.Text = _cfg.ROutSn.ToString();
            txtROut2Station.Text = _cfg.ROut2Station.ToString();
            txtROut2Ceng.Text = _cfg.ROut2Ceng.ToString();
            txtROut2Hang.Text = _cfg.ROut2Hang.ToString();
            txtROut2Lie.Text = _cfg.ROut2Lie.ToString();
            txtROut2Sn.Text = _cfg.ROut2Sn.ToString();
            txtLOutSn1.Text = _cfg.LOutSn1.ToString();
            txtLOutSn2.Text = _cfg.LOutSn2.ToString();
            txtResL1.Text = _cfg.PairResL1.ToString();
            txtResL2.Text = _cfg.PairResL2.ToString();
            txtResR1.Text = _cfg.PairResR1.ToString();
            txtResR2.Text = _cfg.PairResR2.ToString();
            txtResRows.Text = _cfg.PairResRows.ToString();
            txtResCols.Text = _cfg.PairResCols.ToString();


        }

        private bool SaveValues()
        {
            var ip = txtIp.Text.Trim();
            if (string.IsNullOrEmpty(ip))
            { MessageBox.Show("PLC IP 不能为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (!int.TryParse(txtPort.Text, out var port) || port <= 0 ||
                !byte.TryParse(txtUnit.Text, out var unit) ||
                !int.TryParse(numInterval.Text, out var interval))
            { MessageBox.Show("连接配置有误。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (!SaveEye(_cfg.L1, "L1", txtL1Trigger, txtL1Ceng, txtL1Hang, txtL1Lie, txtL1SnAddr, txtL1SnCount, txtL1Done) ||
                !SaveEye(_cfg.L2, "L2", txtL2Trigger, txtL2Ceng, txtL2Hang, txtL2Lie, txtL2SnAddr, txtL2SnCount, txtL2Done) ||
                !SaveEye(_cfg.R1, "R1", txtR1Trigger, txtR1Ceng, txtR1Hang, txtR1Lie, txtR1SnAddr, txtR1SnCount, txtR1Done) ||
                !SaveEye(_cfg.R2, "R2", txtR2Trigger, txtR2Ceng, txtR2Hang, txtR2Lie, txtR2SnAddr, txtR2SnCount, txtR2Done))
                return false;

            if (!ushort.TryParse(txtPairTrigger.Text, out var pairTrig) ||
                !ushort.TryParse(txtKeySta1.Text, out var kSta1) ||
                !ushort.TryParse(txtKeyCeng.Text, out var kCeng) ||
                !ushort.TryParse(txtKeyHang.Text, out var kHang) ||
                !ushort.TryParse(txtKeyLie.Text, out var kLie) ||
                !ushort.TryParse(txtKeySta2.Text, out var k2Sta) ||
                !ushort.TryParse(txtKey2Ceng.Text, out var k2Ceng) ||
                !ushort.TryParse(txtKey2Hang.Text, out var k2Hang) ||
                !ushort.TryParse(txtKey2Lie.Text, out var k2Lie) ||
                !ushort.TryParse(txtStatTrigger.Text, out var allTrig) ||
                !ushort.TryParse(txtDoneTrigger.Text, out var doneTrig) ||
                !ushort.TryParse(txtPairTotalAddr.Text, out var pairTotal) ||
                !ushort.TryParse(txtPairUnpairedAddr.Text, out var pairUnpaired) ||
                !ushort.TryParse(txtPairAllDone.Text, out var pairAllDone) ||
                !ushort.TryParse(txtROutStation.Text, out var rSt) ||
                !ushort.TryParse(txtROutCeng.Text, out var rCeng) ||
                !ushort.TryParse(txtROutHang.Text, out var rHang) ||
                !ushort.TryParse(txtROutLie.Text, out var rLie) ||
                !ushort.TryParse(txtROutSn.Text, out var rSn) ||
                !ushort.TryParse(txtROut2Station.Text, out var r2St) ||
                !ushort.TryParse(txtROut2Ceng.Text, out var r2Ceng) ||
                !ushort.TryParse(txtROut2Hang.Text, out var r2Hang) ||
                !ushort.TryParse(txtROut2Lie.Text, out var r2Lie) ||
                !ushort.TryParse(txtROut2Sn.Text, out var r2Sn) ||
            !ushort.TryParse(txtLOutSn1.Text, out var lSn1) ||
            !ushort.TryParse(txtLOutSn2.Text, out var lSn2))
            { MessageBox.Show("配对配置有误。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            ushort resL1, resL2, resR1, resR2, resRows, resCols;
            if (!ushort.TryParse(txtResL1.Text, out resL1) ||
                !ushort.TryParse(txtResL2.Text, out resL2) ||
                !ushort.TryParse(txtResR1.Text, out resR1) ||
                !ushort.TryParse(txtResR2.Text, out resR2) ||
                !ushort.TryParse(txtResRows.Text, out resRows) || resRows < 1 ||
                !ushort.TryParse(txtResCols.Text, out resCols) || resCols < 1)
            { MessageBox.Show("配对结果(BOOL)地址/行数/列数有误（行数、列数至少为 1）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            _cfg.PairResL1 = resL1; _cfg.PairResL2 = resL2; _cfg.PairResR1 = resR1; _cfg.PairResR2 = resR2;
            _cfg.PairResRows = resRows; _cfg.PairResCols = resCols;
            _cfg.Ip = ip; _cfg.Port = port; _cfg.Unit = unit; _cfg.Interval = interval;
            _cfg.SnSwapBytes = chkSnSwapBytes.Checked;
            _cfg.PairTrigger = pairTrig;
            _cfg.PairKeySta1 = kSta1;
            _cfg.PairKeyCeng = kCeng; _cfg.PairKeyHang = kHang; _cfg.PairKeyLie = kLie;
            _cfg.PairKey2Sta = k2Sta;
            _cfg.PairKey2Ceng = k2Ceng; _cfg.PairKey2Hang = k2Hang; _cfg.PairKey2Lie = k2Lie;
            _cfg.PairAllTrigger = allTrig;
            _cfg.PairAllDone = pairAllDone;
            _cfg.PairDoneTrigger = doneTrig;
            _cfg.PairTotalAddr = pairTotal;
            _cfg.PairUnpairedAddr = pairUnpaired;
            _cfg.ROutStation = rSt; _cfg.ROutCeng = rCeng; _cfg.ROutHang = rHang; _cfg.ROutLie = rLie; _cfg.ROutSn = rSn;
            _cfg.ROut2Station = r2St; _cfg.ROut2Ceng = r2Ceng; _cfg.ROut2Hang = r2Hang; _cfg.ROut2Lie = r2Lie; _cfg.ROut2Sn = r2Sn;
            _cfg.LOutSn1 = lSn1; _cfg.LOutSn2 = lSn2;

            return true;
        }

        private static void LoadEye(EyeCfg c, TextBox trig, TextBox ceng, TextBox hang, TextBox lie,
                                    TextBox snA, TextBox snC, TextBox don)
        {
            trig.Text = c.Trigger.ToString();
            ceng.Text = c.Ceng.ToString();
            hang.Text = c.Hang.ToString();
            lie.Text = c.Lie.ToString();
            snA.Text = c.SnAddr.ToString();
            snC.Text = c.SnCount.ToString();
            don.Text = c.Done.ToString();
        }

        private static bool SaveEye(EyeCfg cfg, string name, TextBox trig, TextBox ceng, TextBox hang,
                                    TextBox lie, TextBox snA, TextBox snC, TextBox don)
        {
            if (!ushort.TryParse(trig.Text, out var t) ||
                !ushort.TryParse(ceng.Text, out var c1) ||
                !ushort.TryParse(hang.Text, out var c2) ||
                !ushort.TryParse(lie.Text, out var c3) ||
                !ushort.TryParse(snA.Text, out var a) ||
                !ushort.TryParse(snC.Text, out var n) || n < 1 ||
                !ushort.TryParse(don.Text, out var dn))
            {
                MessageBox.Show($"{name} 工位地址配置有误，请检查是否为数字（寄存器数>=1）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            cfg.Trigger = t; cfg.Ceng = c1; cfg.Hang = c2; cfg.Lie = c3; cfg.SnAddr = a; cfg.SnCount = n; cfg.Done = dn;
            return true;
        }
    }
}
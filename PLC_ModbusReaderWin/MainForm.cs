using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PLC_ModbusReaderWin
{
    /// <summary>
    /// 统一的等比缩放器：不用 Form.Scale（它连窗体自身一起缩，窗口会自己变大），
    /// 而是按基准 Bounds/字号逐个控件重算位置、大小、字体。
    /// </summary>
    internal static class UiScaler
    {
        public static void Save(System.Windows.Forms.Control root,
                                System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Rectangle> bounds,
                                System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Font> fonts)
        {
            foreach (System.Windows.Forms.Control c in root.Controls)
            {
                bounds[c] = c.Bounds;
                fonts[c] = c.Font;
                Save(c, bounds, fonts);
            }
        }

        public static void Apply(System.Windows.Forms.Control root,
                                 System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Rectangle> bounds,
                                 System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Font> fonts,
                                 float sx, float sy, float k)
        {
            foreach (System.Windows.Forms.Control c in root.Controls)
            {
                System.Drawing.Rectangle r;
                System.Drawing.Font bf;
                if (bounds.TryGetValue(c, out r) && fonts.TryGetValue(c, out bf))
                {
                    float sz = bf.SizeInPoints * k;
                    if (sz < 4f) sz = 4f;
                    int x = (int)Math.Round(r.X * sx);
                    int y = (int)Math.Round(r.Y * sy);
                    if (c.AutoSize)
                    {
                        // 自适应控件：宽度由文字决定，只摆位置并换字号
                        if (Math.Abs(c.Font.SizeInPoints - sz) > 0.05f)
                            c.Font = new System.Drawing.Font(bf.FontFamily, sz, bf.Style, System.Drawing.GraphicsUnit.Point);
                        c.Location = new System.Drawing.Point(x, y);
                    }
                    else
                    {
                        int w = Math.Max(1, (int)Math.Round(r.Width * sx));
                        int h = Math.Max(1, (int)Math.Round(r.Height * sy));
                        c.Bounds = new System.Drawing.Rectangle(x, y, w, h);
                        if (Math.Abs(c.Font.SizeInPoints - sz) > 0.05f)
                            c.Font = new System.Drawing.Font(bf.FontFamily, sz, bf.Style, System.Drawing.GraphicsUnit.Point);
                    }
                }
                Apply(c, bounds, fonts, sx, sy, k);
            }
        }
    }

    /// <summary>主界面（逻辑部分）。控件在设计器文件 MainForm.Designer.cs 中，可直接拖拽调整。</summary>
    public partial class MainForm : Form
    {
        private AppConfig _cfg;

        private int _leftCount, _rightCount;
        private readonly List<EyeData> _leftList = new List<EyeData>();
        private readonly List<EyeData> _rightList = new List<EyeData>();
        private readonly HashSet<(ushort, short, short, short)> _pairedLeftKeys = new HashSet<(ushort, short, short, short)>();   // (工位, 层, 行, 列)
        private readonly HashSet<(ushort, short, short, short)> _pairedRightKeys = new HashSet<(ushort, short, short, short)>();  // (工位, 层, 行, 列)
        private string _pairSlot1 = null, _pairSlot2 = null;   // 组1/组2 的当前配对文字
        private bool _pairSlotRed1, _pairSlotRed2;             // 该组是否凑对（红色）
        /// <summary>已被MES绑定确认过的右眼SN：凑对时不能抢这些右眼</summary>
        private readonly HashSet<string> _mesMatchedRightSns = new HashSet<string>();
        private readonly Random _rnd = new Random();   // 屏蔽MES时随机配右眼

        // ===== 120 格状态面板（替代表格显示）=====
        private Panel _boardL, _boardR;
        private Label[] _cellsL, _cellsR;
        private readonly ToolTip _boardTip = new ToolTip();
        private static readonly System.Drawing.Color CO_Empty = System.Drawing.Color.FromArgb(0x16, 0x23, 0x3A);   // 空位置
        private static readonly System.Drawing.Color CO_Product = System.Drawing.Color.FromArgb(0xFF, 0x9F, 0x1C); // 有产品（橙）
        private static readonly System.Drawing.Color CO_Matched = System.Drawing.Color.FromArgb(0x2E, 0xCC, 0x71); // 已匹配（绿）

        private ModbusTcpClient _modbus;
        private CancellationTokenSource _cts;
        private readonly object _csvLock = new object();
        private int _todayCount;                        // 当天数量（跨批次累计当日读取的眼记录数）
        private DateTime _todayDate = DateTime.Now.Date;

        // ===== 窗体等比缩放 =====
        private System.Drawing.SizeF _designSize = new System.Drawing.SizeF(1128f, 700f);
        private bool _scaling;
        private System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Rectangle> _baseBounds;
        private System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Font> _baseFonts;
        private System.Windows.Forms.Timer _resizeTimer;


        /// <summary>工位编号（INT）转工位名：1=L1、2=L2、3=R1、4=R2；0 显示 ?</summary>
        /// <summary>长二维码只显示尾部 20 位（前面用 … 代替），保证一行放得下、两组都看得见</summary>
        private static string ShowTail(string sn)
        {
            if (string.IsNullOrEmpty(sn)) return "";
            if (sn.Length <= 20) return sn;
            return "…" + sn.Substring(sn.Length - 20);
        }

        /// <summary>右眼工位号 -> 写 PLC 用的编号：R1=1、R2=2（内部仍按 3/4 区分两个右工位）</summary>
        private static ushort RightStation(EyeData right)
        {
            ushort n = right.StationNo;
            if (n == 3) return 1;    // R1
            if (n == 4) return 2;    // R2
            return n;                // 已经是 1/2 的旧数据直接用
        }

        private static string StaName(bool isLeft, ushort no)
        {
            switch (no)
            {
                case 1: return "L1";
                case 2: return "L2";
                case 3: return "R1";
                case 4: return "R2";
                default: return "?";
            }
        }

        private struct EyeData
        {
            public short Station, Layer, Hole;   // 层、行、列
            public ushort StationNo;             // 工位编号：L1/R1=1，L2/R2=2
            public string Sn;
        }

        public MainForm()
        {
            InitializeComponent();
            _cfg = AppConfig.CreateDefault();
            _cfg.Load(AppConfig.ConfigPath(Application.StartupPath));   // 读回上次保存的配置
            ApplyTheme();         // 统一现代化外观（浅灰底、白卡片、扁平按钮、深色日志）
            UpdateConnLabel();
            LoadCsvOnStartup();   // 启动加载固定位置模板（层/行/列固定，SN由PLC读入更新）
        }

        // ==================== 界面主题 ====================
        private static readonly System.Drawing.Color TH_Bg = System.Drawing.Color.FromArgb(0x0A, 0x10, 0x1B);
        private static readonly System.Drawing.Color TH_Card = System.Drawing.Color.FromArgb(0x11, 0x1A, 0x2B);
        private static readonly System.Drawing.Color TH_Line = System.Drawing.Color.FromArgb(0x24, 0x36, 0x52);
        private static readonly System.Drawing.Color TH_Primary = System.Drawing.Color.FromArgb(0x16, 0x77, 0xFF);
        private static readonly System.Drawing.Color TH_PrimaryDark = System.Drawing.Color.FromArgb(0xBF, 0xE9, 0xFF);
        private static readonly System.Drawing.Color TH_Danger = System.Drawing.Color.FromArgb(0xFF, 0x4D, 0x6D);
        private static readonly System.Drawing.Color TH_Text = System.Drawing.Color.FromArgb(0xDC, 0xE6, 0xF5);
        private static readonly System.Drawing.Color TH_Sub = System.Drawing.Color.FromArgb(0x7C, 0x8D, 0xA6);
        private const string TH_Font = "微软雅黑";

        /// <summary>顶部一条青→蓝渐变强调线</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            try
            {
                var r = new System.Drawing.Rectangle(0, 0, Width, 3);
                using (var br = new System.Drawing.Drawing2D.LinearGradientBrush(r,
                       System.Drawing.Color.FromArgb(0x00, 0xD4, 0xFF), System.Drawing.Color.FromArgb(0x16, 0x77, 0xFF), 0f))
                    e.Graphics.FillRectangle(br, r);
            }
            catch { }
        }

        private void ApplyTheme()
        {
            BackColor = TH_Bg;
            Font = new System.Drawing.Font(TH_Font, 9F);

            try { Icon = null; } catch { }

            foreach (var g in new[] { grpL, grpR, grpPair, grpLog })
            {
                g.BackColor = TH_Card;
                g.ForeColor = TH_Text;
                g.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
            }

            // 连接栏：白卡片 + 正文/次要文字
            lblConn.BackColor = TH_Card;
            lblConn.ForeColor = TH_Text;
            lblConn.Font = new System.Drawing.Font(TH_Font, 9.5F);
            lblPlcState.BackColor = TH_Card;
            lblPlcState.Font = new System.Drawing.Font(TH_Font, 9.5F, System.Drawing.FontStyle.Bold);
            lblLeftProg.ForeColor = TH_Primary;
            lblLeftProg.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
            lblRightProg.ForeColor = TH_Primary;
            lblRightProg.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);

            lblCurrentPair.ForeColor = TH_Text;
            lblCurrentPair.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
            // 固定显示区域：不自动换行、超长用省略号，保证 组1/组2 四行永远都看得见
            lblCurrentPair.AutoSize = false;
            lblCurrentPair.MaximumSize = new System.Drawing.Size(0, 0);
            lblCurrentPair.AutoEllipsis = true;
            lblCurrentPair.SetBounds(12, 20, 404, 116);   // 卡片已加高，两组各留两行，长 SN 也不挤掉组2
            RefreshCurrentPairLabel();                    // 启动即显示“组1/组2”占位，不再是“--”
            lblTestResult.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = TH_Sub;
            lblStatus.Font = new System.Drawing.Font(TH_Font, 8.5F);

            foreach (var l in new[] { lblTestStation, lblGroup1, lblGroup2, lblTestSta, lblTestLay, lblTestHole,
                                      lblTest2Station, lblTest2Sta, lblTest2Lay, lblTest2Hole })
            {
                l.ForeColor = TH_Sub;
                l.BackColor = TH_Card;
                l.Font = new System.Drawing.Font(TH_Font, 9F);
            }

            foreach (var tb in new[] { txtTestStation, txtTestSta, txtTestLay, txtTestHole,
                                       txtTest2Station, txtTest2Sta, txtTest2Lay, txtTest2Hole })
            {
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.BackColor = System.Drawing.Color.FromArgb(0x0B, 0x16, 0x26);
                tb.ForeColor = TH_Text;
                tb.Font = new System.Drawing.Font(TH_Font, 9F);
            }

            chkShieldMES.ForeColor = TH_Text;
            chkShieldMES.BackColor = TH_Card;
            chkShieldMES.Font = new System.Drawing.Font(TH_Font, 9F);

            // 按钮：主按钮实心蓝 / 危险实心红 / 其余白底描边
            StyleButton(btnStart, TH_Primary, System.Drawing.Color.White, true);
            StyleButton(btnPair, TH_Primary, System.Drawing.Color.White, true);
            StyleButton(btnStop, TH_Danger, System.Drawing.Color.White, true);
            StyleButton(btnLoadCsv, TH_Card, TH_Text, false);
            StyleButton(btnClear, TH_Card, TH_Text, false);
            StyleButton(btnSettings, TH_Card, TH_Primary, false);
            StyleButton(btnTestPair, TH_Primary, System.Drawing.Color.White, true);

            StyleGrid(_leftGrid);
            StyleGrid(_rightGrid);

            BuildLensBoards();   // 用 120 格状态面板替代表格显示（橙=有产品，绿=已配对）

            // 日志：深色等宽控制台风格
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.BackColor = System.Drawing.Color.FromArgb(0x05, 0x09, 0x0F);
            txtLog.ForeColor = System.Drawing.Color.FromArgb(0xB8, 0xE4, 0xF5);
            try { txtLog.Font = new System.Drawing.Font("Consolas", 9F); } catch { txtLog.Font = new System.Drawing.Font(TH_Font, 9F); }
            try { txtLog.ScrollBars = ScrollBars.Vertical; } catch { }
        }

        // ==================== 120 格状态面板 ====================
        /// <summary>建两块状态面板（左眼/右眼各 120 格：两个工位 × 10 层 × 3 行 × 2 列），并隐藏原来的表格显示</summary>
        private void BuildLensBoards()
        {
            // 悬停提示：延迟短、窗口不在前台也显示，空白位置同样有提示
            _boardTip.ShowAlways = true;
            _boardTip.InitialDelay = 200;
            _boardTip.ReshowDelay = 100;
            _boardTip.AutoPopDelay = 8000;

            Label[] tmpL, tmpR;
            _boardL = BuildBoard(true, grpL, out tmpL);
            _cellsL = tmpL;
            _boardR = BuildBoard(false, grpR, out tmpR);
            _cellsR = tmpR;

            _leftGrid.Visible = false;    // 表格只作数据源，不再显示
            _rightGrid.Visible = false;

            RefreshBoards();
        }

        /// <summary>一块面板：10 层（行）× 12 格（工位1的 6 个位置 + 工位2的 6 个位置）</summary>
        private Panel BuildBoard(bool isLeft, Control parent, out Label[] cells)
        {
            var host = new Panel();
            host.Location = new System.Drawing.Point(10, 25);
            host.Size = new System.Drawing.Size(372, 270);
            host.BackColor = System.Drawing.Color.FromArgb(0x11, 0x1A, 0x2B);
            host.Name = isLeft ? "boardL" : "boardR";

            // 工位标准标识：L1 / L2（左眼）、R1 / R2（右眼）
            string p1 = isLeft ? "L1" : "R1";
            string p2 = isLeft ? "L2" : "R2";
            int i2 = 0;
            foreach (string nm in new[] { p1, p2 })
            {
                var hd = new Label();
                hd.Bounds = new System.Drawing.Rectangle(i2 == 0 ? 1 : 190, 0, i2 == 0 ? 185 : 181, 17);
                hd.Text = nm;
                hd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                hd.ForeColor = System.Drawing.Color.FromArgb(0x33, 0xD1, 0xF0);
                hd.BackColor = System.Drawing.Color.FromArgb(0x1B, 0x2A, 0x42);
                hd.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
                host.Controls.Add(hd);
                i2++;
            }

            cells = new Label[120];
            for (int lay = 0; lay < 10; lay++)
            {
                for (int c = 0; c < 12; c++)
                {
                    int idx = lay * 12 + c;
                    int x = c < 6 ? (1 + c * 31) : (190 + (c - 6) * 31);
                    int y = 18 + lay * 25;

                    var lb = new Label();
                    lb.Bounds = new System.Drawing.Rectangle(x, y, 29, 23);
                    lb.BackColor = CO_Empty;
                    lb.BorderStyle = BorderStyle.FixedSingle;
                    lb.Text = "";
                    lb.Tag = idx;
                    cells[idx] = lb;
                    host.Controls.Add(lb);
                }
            }

            // 两个工位之间的分隔线
            host.Paint += (s, e) =>
            {
                int midX = host.Width / 2;
                using (var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(0x3A, 0x56, 0x80), 1))
                    e.Graphics.DrawLine(pen, midX, 0, midX, host.Height - 1);
            };

            parent.Controls.Add(host);
            host.BringToFront();
            return host;
        }

        /// <summary>刷新两块面板的底色与悬停提示</summary>
        private void RefreshBoards()
        {
            if (InvokeRequired) { try { BeginInvoke(new Action(RefreshBoards)); } catch { } return; }
            if (_cellsL == null || _cellsR == null) return;
            UpdateBoard(true, _cellsL, _leftList, _pairedLeftKeys, 1);
            UpdateBoard(false, _cellsR, _rightList, _pairedRightKeys, 3);
        }

        private void UpdateBoard(bool isLeft, Label[] cells, List<EyeData> list,
                                 HashSet<(ushort, short, short, short)> paired, ushort baseSta)
        {
            // 位置 -> 记录 的索引（StationNo=0 的旧记录按第一个工位显示）
            var dict = new Dictionary<(ushort, short, short, short), EyeData>();
            foreach (var e in list)
            {
                dict[(e.StationNo, e.Station, e.Layer, e.Hole)] = e;
                if (e.StationNo == 0)
                {
                    var k2 = (baseSta, e.Station, e.Layer, e.Hole);
                    if (!dict.ContainsKey(k2)) dict[k2] = e;
                }
            }

            for (int lay = 0; lay < 10; lay++)
            {
                for (int c = 0; c < 12; c++)
                {
                    int idx = lay * 12 + c;
                    ushort sta = (ushort)(baseSta + (c / 6));           // 0~5 第一个工位，6~11 第二个工位
                    short st = (short)(lay + 1);                        // 层
                    short rowNo = (short)((c % 6) / 2 + 1);             // 行
                    short colNo = (short)((c % 6) % 2 + 1);             // 列
                    var key = (sta, st, rowNo, colNo);

                    EyeData e;
                    string sn = dict.TryGetValue(key, out e) && e.Sn != null ? e.Sn : "";
                    bool matched = paired.Contains(key);

                    var lb = cells[idx];
                    lb.BackColor = matched ? CO_Matched : (sn.Length > 0 ? CO_Product : CO_Empty);

                    string state = matched ? "已配对" : (sn.Length > 0 ? "待配对" : "空位置");
                    _boardTip.SetToolTip(lb,
                        StaName(isLeft, sta) + "  层" + st + " 行" + rowNo + " 列" + colNo
                        + "\nSN:" + (sn.Length > 0 ? sn : "（无产品）")
                        + "\n状态：" + state);
                }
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
            b.FlatAppearance.MouseOverBackColor = filled ? TH_PrimaryDark : System.Drawing.Color.FromArgb(0x18, 0x28, 0x40);
            b.FlatAppearance.MouseDownBackColor = filled ? TH_PrimaryDark : System.Drawing.Color.FromArgb(0x22, 0x33, 0x4D);
            b.UseVisualStyleBackColor = false;
        }

        private void StyleGrid(DataGridView g)
        {
            if (g == null) return;
            g.BackgroundColor = TH_Card;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = System.Drawing.Color.FromArgb(0x1B, 0x27, 0x40);
            g.RowHeadersVisible = false;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            g.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0x16, 0x23, 0x3A);
            g.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0x00, 0xD4, 0xFF);
            g.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(TH_Font, 9F, System.Drawing.FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0x16, 0x23, 0x3A);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            g.DefaultCellStyle.BackColor = TH_Card;
            g.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0xCF, 0xDD, 0xEE);
            g.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0x14, 0x39, 0x5E);
            g.DefaultCellStyle.SelectionForeColor = TH_PrimaryDark;
            g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.DefaultCellStyle.Padding = new Padding(2, 0, 2, 0);
            g.DefaultCellStyle.Font = new System.Drawing.Font(TH_Font, 9F);
            g.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0x0F, 0x18, 0x29);
            g.RowTemplate.Height = 27;
            g.RowTemplate.DefaultCellStyle.Padding = new Padding(2, 0, 2, 0);
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AllowUserToResizeRows = false;

            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;   // “是否可配对”表头折行显示
            // 列宽：按表头文字长度分配，总宽压进 372 的表格宽度内（不挤没 SN 列）
            if (g.Columns.Count >= 7)
            {
                g.Columns[0].Width = 42;   // 序号
                g.Columns[1].Width = 46;   // 工位
                g.Columns[2].Width = 32;   // 层
                g.Columns[3].Width = 32;   // 行
                g.Columns[4].Width = 32;   // 列
                g.Columns[5].Width = 70;   // SN码
                g.Columns[6].Width = 96;   // 是否可配对（表头 5 字，留足宽度不截断）
                g.ScrollBars = ScrollBars.Vertical;   // 保留竖向滚动条（120 行要能下拉），列宽已压进表格可用宽度
                for (int i = 0; i < 7; i++)
                {
                    g.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    g.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                    g.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                g.Columns[0].DefaultCellStyle.ForeColor = TH_Sub;
            }

            try
            {
                typeof(DataGridView).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null, g, new object[] { true });
            }
            catch { }
        }

        /// <summary>首次加载后，记录所有控件的基准位置/大小/字体</summary>
        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);
            // 关掉 Anchor：布局统一交给等比缩放，否则 Anchor 先拉伸、缩放再覆盖，会抖动并互相打架
            DisableAnchor(this);
            _baseBounds = new System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Rectangle>();
            _baseFonts = new System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Font>();
            SaveBase(this);
            _resizeTimer = new System.Windows.Forms.Timer();
            _resizeTimer.Interval = 60;   // 拖动过程防抖，松手后重排一次
            _resizeTimer.Tick += (s, ev) => { _resizeTimer.Stop(); DoScale(); };
            MinimumSize = new System.Drawing.Size(900, 620);
            DoScale();                     // 启动时窗口若大于设计尺寸，直接铺满
            DarkenNativeBars();   // 标题栏/滚动条跟着深色主题
        }

        /// <summary>把整棵控件树的 Anchor 清成 None（交给等比缩放统一布局）</summary>
        private void DisableAnchor(System.Windows.Forms.Control c)
        {
            c.Anchor = System.Windows.Forms.AnchorStyles.None;
            foreach (System.Windows.Forms.Control child in c.Controls) DisableAnchor(child);
        }

        /// <summary>把窗口标题栏、表格/日志滚动条切成深色（不用第三方库，走系统 API）</summary>
        private void DarkenNativeBars()
        {
            try
            {
                int dark = 1;
                try { Native.DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int)); } catch { }
                try { Native.DwmSetWindowAttribute(Handle, 19, ref dark, sizeof(int)); } catch { }
                try { Native.SetWindowTheme(_leftGrid.Handle, "DarkMode_Explorer", null); } catch { }
                try { Native.SetWindowTheme(_rightGrid.Handle, "DarkMode_Explorer", null); } catch { }
                try { Native.SetWindowTheme(txtLog.Handle, "DarkMode_Explorer", null); } catch { }
            }
            catch { }
        }

        private static class Native
        {
            [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
            public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

            [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
            public static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);
        }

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
                if (_baseBounds != null && _baseBounds.TryGetValue(c, out r)) c.Bounds = r;
                System.Drawing.Font f;
                if (_baseFonts != null && _baseFonts.TryGetValue(c, out f)) c.Font = f;
            }
            foreach (System.Windows.Forms.Control child in c.Controls) RestoreBase(child);
        }

        /// <summary>窗体大小改变时，所有控件按 ClientSize 相对设计尺寸等比缩放</summary>
        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            if (_scaling || _baseBounds == null || _resizeTimer == null) return;
            _resizeTimer.Stop();
            _resizeTimer.Start();
        }

        /// <summary>真正执行一次等比缩放</summary>
        private void DoScale()
        {
            if (_baseBounds == null || _baseFonts == null) return;
            float sx = (float)ClientSize.Width / _designSize.Width;
            float sy = (float)ClientSize.Height / _designSize.Height;
            if (sx <= 0.05f || sy <= 0.05f) return;
            _scaling = true;
            this.SuspendLayout();
            try
            {
                // 逐控件按基准重算（不调用 Form.Scale，避免窗体自身被一起缩放）
                UiScaler.Apply(this, _baseBounds, _baseFonts, sx, sy, Math.Min(sx, sy));
            }
            finally
            {
                this.ResumeLayout(true);
                _scaling = false;
            }
        }

        private void UpdateConnLabel()
        {
            lblConn.Text = $"IP:{_cfg.Ip}  端口:{_cfg.Port}  站号:{_cfg.Unit}  轮询:{_cfg.Interval}ms";
        }

        /// <summary>显示 PLC 连接状态（已连接=绿色，未连接=红色）</summary>
        private void SetPlcState(bool connected)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => SetPlcState(connected))); return; }
            lblPlcState.Text = connected ? "PLC: 已连接" : "PLC: 未连接";
            lblPlcState.ForeColor = connected ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        // ==================== 事件 ====================
        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (!VerifyPassword()) return;   // 地址设置需要密码
            string oldIp = _cfg.Ip; int oldPort = _cfg.Port; byte oldUnit = _cfg.Unit; int oldInterval = _cfg.Interval;
            using (var f = new SettingsForm(_cfg))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    _cfg.Save(AppConfig.ConfigPath(Application.StartupPath));   // 全部配置落盘
                    UpdateConnLabel();
                    Log($"地址设置已保存：{AppConfig.ConfigPath(Application.StartupPath)}");

                    // 连接参数变了：断开重连（轮询循环会自动重连）
                    if (oldIp != _cfg.Ip || oldPort != _cfg.Port || oldUnit != _cfg.Unit)
                    {
                        try { if (_modbus != null) _modbus.Close(); } catch { }
                        _modbus = null;
                        Log("PLC 连接参数已变更，将按新参数重连。");
                    }
                    // 轮询间隔变了：重启轮询
                    if (oldInterval != _cfg.Interval && _cts != null && !_cts.IsCancellationRequested)
                    {
                       // _cts.Cancel();
                      //  SetRunning(false);
                       // SetPlcState(false);
                        System.Threading.Thread.Sleep(150);
                        _cts = new CancellationTokenSource();
                        int intervalNew = _cfg.Interval;
                        CancellationToken tokenNew = _cts.Token;
                        SetRunning(true);
                        Task.Run(() => PollLoop(intervalNew, tokenNew));
                        Log($"轮询间隔已改为 {intervalNew}ms，轮询已重启。");
                    }
                }
            }
        }

        /// <summary>校验地址设置密码</summary>
        private bool VerifyPassword()
        {
            using (var dlg = new PasswordForm(PasswordForm.Mode.Verify))
            {
                dlg.TitleText = "地址设置需要密码";
                if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                if (dlg.OldPassword == _cfg.Password) return true;
            }
            MessageBox.Show("密码错误！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool _suppressShieldChk;

        /// <summary>屏蔽MES 开关（切换需密码）</summary>
        private void chkShieldMES_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressShieldChk) return;
            if (!VerifyPassword())
            {
                _suppressShieldChk = true;
                chkShieldMES.Checked = !chkShieldMES.Checked;
                _suppressShieldChk = false;
                return;
            }
            Log("屏蔽MES: " + chkShieldMES.Checked);
        }

        /// <summary>一键配对：手动直接计算配对总数/未配对数</summary>
        private void btnPair_Click(object sender, EventArgs e)
        {
            ComputePairStats();
        }

        /// <summary>手动配对测试：按 左眼 层/行/列 找右眼对应记录，输出右眼 层/行/列/SN</summary>
        /// <summary>手动配对：一次配两组（左2只+右2只），逻辑与PLC触发配对完全一致，只是坐标由界面输入而不是读PLC。
        /// 第2组坐标留空则只配第1组。</summary>
        private void btnTestPair_Click(object sender, EventArgs e)
        {
            bool anyRed = false;

            string res; bool coupled, mes;
            bool ok1 = TryPairManual("手动配对[第1组]", false, txtTestStation, txtTestSta, txtTestLay, txtTestHole, out res, out coupled, out mes);
            if (!ok1) anyRed = true; else anyRed |= coupled;
            string msg = "①" + (ok1 ? (coupled ? "凑对" : "匹配") : res);

            bool has2 = !string.IsNullOrWhiteSpace(txtTest2Sta.Text)
                     || !string.IsNullOrWhiteSpace(txtTest2Lay.Text)
                     || !string.IsNullOrWhiteSpace(txtTest2Hole.Text);
            if (has2)
            {
                bool ok2 = TryPairManual("手动配对[第2组]", true, txtTest2Station, txtTest2Sta, txtTest2Lay, txtTest2Hole, out res, out coupled, out mes);
                if (!ok2) anyRed = true; else anyRed |= coupled;
                msg += "   ②" + (ok2 ? (coupled ? "凑对" : "匹配") : res);
            }

            lblTestResult.Text = msg;
            lblTestResult.ForeColor = anyRed ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }

        /// <summary>按界面上的一组 工位(可留空)/层/行/列 配一对；返回 false 时 res 为失败原因</summary>
        private bool TryPairManual(string tag, bool secondGroup, TextBox staBox, TextBox cengBox, TextBox hangBox, TextBox lieBox,
                                   out string res, out bool coupled, out bool mesMatch)
        {
            coupled = false;
            mesMatch = false;

            if (!short.TryParse(cengBox.Text.Trim(), out short st) ||
                !short.TryParse(hangBox.Text.Trim(), out short lay) ||
                !short.TryParse(lieBox.Text.Trim(), out short hole))
            {
                res = "层/行/列没填或不是数字";
                return false;
            }

            // 工位：留空/0 = 不限；支持 1~4 或 L1/L2/R1/R2
            short kst = 0;
            string staText = staBox.Text.Trim();
            if (!string.IsNullOrEmpty(staText) && staText != "0")
            {
                ushort no = ParseStationNo(staText, true);
                if (no == 0) { res = "工位请填 1~4 或 L1/L2/R1/R2"; return false; }
                kst = (short)no;
            }

            return PairOne(tag, kst, st, lay, hole, secondGroup, _modbus != null, out res, out coupled, out mesMatch);
        }

        /// <summary>执行配对：先按SN找右眼未配对记录；SN匹配不到则凑一个右眼未配对记录（每次下料两个=1左+1右）。
        /// 配对成功则把左右两行高亮（SN匹配=绿色，凑对=红色），返回是否配对成功。</summary>
        /// <summary>执行配对：优先用MES返回的右眼SN匹配，其次按SN相同匹配；都匹配不到则凑一个右眼未配对记录（每次下料两个=1左+1右）。
        /// 配对成功则把左右两行高亮（匹配=绿色，凑对=红色），返回是否配对成功。</summary>
        private bool DoPair(EyeData left, string preferRightSn, int preferStation, bool randomPair, out EyeData right, out bool isCoupled)
        {
            // 站内优先：1号工位(L1)先找 R1、2号工位(L2)先找 R2；站内没有可用记录再放开到全部右眼
            EyeData hit = default(EyeData);
            Func<Func<EyeData, bool>, EyeData> findRight = pred =>
            {
                if (preferStation > 0)
                {
                    foreach (var r in _rightList)
                        if (r.StationNo == preferStation && pred(r)) return r;
                }
                foreach (var r in _rightList)
                    if (pred(r)) return r;
                return default(EyeData);
            };

            if (randomPair)
            {
                // 屏蔽MES：不再按二维码(SN)相同匹配，随机挑一只还没配过对的右眼（每次下料=1左+1右）
                var cands = new List<EyeData>();
                foreach (var r in _rightList)
                    if (!string.IsNullOrEmpty(r.Sn)
                        && !_pairedRightKeys.Contains((r.StationNo, r.Station, r.Layer, r.Hole))
                        && !_mesMatchedRightSns.Contains(r.Sn))
                        cands.Add(r);
                if (cands.Count > 0) hit = cands[_rnd.Next(cands.Count)];
                right = hit;
                isCoupled = false;                 // 随机配也算正常配对成功（不标红）
                if (hit.Sn == null) return false;  // 右眼没有可用记录
            }
            else
            {
                // 1) 优先用MES返回的右眼SN匹配
                if (!string.IsNullOrEmpty(preferRightSn))
                    hit = findRight(x => x.Sn == preferRightSn && !_pairedRightKeys.Contains((x.StationNo, x.Station, x.Layer, x.Hole)));

                // 2) 按SN相同匹配
                if (hit.Sn == null)
                    hit = findRight(x => x.Sn == left.Sn && !_pairedRightKeys.Contains((x.StationNo, x.Station, x.Layer, x.Hole)));

                right = hit;
                isCoupled = hit.Sn == null;   // 都没匹配成功，改为凑对
                if (isCoupled)
                {
                    // 凑对：只能配“都没法配对的产品”——右眼候选的SN在左眼集合中不存在，
                    // 且没有被MES绑定给别的左眼（否则会抢走本该MES配对的那只）
                    var leftSns = new HashSet<string>();
                    foreach (var v in _leftList) if (!string.IsNullOrEmpty(v.Sn)) leftSns.Add(v.Sn);
                    hit = findRight(x => !string.IsNullOrEmpty(x.Sn)          // 凑对必须有二维码，空SN的位置不能凑
                                         && !_pairedRightKeys.Contains((x.StationNo, x.Station, x.Layer, x.Hole))
                                         && !leftSns.Contains(x.Sn)
                                         && !_mesMatchedRightSns.Contains(x.Sn));
                    right = hit;
                    if (hit.Sn == null) return false;   // 右眼没有可凑对（无法配对）的记录
                }
            }

            _pairedLeftKeys.Add((left.StationNo, left.Station, left.Layer, left.Hole));
            _pairedRightKeys.Add((right.StationNo, right.Station, right.Layer, right.Hole));
            RefreshBoards();   // 已配对位置变绿

            // 显示当前配对的两只镜片（左 + 右）
            lblCurrentPair.Text = $"组1 左 {StaName(true, left.StationNo)} {left.Station}/{left.Layer}/{left.Hole} SN:{ShowTail(left.Sn)}\n    右 {StaName(false, right.StationNo)} {right.Station}/{right.Layer}/{right.Hole} SN:{ShowTail(right.Sn)}";
            lblCurrentPair.ForeColor = isCoupled ? System.Drawing.Color.Red : System.Drawing.Color.Green;

            var color = isCoupled ? System.Drawing.Color.Red : System.Drawing.Color.LightGreen;
            HighlightRow(_leftGrid, true, left.StationNo, left.Station, left.Layer, left.Hole, color);
            HighlightRow(_rightGrid, false, right.StationNo, right.Station, right.Layer, right.Hole, color);
            return true;
        }

        /// <summary>调用MES接口，用左眼SN查询绑定的右眼SN（返回result中lensType=R的SN）；失败返回null</summary>
        private string QueryRightSnFromMes(string leftSn)
        {
            if (string.IsNullOrEmpty(_cfg.MesApiUrl)) { Log("MES地址未配置"); return null; }
            try
            {
                Log($"MES查询: 左眼SN={leftSn}");
                var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(_cfg.MesApiUrl);
                req.Method = "POST";
                req.ContentType = "application/json";
                req.Timeout = 8000;
                string safeSn = (leftSn ?? "").Replace("\\", "").Replace("\"", "");
                string safeType = (_cfg.MesType ?? "").Replace("\\", "").Replace("\"", "").Trim();
                string body = string.IsNullOrEmpty(safeType)
                    ? "{\"SN\":\"" + safeSn + "\"}"
                    : "{\"SN\":\"" + safeSn + "\",\"TYPE\":\"" + safeType + "\"}";
                Log("MES请求: " + body);
                byte[] data = System.Text.Encoding.UTF8.GetBytes(body);
                req.ContentLength = data.Length;
                using (var s = req.GetRequestStream()) s.Write(data, 0, data.Length);
                using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
                using (var sr = new System.IO.StreamReader(resp.GetResponseStream(), System.Text.Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    Log("MES返回: " + json);
                    int rIdx = json.ToLower().IndexOf("\"lenstype\":\"r\"");
                    if (rIdx < 0) { Log("MES返回中无 lensType=R 记录"); return null; }
                    int objStart = json.LastIndexOf('{', rIdx);
                    if (objStart < 0) return null;
                    string obj = json.Substring(objStart);
                    var m = System.Text.RegularExpressions.Regex.Match(obj, "\"SN\"\\s*:\\s*\"([^\"]*)\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    return m.Success ? m.Groups[1].Value : null;
                }
            }
            catch (Exception ex) { Log("MES查询异常: " + ex.Message); return null; }
        }

        /// <summary>在表格中按 工位 + 层/行/列 定位行并设置背景色（工位为空或?时只按坐标）</summary>
        private void HighlightRow(DataGridView grid, bool isLeft, ushort stationNo, short st, short lay, short hole, System.Drawing.Color color)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                if (!RowMatchesPos(row, isLeft, stationNo, st, lay, hole)) continue;
                row.DefaultCellStyle.BackColor = color;
                return;
            }
        }

        /// <summary>表格某行是不是 工位+层/行/列 这个位置：数字比较，兼容 工位写 "1"/"L1"、层号带空格/文本</summary>
        private bool RowMatchesPos(DataGridViewRow row, bool isLeft, ushort stationNo, short st, short lay, short hole)
        {
            short rs, rl, rh;
            if (!short.TryParse(CellText(row, 2), out rs) ||
                !short.TryParse(CellText(row, 3), out rl) ||
                !short.TryParse(CellText(row, 4), out rh))
                return false;
            if (rs != st || rl != lay || rh != hole) return false;

            string cellSta = CellText(row, 1);
            if (string.IsNullOrEmpty(cellSta) || cellSta == "?") return true;   // 工位没填：只按坐标定位
            ushort rno = ParseStationNo(cellSta, isLeft);
            if (rno == 0) return true;
            return rno == stationNo;                                            // L1 与 L2 同坐标时不能互相顶掉
        }

        private static string CellText(DataGridViewRow row, int col)
        {
            var v = row.Cells[col].Value;
            return v == null ? "" : v.ToString().Trim();
        }

        /// <summary>手动加载 CSV（仅测试用），加载前先清空现有显示</summary>
        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            _leftGrid.Rows.Clear(); _rightGrid.Rows.Clear();
            _leftCount = 0; _rightCount = 0;
            _leftList.Clear(); _rightList.Clear();
            _pairedLeftKeys.Clear(); _pairedRightKeys.Clear();
            lblLeftProg.Text = "左眼 已读 0";
            lblRightProg.Text = "右眼 已读 0";
            int leftRows = LoadCsvIntoGrid(true);
            int rightRows = LoadCsvIntoGrid(false);
            if (leftRows + rightRows == 0)
                Log($"加载CSV没有数据：请把 CSV 放到 {Path.GetDirectoryName(_cfg.L1.CsvPath)}（表头 序号,工位,层,行,列,SN码,是否可配对）");
            else
                Log($"手动加载CSV完成：左眼 {leftRows} 条 / 右眼 {rightRows} 条");
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_cfg.Ip)) { Log("IP 不能为空，请先地址设置。"); return; }

            Log($"CSV 目录: {Path.GetDirectoryName(_cfg.L1.CsvPath)}");
            SetRunning(true);
            _cts = new CancellationTokenSource();
            await Task.Run(() => PollLoop(_cfg.Interval, _cts.Token));
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            SetRunning(false);
            SetPlcState(false);
            Log("已停止。");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        // ==================== 轮询主循环 ====================
        private void PollLoop(int interval, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    if (_modbus == null || !_modbus.Connected)
                    {
                        Log($"正在连接 {_cfg.Ip}:{_cfg.Port} ...");
                        _modbus = new ModbusTcpClient(_cfg.Ip, _cfg.Port, _cfg.Unit);
                        _modbus.Connect();
                        Log("连接成功。");
                        SetPlcState(true);
                    }

                    // 四个工位触发（L1 / L2 / R1 / R2 各自独立地址，分别读取）
                    foreach (var eyeCfg in _cfg.AllEyes())
                    {
                        if (_modbus.ReadInt16(eyeCfg.Trigger) == 10)
                        {
                            var d = ReadEye(eyeCfg);
                            _modbus.WriteSingleRegister(eyeCfg.Done, 0);              // 新一轮读取：先清上一轮的完成信号
                            Record(eyeCfg.IsLeft, d, eyeCfg.Name);
                            _modbus.WriteSingleRegister(eyeCfg.Trigger, 0);
                            _modbus.WriteSingleRegister(eyeCfg.Done, 10);              // 读取完成信号 = 1
                            Log($"{eyeCfg.Name} 触发位已复位，读取完成信号已置1 (地址 {eyeCfg.Done})。");
                        }
                    }

                    // 配对触发：一次触发配两组（第1组、第2组，各读一组左眼 层/行/列 键；左右只按SN/MES配对，不认工位），配对成功标绿
                    if (_modbus.ReadInt16(_cfg.PairTrigger) == 10)
                    {
                        int today = _todayCount;
                        Log($"当天数量: {today}");

                        try
                        {
                            PairGroup(1, _cfg.PairKeyCeng, _cfg.PairKeyHang, _cfg.PairKeyLie, false, _cfg.PairKeySta1);
                            PairGroup(2, _cfg.PairKey2Ceng, _cfg.PairKey2Hang, _cfg.PairKey2Lie, true, _cfg.PairKey2Sta);
                        }
                        catch (Exception ex) { Log($"[配对键读取错误] {ex.Message}"); }

                        _modbus.WriteSingleRegister(_cfg.PairTrigger, 0);
                        _modbus.WriteSingleRegister(1509, 10);
                        Log("配对触发位已复位。");
                    }

                    // 一键配对触发：PLC 触发一键配对（计算配对总数/未配对数），不删除CSV
                    if (_modbus.ReadInt16(_cfg.PairAllTrigger) == 10)
                    {
                             
                        ComputePairStats(true);                                    // 结果写回PLC后再置完成信号
                        _modbus.WriteSingleRegister(_cfg.PairAllTrigger, 0);
                        _modbus.WriteSingleRegister(_cfg.PairAllDone, 10);
                        Log("一键配对触发位已复位（触发值10）。");
                       // _modbus.WriteSingleRegister(1425, 10);
                    }
                    if (_modbus.ReadInt16(_cfg.PairAllTrigger) == 20)
                    {
                        OnPairingCompleted();
                        _modbus.WriteSingleRegister(_cfg.PairAllTrigger, 0);
                        _modbus.WriteSingleRegister(_cfg.PairAllDone, 20);
                        Log("配对完成事件触发位已复位。");
                    }
                    // 配对完成事件触发：PLC 触发时保存左右眼表格并按时间戳+名称存CSV，然后清除所有产品
                    //if (_modbus.ReadInt16(_cfg.PairDoneTrigger) == 1)
                    //{
                    //    OnPairingCompleted();
                    //    _modbus.WriteSingleRegister(_cfg.PairDoneTrigger, 0);
                    //    Log("配对完成事件触发位已复位。");
                    //}
                }
                catch (Exception ex)
                {
                    Log($"[错误] {ex.Message}");
                    try { _modbus?.Close(); } catch { }
                    _modbus = null;
                    SetPlcState(false);
                }

                ct.WaitHandle.WaitOne(interval);
            }
        }

        /// <summary>配对触发里的一组：按左眼 层/行/列 键找左眼记录（不限L1/L2），按SN/MES配出右眼并写回本组地址</summary>
        /// <summary>配对触发里的一组：读本组 工位/层/行/列 键，交给与手动配对同一套逻辑，并写回本组地址</summary>
        private bool PairGroup(int groupIndex, ushort cCeng, ushort cHang, ushort cLie, bool secondGroup, ushort cSta)
        {
            string tag = secondGroup ? "第2组" : "第1组";
            short kst = _modbus.ReadInt16(cSta);
            short kc = _modbus.ReadInt16(cCeng);
            short kh = _modbus.ReadInt16(cHang);
            short kl = _modbus.ReadInt16(cLie);
            Log($"配对键[{tag}]: 工位{(kst >= 1 && kst <= 4 ? StaName(true, (ushort)kst) : "不限")} 层{kc} 行{kh} 列{kl}");

            string text;
            bool coupled, mesMatch;
            return PairOne($"PLC配对[{tag}]", kst, kc, kh, kl, secondGroup, true, out text, out coupled, out mesMatch);
        }

        /// <summary>配对核心（PLC触发与手动配对共用）：
        /// 按 工位(0=不限) + 层/行/列 定位左眼（优先未配对的）；未屏蔽MES时先查MES绑定的右眼SN，
        /// 再按SN相同匹配，都配不上就凑对；标色、更新“当前配对”，并按 writeBack 写回PLC。</summary>
        private bool PairOne(string tag, short kst, short kc, short kh, short kl, bool secondGroup, bool writeBack,
                             out string resultText, out bool isCoupled, out bool isMesMatch)
        {
            resultText = "";
            isCoupled = false;
            isMesMatch = false;

            EyeData leftSnap = default(EyeData);
            string leftSn = null;
            string fail = null;
            Invoke(new Action(() =>
            {
                // 左眼按 工位(1=L1/2=L2) + 层/行/列 定位；工位写0时不限工位。优先取还没配对的那只
                bool staLimited = kst > 0 && kst <= 2;   // 指定了 L1/L2 时只在该工位里找，不会跑到另一个工位
                var left = _leftList.Find(x => (kst == 0 || kst > 2 || x.StationNo == kst)
                                            && x.Station == kc && x.Layer == kh && x.Hole == kl
                                            && !_pairedLeftKeys.Contains((x.StationNo, x.Station, x.Layer, x.Hole)));
                if (left.Sn == null && staLimited)
                    left = _leftList.Find(x => x.StationNo == kst && x.Station == kc && x.Layer == kh && x.Hole == kl);
                if (left.Sn == null && !staLimited)
                {
                    left = _leftList.Find(x => x.Station == kc && x.Layer == kh && x.Hole == kl
                                            && !_pairedLeftKeys.Contains((x.StationNo, x.Station, x.Layer, x.Hole)));
                    if (left.Sn == null)
                        left = _leftList.Find(x => x.Station == kc && x.Layer == kh && x.Hole == kl);
                }
                if (left.Sn == null)
                {
                    fail = staLimited
                        ? $"左眼未找到 (工位{StaName(true, (ushort)kst)} 层{kc} 行{kh} 列{kl})"
                        : $"左眼未找到 (层{kc} 行{kh} 列{kl})";
                    return;
                }
                if (_pairedLeftKeys.Contains((left.StationNo, left.Station, left.Layer, left.Hole)))
                { fail = $"左眼({StaName(true, left.StationNo)} 层{left.Station} 行{left.Layer} 列{left.Hole})已配过对，跳过"; return; }
                if (string.IsNullOrEmpty(left.Sn))
                { fail = $"左眼({StaName(true, left.StationNo)} 层{left.Station} 行{left.Layer} 列{left.Hole})没有二维码，不能配对"; return; }   // 没扫码不能配
                leftSnap = left;
                leftSn = left.Sn;
            }));
            if (string.IsNullOrEmpty(leftSn))
            {
                resultText = fail == null ? "左眼未找到" : fail;
                Log($"{tag}: {resultText}");
                return false;
            }

            // 未屏蔽MES：先用左眼SN查MES绑定的右眼SN；查不到 / 本地无此记录 → 继续凑对
            string mesRightSn = null;
            if (!chkShieldMES.Checked)
            {
                mesRightSn = QueryRightSnFromMes(leftSn);
                if (string.IsNullOrEmpty(mesRightSn))
                    Log($"{tag}: MES未查到绑定右眼SN(左SN:{leftSn})，改为凑对");
                else if (!_rightList.Exists(x => x.Sn == mesRightSn))
                    Log($"{tag}: MES右眼SN:{mesRightSn} 本地无此记录，改为凑对");
            }

            bool ok = false;
            bool coupled = false;
            EyeData rightSnap = default(EyeData);
            string msg = "";
            Invoke(new Action(() =>
            {
                EyeData right;
                if (DoPair(leftSnap, mesRightSn, 0, chkShieldMES.Checked, out right, out coupled))
                {
                    ok = true; rightSnap = right;
                    SetPairSlot(secondGroup, leftSnap, right, coupled);
                    string what = coupled
                        ? $"凑对右眼(SN不同): {StaName(false, right.StationNo)} 层{right.Station} 行{right.Layer} 列{right.Hole} SN:{right.Sn} (左SN:{leftSn})"
                        : (!string.IsNullOrEmpty(mesRightSn) && right.Sn == mesRightSn
                            ? $"MES匹配右眼: {StaName(false, right.StationNo)} 层{right.Station} 行{right.Layer} 列{right.Hole} SN:{right.Sn}"
                            : $"匹配右眼: {StaName(false, right.StationNo)} 层{right.Station} 行{right.Layer} 列{right.Hole} SN:{right.Sn}");
                    msg = what;
                    Log($"{tag}: 左({StaName(true, leftSnap.StationNo)} 层{leftSnap.Station} 行{leftSnap.Layer} 列{leftSnap.Hole} SN:{leftSnap.Sn}) → {what}");
                }
                else
                {
                    msg = "右眼无可用记录可凑对";
                    SetPairSlotFail(secondGroup);
                    Log($"{tag}: 右眼无可用记录可凑对 (SN:{leftSnap.Sn})");
                }
            }));


            resultText = ok ? msg : "右眼无可用记录可凑对";
            isCoupled = coupled;
            isMesMatch = !coupled && !string.IsNullOrEmpty(mesRightSn) && rightSnap.Sn == mesRightSn;
            if (ok && writeBack) WriteRightInfoToPlc(leftSn, rightSnap, secondGroup);
            return ok;
        }

        private EyeData ReadEye(EyeCfg cfg)
        {
            return new EyeData
            {
                Station   = _modbus.ReadInt16(cfg.Ceng),   // 层
                Layer     = _modbus.ReadInt16(cfg.Hang),   // 行
                Hole      = _modbus.ReadInt16(cfg.Lie),    // 列
                Sn        = ReadSnString(cfg.SnAddr, cfg.SnCount).Substring(0,14),
                StationNo = cfg.StationNo                  // 工位编号，写回PLC用
            };
        }

        private string ReadSnString(ushort startAddr, ushort count)
        {
            ushort[] regs = _modbus.ReadHoldingRegisters(startAddr, count);
            return DecodeAscii(regs, _cfg.SnSwapBytes);
        }

        /// <summary>记录：层/行/列是固定位置，按位置定位到模板行，只更新二维码(SN)列，不追加新行</summary>
        private void Record(bool isLeft, EyeData d, string name)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => Record(isLeft, d, name))); return; }

            var eye = isLeft ? _cfg.L1 : _cfg.R1;
            var grid = isLeft ? _leftGrid : _rightGrid;
            var list = isLeft ? _leftList : _rightList;

            // 按 工位 + 层/行/列 找固定位置模板行（工位优先，找不到再只按坐标找）
            int idx = list.FindIndex(x => x.StationNo == d.StationNo
                                       && x.Station == d.Station && x.Layer == d.Layer && x.Hole == d.Hole);
            if (idx < 0)
            {
                // 该工位在模板里没有这个位置：只有“工位未知(0)”的同坐标记录才能复用，
                // 否则追加一条，避免 L2 读到的SN覆盖 L1（L1/L2 同坐标的情况）
                idx = list.FindIndex(x => x.StationNo == 0
                                       && x.Station == d.Station && x.Layer == d.Layer && x.Hole == d.Hole);
            }
            if (idx >= 0)
            {
                // EyeData 是 struct，必须按索引回写
                var e = list[idx]; e.Sn = d.Sn; list[idx] = e;

                // 定位表格对应行（工位+层/行/列），只更新SN列，并重置"是否可配对"列
                string staName = StaName(isLeft, d.StationNo);
                bool rowFound = false;
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (!RowMatchesPos(row, isLeft, d.StationNo, d.Station, d.Layer, d.Hole)) continue;
                    row.Cells[1].Value = staName;
                    row.Cells[5].Value = d.Sn;
                    row.Cells[6].Value = "";
                    rowFound = true;
                    break;
                }
                if (!rowFound)
                    Log($"[提示] 表格里没有 {staName} 层{d.Station} 行{d.Layer} 列{d.Hole} 的模板行，SN 只更新到数据({d.Sn})，请检查CSV模板");
                // 重写CSV，保存这次SN更新
                SaveGridToCsv(grid, eye.CsvPath);
            }
            else
            {
                // 模板中没有该位置：兜底追加（兼容）
                int seq = list.Count + 1;
                AppendCsv(eye.CsvPath, d, seq);
                grid.Rows.Add(seq, StaName(isLeft, d.StationNo), d.Station, d.Layer, d.Hole, d.Sn, "");
                list.Add(d);
            }

            if (DateTime.Now.Date != _todayDate) { _todayDate = DateTime.Now.Date; _todayCount = 0; }
            _todayCount++;   // 累计当天数量

            // 进度 = 已填SN的固定位置数（实际已读数量）
            int filled = 0;
            foreach (var x in list) if (!string.IsNullOrEmpty(x.Sn)) filled++;
            if (isLeft) { _leftCount = filled; lblLeftProg.Text = $"左眼 已读 {_leftCount}"; }
            else        { _rightCount = filled; lblRightProg.Text = $"右眼 已读 {_rightCount}"; }

            lblStatus.Text = $"{name} 层{d.Station} 行{d.Layer} 列{d.Hole} 二维码={d.Sn} {DateTime.Now:HH:mm:ss}";
            Log($"{name} 层{d.Station} 行{d.Layer} 列{d.Hole} 二维码={d.Sn}");
            RefreshBoards();   // 读到产品 -> 对应格子变橙
        }

        private void AppendCsv(string file, EyeData d, int seq)
        {
            bool newFile = !File.Exists(file);
            lock (_csvLock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                using (var sw = new StreamWriter(file, true, Encoding.UTF8))
                {
                    if (newFile) sw.WriteLine("序号,工位,层,行,列,SN码,是否可配对");
                    sw.WriteLine($"{seq},{StaFileName(true, d.StationNo)},{d.Station},{d.Layer},{d.Hole},{EscapeCsv(d.Sn)},");
                }
            }
        }

        private static string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        // ==================== 配对（只统计数量） ====================
        /// <summary>一键配对：统计当前可配对数量（配对总数/未配对）与当前CSV记录数</summary>
        private void ComputePairStats(bool fromPlc = false)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => ComputePairStats(fromPlc))); return; }

            if (!chkShieldMES.Checked)
            {
                Log("未屏蔽MES：逐只调MES接口统计配对，请稍候...");
                Task.Run(() =>
                {
                    var localRightSns = new HashSet<string>();
                    foreach (var v in _rightList) if (!string.IsNullOrEmpty(v.Sn)) localRightSns.Add(v.Sn);

                    var leftMatchedSns = new HashSet<string>();
                    var rightMatchedSns = new HashSet<string>();
                    foreach (var v in _leftList)
                    {
                        if (string.IsNullOrEmpty(v.Sn)) continue;
                        string rightSn = QueryRightSnFromMes(v.Sn);
                        if (!string.IsNullOrEmpty(rightSn) && localRightSns.Contains(rightSn))
                        {
                            leftMatchedSns.Add(v.Sn);
                            rightMatchedSns.Add(rightSn);
                            _mesMatchedRightSns.Add(rightSn);
                        }
                    }
                    int mesLeftFilled = 0, mesRightFilled = 0;
                    foreach (var v in _leftList) if (!string.IsNullOrEmpty(v.Sn)) mesLeftFilled++;
                    foreach (var v in _rightList) if (!string.IsNullOrEmpty(v.Sn)) mesRightFilled++;
                    int mesPairs = leftMatchedSns.Count;
                    int mesLeftUnmatched = mesLeftFilled - mesPairs;
                    int mesRightUnmatched = mesRightFilled - rightMatchedSns.Count;
                    int mesUnpairedPairs = Math.Min(mesLeftUnmatched, mesRightUnmatched);
                    int mesTotal = _leftList.Count + _rightList.Count;

                    BeginInvoke(new Action(() =>
                    {
                        SetPairColumn(_leftGrid, leftMatchedSns);
                        SetPairColumn(_rightGrid, rightMatchedSns);
                        WritePairStatsToPlc(mesPairs, mesUnpairedPairs);
                        Log($"一键配对(MES) 可配对={mesPairs} 未配对={mesUnpairedPairs}对(左{mesLeftUnmatched} 右{mesRightUnmatched}) 总数量={mesTotal} (左{_leftList.Count} 右{_rightList.Count})");
                        if (fromPlc) SignalPairAllDone();
                    }));
                });
                return;
            }

            // 屏蔽MES = 随机配：不认二维码是否相同，每只有二维码的左眼都能配到一只有二维码的右眼
            int leftFilled = 0, rightFilled = 0;
            foreach (var v in _leftList) if (!string.IsNullOrEmpty(v.Sn)) leftFilled++;
            foreach (var v in _rightList) if (!string.IsNullOrEmpty(v.Sn)) rightFilled++;

            int total = _leftList.Count + _rightList.Count;

            int pairs = Math.Min(leftFilled, rightFilled);        // 可配对 = 两边都有码的较少一方
            int unpairedPairs = Math.Abs(leftFilled - rightFilled);// 多出来的单只（凑不成对）按“对”计
            int leftUnmatched = leftFilled - pairs;
            int rightUnmatched = rightFilled - pairs;

            // 表格“是否可配对”列：有码的前 pairs 只标 1，其余标 0
            SetPairColumnCount(_leftGrid, pairs);
            SetPairColumnCount(_rightGrid, pairs);

            // 一键配对：把 配对总数/未配对数 写回 PLC（手动按钮与PLC触发共用）
            WritePairStatsToPlc(pairs, unpairedPairs);

            Log($"一键配对(屏蔽MES随机配) 可配对={pairs} 未配对={unpairedPairs}对(左有码{leftFilled} 右有码{rightFilled}) 总数量={total} (左{_leftList.Count} 右{_rightList.Count})");
            if (fromPlc) SignalPairAllDone();
        }

        /// <summary>一键配对后把 配对总数(可配对数)/未配对数 写回 PLC 两个地址</summary>
        private void WritePairStatsToPlc(int pairs, int unpairedPairs)
        {
            if (_modbus == null) { Log("未连接PLC，跳过写回配对统计"); return; }
            try
            {
                _modbus.WriteSingleRegister(_cfg.PairTotalAddr, (ushort)Math.Max(0, pairs));
               // _modbus.WriteSingleRegister(_cfg.PairUnpairedAddr, (ushort)Math.Max(0, unpairedPairs));
                Log($"已写回PLC: 配对总数={pairs} 未配对数={unpairedPairs} (地址 {_cfg.PairTotalAddr}/{_cfg.PairUnpairedAddr})");
            }
            catch (Exception ex) { Log($"[写回PLC配对统计失败] {ex.Message}"); }

            WritePairResultsToPlc();   // 再把每个位置的配对结果按 BOOL 数组写回
        }

        /// <summary>一键配对结果按位置写回 PLC：每个位置一个 BOOL（1=可配对，0=不可配对）。
        /// 地址 = 工位起址 + (层-1)*行数*列数 + (行-1)*列数 + (列-1)，每个元素占 1 个地址（1 字节）。</summary>
        private void WritePairResultsToPlc()
        {
            if (_modbus == null) return;

            int rows = Math.Max(1, (int)_cfg.PairResRows);
            int cols = Math.Max(1, (int)_cfg.PairResCols);
            int written = 0, skipped = 0;

            try
            {
                foreach (var grid in new[] { _leftGrid, _rightGrid })
                {
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string sta = row.Cells[1].Value == null ? "" : row.Cells[1].Value.ToString();
                        ushort baseAddr = PairResultBase(sta);
                        if (baseAddr == 0) continue;

                        short st, lay, hole;
                        if (!short.TryParse(row.Cells[2].Value == null ? "" : row.Cells[2].Value.ToString(), out st) ||
                            !short.TryParse(row.Cells[3].Value == null ? "" : row.Cells[3].Value.ToString(), out lay) ||
                            !short.TryParse(row.Cells[4].Value == null ? "" : row.Cells[4].Value.ToString(), out hole))
                            continue;

                        if (st < 1 || lay < 1 || hole < 1 || lay > rows || hole > cols) { skipped++; continue; }

                        int idx = (st - 1) * rows * cols + (lay - 1) * cols + (hole - 1);
                        bool canPair = row.Cells[6].Value != null && row.Cells[6].Value.ToString() == "1";
                        _modbus.WriteSingleRegister((ushort)(baseAddr + idx), canPair ? (ushort)1 : (ushort)0);
                        written++;
                    }
                }
                Log($"一键配对结果已写回PLC：{written} 个位置（1=可配对 0=不可配对），越界跳过 {skipped} 个");
            }
            catch (Exception ex) { Log($"[写回配对结果失败] {ex.Message}"); }
        }

        /// <summary>某工位（L1/L2/R1/R2）的配对结果起始地址</summary>
        private ushort PairResultBase(string sta)
        {
            switch (sta)
            {
                case "L1": return _cfg.PairResL1;
                case "L2": return _cfg.PairResL2;
                case "R1": return _cfg.PairResR1;
                case "R2": return _cfg.PairResR2;
                default: return 0;
            }
        }

        /// <summary>一键配对统计已全部写回PLC后，把完成信号置 1（PLC 据此判断本轮一键配对结束）</summary>
        private void SignalPairAllDone()
        {
            if (_modbus == null) { Log("未连接PLC，一键配对完成信号未写。"); return; }
            try
            {
                _modbus.WriteSingleRegister(_cfg.PairAllDone, 10);
                Log($"一键配对完成信号已置1 (地址 {_cfg.PairAllDone})");
            }
            catch (Exception ex) { Log($"[一键配对完成信号写入失败] {ex.Message}"); }
        }

        /// <summary>记录某组的当前配对结果，并把“当前配对”刷新成两组同时显示</summary>
        private void SetPairSlot(bool secondGroup, EyeData left, EyeData right, bool coupled)
        {
            string head = secondGroup ? "组2" : "组1";
            string text = coupled
                ? $"{head} 左 {StaName(true, left.StationNo)} {left.Station}/{left.Layer}/{left.Hole} SN:{ShowTail(left.Sn)} (凑对)"
                : $"{head} 左 {StaName(true, left.StationNo)} {left.Station}/{left.Layer}/{left.Hole} SN:{ShowTail(left.Sn)}";
            text += $"\n    右 {StaName(false, right.StationNo)} {right.Station}/{right.Layer}/{right.Hole} SN:{ShowTail(right.Sn)}";

            if (secondGroup) { _pairSlot2 = text; _pairSlotRed2 = coupled; }
            else { _pairSlot1 = text; _pairSlotRed1 = coupled; }
            RefreshCurrentPairLabel();
        }

        /// <summary>某组没配上时，把该组显示成未配对</summary>
        private void SetPairSlotFail(bool secondGroup)
        {
            string text = (secondGroup ? "组2" : "组1") + " 左 --\n    右 未配对";
            if (secondGroup) { _pairSlot2 = text; _pairSlotRed2 = true; }
            else { _pairSlot1 = text; _pairSlotRed1 = true; }
            RefreshCurrentPairLabel();
        }

        /// <summary>“当前配对”统一显示：组1 与 组2 两组（凑对任意一组则整体标红）</summary>
        private void RefreshCurrentPairLabel()
        {
            string s1 = _pairSlot1 == null ? "组1 左 --\n    右 --" : _pairSlot1;
            string s2 = _pairSlot2 == null ? "组2 左 --\n    右 --" : _pairSlot2;
            lblCurrentPair.Text = s1 + "\n" + s2;
            lblCurrentPair.ForeColor = (_pairSlot1 == null && _pairSlot2 == null) ? TH_Sub   // 还没配对时用灰色占位
                : ((_pairSlotRed1 || _pairSlotRed2) ? System.Drawing.Color.Red : System.Drawing.Color.Green);
        }

        /// <summary>配对触发成功后：把右眼 工位/层/行/列/二维码(SN) 和 左眼二维码(SN) 写回 PLC（两组地址，第1组→ROut*，第2组→ROut2*）</summary>
        private void WriteRightInfoToPlc(string leftSn, EyeData right, bool secondGroup)
        {
            if (_modbus == null) { Log("右眼信息写回PLC: 未连接，跳过。"); return; }
            try
            {
                ushort aSta = secondGroup ? _cfg.ROut2Station : _cfg.ROutStation;
                ushort aCeng = secondGroup ? _cfg.ROut2Ceng : _cfg.ROutCeng;
                ushort aHang = secondGroup ? _cfg.ROut2Hang : _cfg.ROutHang;
                ushort aLie = secondGroup ? _cfg.ROut2Lie : _cfg.ROutLie;
                ushort aSn = secondGroup ? _cfg.ROut2Sn : _cfg.ROutSn;
                ushort aLSn = secondGroup ? _cfg.LOutSn2 : _cfg.LOutSn1;
                ushort rSta = RightStation(right);                                  // 写 PLC 的编号：R1→1、R2→2
                _modbus.WriteSingleRegister(aSta, rSta);                            // 右眼工位：1=R1，2=R2
                _modbus.WriteSingleRegister(aCeng, (ushort)right.Station);          // 层
                _modbus.WriteSingleRegister(aHang, (ushort)right.Layer);            // 行
                _modbus.WriteSingleRegister(aLie, (ushort)right.Hole);              // 列
                WriteSnToRegisters(aSn, right.Sn, _cfg.R1.SnCount);
                WriteSnToRegisters(aLSn, leftSn, _cfg.L1.SnCount);                  // 左眼镜片二维码
                Log($"配对信息已写回PLC[{(secondGroup ? "第2组" : "第1组")}]: 右眼 {StaName(false, right.StationNo)}(写PLC工位{rSta}) 层{right.Station} 行{right.Layer} 列{right.Hole} SN:{right.Sn} (地址 {aSta}/{aCeng}/{aHang}/{aLie}/{aSn})；左眼 SN:{leftSn} (地址 {aLSn})");
            }
            catch (Exception ex) { Log($"[右眼信息写回错误] {ex.Message}"); }
        }

        /// <summary>把字符串SN写到起始地址起的连续寄存器（每寄存器2个ASCII字符，高字节在前）；用功能码16批量写，一次写完整</summary>
        private void WriteSnToRegisters(ushort startAddr, string sn, int count)
        {
            if (string.IsNullOrEmpty(sn)) sn = "";
            ushort[] regs = new ushort[count];
            for (int i = 0; i < count; i++)
            {
                int hi = i * 2 < sn.Length ? sn[i * 2] : 0;
                int lo = i * 2 + 1 < sn.Length ? sn[i * 2 + 1] : 0;
                regs[i] = _cfg.SnSwapBytes ? (ushort)((lo << 8) | hi) : (ushort)((hi << 8) | lo);
            }
            _modbus.WriteHoldingRegisters(startAddr, regs);
        }

        /// <summary>按SN是否在对方集合中，把“是否可配对”列填成 1/0</summary>
        private void SetPairColumn(DataGridView grid, HashSet<string> otherSns)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                var sn = row.Cells[5].Value?.ToString() ?? "";      // 5=SN码，6=是否可配对（原来列号错一位，把SN覆盖成1/0了）
                bool matched = !string.IsNullOrEmpty(sn) && otherSns.Contains(sn);
                row.Cells[6].Value = matched ? "1" : "0";
                // 一键配对只填 1/0，不标色（仅手动配对 / PLC触发配对 才显示绿色）
            }
        }

        /// <summary>屏蔽MES（随机配）用：表格里有二维码的前 n 只标 1（可配对），其余标 0</summary>
        private void SetPairColumnCount(DataGridView grid, int n)
        {
            int k = 0;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                var sn = row.Cells[5].Value?.ToString() ?? "";
                bool has = !string.IsNullOrEmpty(sn);
                if (has) k++;
                row.Cells[6].Value = (has && k <= n) ? "1" : "0";
            }
        }

        /// <summary>配对完成：保存左右眼表格为时间戳+名称的CSV，并清除所有产品数据</summary>
        private void OnPairingCompleted()
        {
            if (InvokeRequired) { Invoke(new Action(OnPairingCompleted)); return; }   // 由轮询线程触发，切回UI线程再读表格
            string dir = Path.GetDirectoryName(_cfg.L1.CsvPath);
            string ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string leftName = Path.GetFileNameWithoutExtension(_cfg.L1.CsvPath);
            string rightName = Path.GetFileNameWithoutExtension(_cfg.R1.CsvPath);
            try
            {
                SaveGridToCsv(_leftGrid, Path.Combine(dir, $"{leftName}_{ts}.csv"));
                SaveGridToCsv(_rightGrid, Path.Combine(dir, $"{rightName}_{ts}.csv"));
                Log($"配对完成已保存：{leftName}_{ts}.csv / {rightName}_{ts}.csv");
            }
            catch (Exception ex) { Log($"配对完成保存失败: {ex.Message}"); }

            ClearProducts();
        }

        /// <summary>把表格内容（含序号）写入 CSV</summary>
        private void SaveGridToCsv(DataGridView grid, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.WriteLine("序号,工位,层,行,列,SN码,是否可配对");
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    var cells = new List<string>();
                    for (int c = 0; c < grid.Columns.Count; c++)
                        cells.Add(row.Cells[c].Value?.ToString() ?? "");
                    sw.WriteLine(string.Join(",", cells));
                }
            }
        }

        /// <summary>清除所有产品数据（当天数量保留）</summary>
        private void ClearProducts()
        {
            if (InvokeRequired) { Invoke(new Action(ClearProducts)); return; }
           // _cts?.Cancel();
          // SetRunning(false);
            ClearSnsKeepPositions();
            Log("已清除产品数据：SN 与“是否可配对”已清空，位置行保留（当天数量保留）。");
        }

        /// <summary>只清 SN 列和“是否可配对”列，工位/层/行/列 位置行一律保留（表格与CSV同步清）</summary>
        private void ClearSnsKeepPositions()
        {
            foreach (var grid in new[] { _leftGrid, _rightGrid })
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    row.Cells[5].Value = "";      // SN码
                    row.Cells[6].Value = "";      // 是否可配对
                }
            }

            for (int i = 0; i < _leftList.Count; i++) { var e = _leftList[i]; e.Sn = ""; _leftList[i] = e; }
            for (int i = 0; i < _rightList.Count; i++) { var e = _rightList[i]; e.Sn = ""; _rightList[i] = e; }

            _leftCount = 0; _rightCount = 0;
            _pairedLeftKeys.Clear(); _pairedRightKeys.Clear();
            lblLeftProg.Text = "左眼 已读 0";
            lblRightProg.Text = "右眼 已读 0";
            _pairSlot1 = null; _pairSlot2 = null; _pairSlotRed1 = false; _pairSlotRed2 = false;
            RefreshCurrentPairLabel();

            // CSV 同步：把清空后的表格写回模板（位置行保留，SN/是否可配对为空）
            try { SaveGridToCsv(_leftGrid, _cfg.L1.CsvPath); } catch (Exception ex) { Log($"[清空CSV失败] 左眼 {ex.Message}"); }
            try { SaveGridToCsv(_rightGrid, _cfg.R1.CsvPath); } catch (Exception ex) { Log($"[清空CSV失败] 右眼 {ex.Message}"); }

            RefreshBoards();   // 清空后格子回到空位置色
        }

        // ==================== 启动时加载 CSV ====================
        private void LoadCsvOnStartup()
        {
            LoadCsvIntoGrid(true);
            LoadCsvIntoGrid(false);
        }

        /// <summary>把模板CSV加载进表格；模板缺失或只有表头时，自动回退到 .bak 或最近一次归档CSV，并还原成模板</summary>
        private int LoadCsvIntoGrid(bool isLeft)
        {
            var eye = isLeft ? _cfg.L1 : _cfg.R1;
            var grid = isLeft ? _leftGrid : _rightGrid;
            string tag = isLeft ? "左眼" : "右眼";

            string src = PrepareCsvSource(eye.CsvPath, tag);
            if (src == null)
            {
                Log($"{tag} 未找到可用CSV：{eye.CsvPath}");
                return 0;
            }

            int dataRows = 0;
            int skipped = 0;   // 位置非法（层/行/列不是数字）被跳过的脏行
            int seq = 1;
            int totalRows = CsvDataRows(src);
            int halfRows = (totalRows + 1) / 2;   // 旧CSV没有工位信息：按行数平分给同侧两个工位（L1/R1 上半，L2/R2 下半）
            int rowIdx = 0;
            try
            {
                bool headerSkipped = false;
                foreach (var line in File.ReadLines(src, Encoding.UTF8))
                {
                    if (!headerSkipped) { headerSkipped = true; continue; }   // 跳过表头
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = CsvSplitLine(line);
                    if (parts.Count < 5) continue;

                    // 新格式7列：序号,工位,层,行,列,SN码,是否可配对；兼容旧6列（序号,层,行,列,SN,配对）和5列
                    bool hasSta = parts.Count >= 7;
                    int ds = parts.Count >= 6 ? 1 : 0;
                    string staStr = hasSta ? parts[1].Trim() : "";
                    int off = hasSta ? 2 : ds;
                    var stStr = parts[off]; var layStr = parts[off + 1]; var holeStr = parts[off + 2];
                    var sn = parts[off + 3];
                    var pair = parts.Count > off + 4 ? parts[off + 4] : "";
                    ushort staNo = ParseStationNo(staStr, isLeft);
                    if (staNo == 0)
                        staNo = rowIdx < halfRows
                            ? (isLeft ? (ushort)1 : (ushort)3)    // 左 L1 / 右 R1
                            : (isLeft ? (ushort)2 : (ushort)4);   // 左 L2 / 右 R2
                    staStr = StaName(isLeft, staNo);

                    if (short.TryParse(stStr, out var st) &&
                        short.TryParse(layStr, out var lay) && short.TryParse(holeStr, out var hole))
                    {
                        grid.Rows.Add(seq++, staStr, stStr, layStr, holeStr, sn, pair);
                        dataRows++;
                        rowIdx++;

                        var ed = new EyeData { Station = st, Layer = lay, Hole = hole, Sn = sn, StationNo = staNo };
                        if (isLeft) _leftList.Add(ed);
                        else _rightList.Add(ed);
                    }
                    else
                    {
                        // 脏行（例如“层”写成 R1）：不占表格行、不计入条数，只在日志里提示
                        skipped++;
                    }
                }

                if (isLeft) lblLeftProg.Text = $"左眼 已加载 {dataRows}";
                else lblRightProg.Text = $"右眼 已加载 {dataRows}";

                RefreshBoards();   // CSV 里的 SN 直接显示到格子上

                if (dataRows > 0)
                    Log($"{tag} 已从 {Path.GetFileName(src)} 加载 {dataRows} 条。"
                        + (skipped > 0 ? $"（另有 {skipped} 行位置非法已跳过）" : ""));
                else
                    Log($"{tag} 的CSV只有表头、没有数据行：{Path.GetFileName(src)}");
                return dataRows;
            }
            catch (Exception ex)
            {
                Log($"{tag} 加载CSV失败: {ex.Message}");
                return 0;
            }
        }

        /// <summary>找可用CSV：模板有数据直接用；否则用 .bak；再否则用同目录最新的“名称_时间戳.csv”，找到后复制回模板路径</summary>
        private string PrepareCsvSource(string csvPath, string tag)
        {
            if (CsvHasData(csvPath)) return csvPath;

            string dir = Path.GetDirectoryName(csvPath);
            string name = Path.GetFileNameWithoutExtension(csvPath);

            string bak = csvPath + ".bak";
            if (CsvHasData(bak))
            {
                try
                {
                    Directory.CreateDirectory(dir);
                    File.Copy(bak, csvPath, true);
                    Log($"{tag} 模板 {name}.csv 缺失或为空，已用备份 {name}.csv.bak 还原（{CsvDataRows(bak)} 行）。");
                    return csvPath;
                }
                catch (Exception ex) { Log($"{tag} 用备份还原失败: {ex.Message}"); }
            }

            if (Directory.Exists(dir))
            {
                DateTime newest = DateTime.MinValue;
                string newestFile = null;
                foreach (var f in Directory.GetFiles(dir, name + "_*.csv"))
                {
                    if (!CsvHasData(f)) continue;
                    var wt = File.GetLastWriteTime(f);
                    if (wt > newest) { newest = wt; newestFile = f; }
                }
                if (newestFile != null)
                {
                    try
                    {
                        File.Copy(newestFile, csvPath, true);
                        Log($"{tag} 模板 {name}.csv 缺失或为空，已用最近归档 {Path.GetFileName(newestFile)} 还原（{CsvDataRows(newestFile)} 行）。");
                        return csvPath;
                    }
                    catch (Exception ex) { Log($"{tag} 用归档还原失败: {ex.Message}"); }
                }
            }
            return null;
        }

        /// <summary>CSV 是否有数据行（不含表头）</summary>
        private static bool CsvHasData(string path)
        {
            return File.Exists(path) && CsvDataRows(path) > 0;
        }

        /// <summary>统计 CSV 数据行数（忽略表头和空行）</summary>
        private static int CsvDataRows(string path)
        {
            try
            {
                int n = 0; bool headerSkipped = false;
                foreach (var line in File.ReadLines(path, Encoding.UTF8))
                {
                    if (!headerSkipped) { headerSkipped = true; continue; }
                    if (!string.IsNullOrWhiteSpace(line)) n++;
                }
                return n;
            }
            catch { return 0; }
        }

        private void ClearAll()
        {
            if (InvokeRequired) { Invoke(new Action(ClearAll)); return; }
          //  _cts?.Cancel();
           // SetRunning(false);
            ClearSnsKeepPositions();      // 位置行保留，只清 SN 与“是否可配对”
            _todayCount = 0;
            _todayDate = DateTime.Now.Date;
            Log("已清空：SN 与“是否可配对”已清空，位置行保留（CSV 已同步）。");
        }

        /// <summary>把 CSV 里的工位字段解析成编号：支持 L1/L2/R1/R2 和 1/2/3/4，解析不了返回 0</summary>
        private static ushort ParseStationNo(string s, bool isLeft)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.Trim().ToUpperInvariant();
            if (s.StartsWith("L")) return s.Contains("1") ? (ushort)1 : (ushort)(s.Contains("2") ? 2 : 0);
            if (s.StartsWith("R")) return s.Contains("1") ? (ushort)3 : (ushort)(s.Contains("2") ? 4 : 0);
            ushort n;
            if (ushort.TryParse(s, out n))
            {
                if (isLeft) return (n == 1 || n == 2) ? n : (ushort)0;         // 左眼只有 L1=1、L2=2
                if (n == 1 || n == 2) return (ushort)(n + 2);                  // 右眼旧数据 1/2 → R1=3、R2=4
                if (n == 3 || n == 4) return n;                               // 右眼正式编号
            }
            return 0;
        }

        /// <summary>编号转工位名（用于写 CS 列的工位文字）</summary>
        private static string StaFileName(bool isLeft, ushort no)
        {
            return StaName(isLeft, no) == "?" ? "" : StaName(isLeft, no);
        }

        private static List<string> CsvSplitLine(string line)
        {
            var result = new List<string>();
            var cur = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"') { cur.Append('"'); i++; }
                        else inQuotes = false;
                    }
                    else cur.Append(c);
                }
                else
                {
                    if (c == '"') inQuotes = true;
                    else if (c == ',') { result.Add(cur.ToString()); cur.Clear(); }
                    else cur.Append(c);
                }
            }
            result.Add(cur.ToString());
            return result;
        }

        private void Log(string msg)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => Log(msg))); return; }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}" + Environment.NewLine);
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        private void SetRunning(bool running)
        {
            if (InvokeRequired) { BeginInvoke(new Action<bool>(SetRunning), running); return; }   // 轮询线程里也会调，必须回UI线程
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _modbus?.Close();
            base.OnFormClosing(e);
        }

        // ============ 二维码解码 ============
        private static string DecodeAscii(ushort[] regs, bool swap = false)
        {
            var sb = new StringBuilder(regs.Length * 2);
            foreach (ushort r in regs)
            {
                byte hi = (byte)(r >> 8);
                byte lo = (byte)(r & 0xFF);
                byte first = swap ? lo : hi;
                byte second = swap ? hi : lo;
                if (first != 0) sb.Append((char)first);
                if (second != 0) sb.Append((char)second);
            }
            return sb.ToString().Trim('\0', ' ');
        }

        private static string DecodeUnicode(ushort[] regs)
        {
            var sb = new StringBuilder(regs.Length);
            foreach (ushort r in regs)
                if (r != 0) sb.Append((char)r);
            return sb.ToString().Trim('\0', ' ');
        }
    }

    /// <summary>科技感卡片容器：圆角深色卡片、细发光边框、左侧强调条标题（替代原生 GroupBox 边框）</summary>
    public class TechGroup : GroupBox
    {
        public System.Drawing.Color CardBorder = System.Drawing.Color.FromArgb(0x24, 0x36, 0x52);
        public System.Drawing.Color Accent = System.Drawing.Color.FromArgb(0x00, 0xD4, 0xFF);
        public System.Drawing.Color TitleColor = System.Drawing.Color.FromArgb(0xE8, 0xF4, 0xFF);

        public TechGroup()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var rect = new System.Drawing.Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundRect(rect, 8))
            {
                using (var b = new System.Drawing.SolidBrush(BackColor)) g.FillPath(b, path);
                using (var p = new System.Drawing.Pen(CardBorder, 1)) g.DrawPath(p, path);
            }

            // 标题左侧强调条 + 标题文字
            int titleH = string.IsNullOrEmpty(Text) ? 0 : 18;
            if (titleH > 0)
            {
                using (var ab = new System.Drawing.SolidBrush(Accent)) g.FillRectangle(ab, 12, 8, 3, 14);
                using (var tb = new System.Drawing.SolidBrush(TitleColor)) g.DrawString(Text, Font, tb, 20, 5);
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundRect(System.Drawing.Rectangle r, int rad)
        {
            int d = rad * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
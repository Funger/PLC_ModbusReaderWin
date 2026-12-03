using System;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modbus.Device;   // 需通过 NuGet 安装 NModbus4（或 NModbus）

namespace PlcModbusReaderWin
{
    /// <summary>
    /// Modbus TCP 读取 窗体程序：
    ///   轮询触发地址(默认1000)，读到触发信号(=1)后读取 工位号、层数、穴位号、SN码，
    ///   支持界面配置 IP/端口/各地址，开始/停止轮询，断线自动重连。
    /// </summary>
    public class MainForm : Form
    {
        // ==================== 控件 ====================
        private TextBox txtIp, txtPort;
        private TextBox txtTrigger, txtStation, txtLayer, txtHole, txtSnAddr, txtSnCount;
        private Label  lblStation, lblLayer, lblHole, lblSn, lblStatus;
        private Button btnStart, btnStop;
        private CheckBox chkAutoReset;
        private NumericUpDown numInterval;
        private ListBox lstLog;

        // ==================== 运行状态 ====================
        private TcpClient _client;
        private ModbusIpMaster _master;
        private CancellationTokenSource _cts;
        private volatile bool _running;

        public MainForm()
        {
            InitUi();
        }

        private void InitUi()
        {
            Text = "PLC Modbus 数据读取";
            ClientSize = new Size(560, 520);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            // ---- 连接与地址配置区 ----
            var grpConfig = new GroupBox { Text = "连接与寄存器配置", Location = new Point(12, 10), Size = new Size(536, 150) };

            grpConfig.Controls.Add(MakeLabel("PLC IP", 12, 24));
            txtIp = MakeTextBox(90, 22, 130); txtIp.Text = "192.168.1.10";
            grpConfig.Controls.Add(txtIp);

            grpConfig.Controls.Add(MakeLabel("端口", 240, 24));
            txtPort = MakeTextBox(285, 22, 60); txtPort.Text = "502";
            grpConfig.Controls.Add(txtPort);

            grpConfig.Controls.Add(MakeLabel("轮询间隔ms", 360, 24));
            numInterval = new NumericUpDown { Location = new Point(440, 22), Width = 80, Minimum = 50, Maximum = 10000, Value = 200 };
            grpConfig.Controls.Add(numInterval);

            grpConfig.Controls.Add(MakeLabel("触发地址", 12, 56));
            txtTrigger = MakeTextBox(90, 54, 80); txtTrigger.Text = "1000";
            grpConfig.Controls.Add(txtTrigger);

            grpConfig.Controls.Add(MakeLabel("工位号地址", 190, 56));
            txtStation = MakeTextBox(285, 54, 80); txtStation.Text = "1001";
            grpConfig.Controls.Add(txtStation);

            grpConfig.Controls.Add(MakeLabel("层数地址", 385, 56));
            txtLayer = MakeTextBox(465, 54, 60); txtLayer.Text = "1002";
            grpConfig.Controls.Add(txtLayer);

            grpConfig.Controls.Add(MakeLabel("穴位号地址", 12, 88));
            txtHole = MakeTextBox(90, 86, 80); txtHole.Text = "1003";
            grpConfig.Controls.Add(txtHole);

            grpConfig.Controls.Add(MakeLabel("SN起始地址", 190, 88));
            txtSnAddr = MakeTextBox(285, 86, 80); txtSnAddr.Text = "1010";
            grpConfig.Controls.Add(txtSnAddr);

            grpConfig.Controls.Add(MakeLabel("SN寄存器数", 385, 88));
            txtSnCount = MakeTextBox(465, 86, 60); txtSnCount.Text = "16";
            grpConfig.Controls.Add(txtSnCount);

            chkAutoReset = new CheckBox { Text = "读后自动复位触发位", Location = new Point(12, 120), AutoSize = true, Checked = true };
            grpConfig.Controls.Add(chkAutoReset);

            // ---- 数据显示区 ----
            var grpData = new GroupBox { Text = "读取数据", Location = new Point(12, 170), Size = new Size(536, 130) };
            lblStation = MakeResultLabel(grpData, "工位号 :", 12, 26);
            lblLayer   = MakeResultLabel(grpData, "层数   :", 12, 56);
            lblHole    = MakeResultLabel(grpData, "穴位号 :", 12, 86);
            lblSn      = MakeResultLabel(grpData, "SN码   :", 12, 108);

            // ---- 控制按钮 ----
            btnStart = new Button { Text = "开始", Location = new Point(12, 312), Size = new Size(100, 34) };
            btnStart.Click += async (s, e) => await StartAsync();
            btnStop = new Button { Text = "停止", Location = new Point(130, 312), Size = new Size(100, 34), Enabled = false };
            btnStop.Click += (s, e) => Stop();

            // ---- 日志区 ----
            var grpLog = new GroupBox { Text = "日志", Location = new Point(12, 356), Size = new Size(536, 150) };
            lstLog = new ListBox { Location = new Point(10, 20), Size = new Size(516, 120) };
            grpLog.Controls.Add(lstLog);

            Controls.Add(grpConfig);
            Controls.Add(grpData);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(grpLog);
        }

        // ==================== 启动 / 停止 ====================
        private async Task StartAsync()
        {
            // 解析并校验配置
            if (!ushort.TryParse(txtTrigger.Text, out var trigger) ||
                !ushort.TryParse(txtStation.Text, out var station) ||
                !ushort.TryParse(txtLayer.Text, out var layer) ||
                !ushort.TryParse(txtHole.Text, out var hole) ||
                !ushort.TryParse(txtSnAddr.Text, out var snAddr) ||
                !ushort.TryParse(txtSnCount.Text, out var snCount) ||
                !int.TryParse(txtPort.Text, out var port) ||
                !int.TryParse(numInterval.Text, out var interval))
            {
                Log("配置有误，请检查 IP/端口/各地址是否为数字。");
                return;
            }

            var ip = txtIp.Text.Trim();
            if (string.IsNullOrEmpty(ip)) { Log("IP 不能为空。"); return; }

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            _running = true;
            _cts = new CancellationTokenSource();

            // 后台轮询线程，不阻塞 UI
            await Task.Run(() => PollLoop(ip, port, interval, trigger, station, layer, hole, snAddr, snCount,
                                          chkAutoReset.Checked, _cts.Token), _cts.Token);
        }

        private void Stop()
        {
            _running = false;
            _cts?.Cancel();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            Log("已停止。");
        }

        // ==================== 轮询主循环 ====================
        private void PollLoop(string ip, int port, int interval,
                              ushort trigger, ushort station, ushort layer, ushort hole,
                              ushort snAddr, ushort snCount, bool autoReset, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    if (_client == null || !_client.Connected)
                    {
                        Log($"正在连接 {ip}:{port} ...");
                        _client = new TcpClient();
                        _client.Connect(ip, port);
                        _master = ModbusIpMaster.CreateIp(_client);
                        Log("连接成功。");
                    }

                    // 读触发位（int16，为1时读取）
                    short trig = ReadInt16(trigger);
                    if (trig == 1)
                    {
                        short   s = ReadInt16(station);
                        short   l = ReadInt16(layer);
                        short   h = ReadInt16(hole);
                        string  sn = ReadSnString(snAddr, snCount);

                        // 更新 UI（跨线程安全）
                        UpdateResult(s, l, h, sn);

                        if (autoReset)
                        {
                            _master.WriteSingleRegister(trigger, 0);
                            Log($"已复位触发位({trigger})=0");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"[错误] {ex.Message}");
                    try { _client?.Close(); } catch { }
                    _client = null;
                }

                ct.WaitHandle.WaitOne(interval);   // 轮询间隔（可被取消立即唤醒）
            }
        }

        private short ReadInt16(ushort addr)
        {
            ushort[] r = _master.ReadHoldingRegisters(addr, 1);
            return unchecked((short)r[0]);
        }

        private string ReadSnString(ushort startAddr, ushort count)
        {
            ushort[] regs = _master.ReadHoldingRegisters(startAddr, count);
            return DecodeAscii(regs);
        }

        /// <summary>ASCII：每寄存器高字节=前一字符，低字节=后一字符</summary>
        private static string DecodeAscii(ushort[] regs)
        {
            var sb = new StringBuilder(regs.Length * 2);
            foreach (ushort r in regs)
            {
                byte hi = (byte)(r >> 8);
                byte lo = (byte)(r & 0xFF);
                if (hi != 0) sb.Append((char)hi);
                if (lo != 0) sb.Append((char)lo);
            }
            return sb.ToString().Trim('\0', ' ');
        }

        /// <summary>UTF-16：每寄存器一个字符（如需 Unicows 存储改用此函数）</summary>
        private static string DecodeUnicode(ushort[] regs)
        {
            var sb = new StringBuilder(regs.Length);
            foreach (ushort r in regs)
                if (r != 0) sb.Append((char)r);
            return sb.ToString().Trim('\0', ' ');
        }

        // ==================== UI 辅助 ====================
        private void UpdateResult(short s, short l, short h, string sn)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => UpdateResult(s, l, h, sn))); return; }
            lblStation.Text = $"工位号 : {s}";
            lblLayer.Text   = $"层数   : {l}";
            lblHole.Text    = $"穴位号 : {h}";
            lblSn.Text      = $"SN码   : {sn}";
            Log($"读取完成 工位={s} 层={l} 穴位={h} SN={sn}");
        }

        private void Log(string msg)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => Log(msg))); return; }
            lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private static Label MakeLabel(string text, int x, int y) =>
            new Label { Text = text, Location = new Point(x, y), AutoSize = true };

        private static TextBox MakeTextBox(int x, int y, int w) =>
            new TextBox { Location = new Point(x, y), Width = w };

        private static Label MakeResultLabel(GroupBox parent, string text, int x, int y)
        {
            var lbl = new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Microsoft YaHei", 11, FontStyle.Bold) };
            parent.Controls.Add(lbl);
            return lbl;
        }
    }

    // ==================== 程序入口 ====================
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}

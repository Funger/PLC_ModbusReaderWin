using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Modbus.Device;   // 需通过 NuGet 安装 NModbus4（或 NModbus）

namespace PlcModbusReader
{
    /// <summary>
    /// Modbus TCP 读取程序：
    ///   轮询触发地址(默认1000)，读到触发信号(=1)后，依次读取 工位号、层数、穴位号、SN码，
    ///   并在读取完成后可选择将触发位写回0（复位）。
    /// </summary>
    public class Program
    {
        // ==================== 配置区（按现场修改） ====================
        #region 配置

        public const string PlcIp     = "192.168.1.10";   // PLC IP，可配置
        public const int    PlcPort   = 502;               // Modbus TCP 端口

        // 触发地址（holding register，读为0/1，1=有数据待读）
        public const ushort TriggerAddr = 1000;

        // 各数据对应寄存器地址（可配置）
        public const ushort StationAddr = 1001;   // 工位号  int16
        public const ushort LayerAddr   = 1002;   // 层数    int16
        public const ushort HoleAddr    = 1003;   // 穴位号  int16
        public const ushort SnAddr      = 1010;   // SN码起始地址（连续寄存器）

        // SN码：连续寄存器个数。默认16个寄存器=32字符（每寄存器2字符，高字节在前）
        public const ushort SnRegisterCount = 16;

        // 轮询间隔（毫秒）
        public const int PollIntervalMs = 200;

        // 是否在读完后自动把触发位写回0（复位）；false 则只读不复位
        public const bool AutoResetTrigger = true;

        #endregion

        // ==================== 程序入口 ====================
        public static void Main()
        {
            Console.WriteLine($"正在连接 PLC {PlcIp}:{PlcPort} ...");

            using var client = new TcpClient();
            client.Connect(PlcIp, PlcPort);
            var master = ModbusIpMaster.CreateIp(client);

            Console.WriteLine("连接成功，开始轮询触发地址 ...");

            // 事件回调：每次读到完整数据时触发
            DataReceived += OnDataReceived;

            while (true)
            {
                try
                {
                    // 1. 读触发位
                    ushort[] trig = master.ReadHoldingRegisters(TriggerAddr, 1);

                    if (trig.Length > 0 && trig[0] == 1)
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 检测到触发信号，读取数据...");

                        // 2. 读四个数据
                        short   station = ReadInt16(master, StationAddr);
                        short   layer   = ReadInt16(master, LayerAddr);
                        short   hole    = ReadInt16(master, HoleAddr);
                        string  sn      = ReadSnString(master, SnAddr, SnRegisterCount);

                        // 3. 触发回调（可用于写日志、入库、显示等）
                        DataReceived?.Invoke(station, layer, hole, sn);

                        // 4. 复位触发位（若需要）
                        if (AutoResetTrigger)
                        {
                            master.WriteSingleRegister(TriggerAddr, 0);
                            Console.WriteLine("已复位触发位(1000)=0");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[错误] {ex.Message}");
                    // 断线重连
                    if (!client.Connected)
                    {
                        Console.WriteLine("连接断开，尝试重连...");
                        try { client.Connect(PlcIp, PlcPort); } catch { Thread.Sleep(2000); }
                    }
                }

                Thread.Sleep(PollIntervalMs);
            }
        }

        /// <summary>读取一个 int16 (short) 保持寄存器</summary>
        private static short ReadInt16(ModbusIpMaster master, ushort addr)
        {
            ushort[] r = master.ReadHoldingRegisters(addr, 1);
            return unchecked((short)r[0]);
        }

        /// <summary>
        /// 读取连续寄存器并解码为字符串（每寄存器2字符，高字节在前，ASCII）。
        /// 如为 Unicode/UTF-16 存储，请改用 DecodeUnicode。
        /// </summary>
        private static string ReadSnString(ModbusIpMaster master, ushort startAddr, ushort count)
        {
            ushort[] regs = master.ReadHoldingRegisters(startAddr, count);
            return DecodeAscii(regs);
        }

        /// <summary>ASCII：每寄存器高字节为前一个字符，低字节为后一个字符</summary>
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

        /// <summary>UTF-16/Unicode：每寄存器即一个字符（高低字节组成一个 Unicode 码点）</summary>
        private static string DecodeUnicode(ushort[] regs)
        {
            var sb = new StringBuilder(regs.Length);
            foreach (ushort r in regs)
            {
                if (r != 0) sb.Append((char)r);
            }
            return sb.ToString().Trim('\0', ' ');
        }

        /// <summary>数据读取完成事件：station=工位号, layer=层数, hole=穴位号, sn=SN码</summary>
        public static event Action<short, short, short, string> DataReceived;

        private static void OnDataReceived(short station, short layer, short hole, string sn)
        {
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine($"  工位号 : {station}");
            Console.WriteLine($"  层数   : {layer}");
            Console.WriteLine($"  穴位号 : {hole}");
            Console.WriteLine($"  SN码   : {sn}");
            Console.WriteLine("---------------------------------------------");
            // TODO: 在这里写业务逻辑（入库 / 上传MES / 显示等）
        }
    }
}

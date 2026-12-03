using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace PLC_ModbusReaderWin
{
    /// <summary>单个工位（L1/L2/R1/R2）的一组地址配置</summary>
    public class EyeCfg
    {
        public string Name;        // 工位名：L1 / L2 / R1 / R2
        public bool IsLeft;        // 左眼=true
        public ushort StationNo;   // 工位编号（INT）：L1=1，L2=2，R1=3，R2=4（PLC读写用）
        public ushort Trigger;     // 触发地址
        public ushort Ceng;        // 层地址
        public ushort Hang;        // 行地址
        public ushort Lie;         // 列地址
        public ushort SnAddr;      // 二维码起始地址
        public ushort SnCount;     // 二维码寄存器数
        public ushort Done;        // 读取完成信号地址（读到SN后写1，下一轮读取前写0）
        public string CsvPath;     // 归属CSV（左眼/右眼共用同一个文件）
    }

    /// <summary>全部运行配置（在独立设置窗口中编辑）</summary>
    public class AppConfig
    {
        public string Ip = "192.168.1.88";
        public int Port = 502;
        public byte Unit = 1;
        public int Interval = 200;
        public string Password = "123";   // 地址设置密码（可修改）

        // 四个工位：左眼 L1/L2，右眼 R1/R2（各自独立触发、独立地址）
        public EyeCfg L1;
        public EyeCfg L2;
        public EyeCfg R1;
        public EyeCfg R2;

        // 配对
        public ushort PairTrigger = 1130;      // 配对触发
        public ushort PairKeySta1 = 1137;      // 配对键1：左眼 工位（1=L1，2=L2，3=R1，4=R2）
        public ushort PairKeyCeng = 1131;      // 配对键：左眼 层
        public ushort PairKeyHang = 1132;      // 配对键：左眼 行
        public ushort PairKeyLie = 1133;       // 配对键：左眼 列（1号工位 L1）
        public ushort PairKey2Sta = 1138;      // 配对键2：左眼 工位（1=L1，2=L2，3=R1，4=R2）
        public ushort PairKey2Ceng = 1134;     // 配对键2：左眼 层
        public ushort PairKey2Hang = 1135;     // 配对键2：左眼 行
        public ushort PairKey2Lie = 1136;      // 配对键2：左眼 列
        public ushort PairAllTrigger = 1140;   // 一键配对触发
        public ushort PairTotalAddr = 1141;    // 一键配对写回：可配对数
        public ushort PairUnpairedAddr = 1142; // 一键配对写回：未配对数
        public ushort PairDoneTrigger = 1150;  // 配对完成事件

        // 配对触发时写回PLC：右眼信息
        public ushort ROutStation = 1160;      // 右眼工位（3=R1，4=R2）
        public ushort ROutCeng = 1161;         // 右眼 层
        public ushort ROutHang = 1162;         // 右眼 行
        public ushort ROutLie = 1163;          // 右眼 列
        public ushort ROutSn = 1164;           // 右眼二维码起始地址（1号工位 R1，1164–1179）

        // 配对触发时写回PLC：第二组右眼信息（2号工位 R2）
        public ushort ROut2Station = 1190;     // 右眼2 工位（3=R1，4=R2）
        public ushort ROut2Ceng = 1191;        // 右眼2 层
        public ushort ROut2Hang = 1192;        // 右眼2 行
        public ushort ROut2Lie = 1193;         // 右眼2 列
        public ushort ROut2Sn = 1194;          // 右眼2 二维码起始地址（1194–1209）
        public ushort LOutSn1 = 1210;          // 第1组 左眼二维码起始地址（1210–1225）
        public ushort LOutSn2 = 1230;          // 第2组 左眼二维码起始地址（1230–1245）

        public string MesApiUrl = "https://zngmestest-vestack.sunnyoptical.cn/thirdparty/RX/IR_Bind";  // MES配对接口
        public string MesType = "VD1";     // MES请求参数 TYPE（组件类型，如 VD1/VD2/WG），设置界面可改
        public bool SnSwapBytes = true;   // 二维码字节序：true=每个寄存器低字节在前（交换高低字节）
        public ushort PairAllDone = 1421;  // 一键配对完成信号地址（写完结果后置1）

        // 一键配对结果按位置写回PLC：每个位置一个 BOOL（1=可配对，0=不可配对）
        public ushort PairResL1 = 2400;    // L1 配对结果起始地址
        public ushort PairResL2 = 2500;    // L2 配对结果起始地址
        public ushort PairResR1 = 2600;    // R1 配对结果起始地址
        public ushort PairResR2 = 2700;    // R2 配对结果起始地址
        public ushort PairResRows = 3;     // 数组 行 维数（行 1..N）
        public ushort PairResCols = 2;     // 数组 列 维数（列 1..M）

        /// <summary>创建默认配置（CSV 在 exe 目录下 Data 文件夹）</summary>
        public static AppConfig CreateDefault()
        {
            var dir = Path.Combine(System.Windows.Forms.Application.StartupPath, "Data");
            string leftCsv = Path.Combine(dir, "LeftEye.csv");
            string rightCsv = Path.Combine(dir, "RightEye.csv");
            return new AppConfig
            {
                L1 = new EyeCfg { Name = "L1", IsLeft = true, StationNo = 1, Trigger = 1000, Ceng = 1001, Hang = 1002, Lie = 1003, SnAddr = 1004, SnCount = 16, Done = 1020, CsvPath = leftCsv },
                L2 = new EyeCfg { Name = "L2", IsLeft = true, StationNo = 2, Trigger = 1032, Ceng = 1033, Hang = 1034, Lie = 1035, SnAddr = 1036, SnCount = 16, Done = 1052, CsvPath = leftCsv },
                R1 = new EyeCfg { Name = "R1", IsLeft = false, StationNo = 3, Trigger = 1064, Ceng = 1065, Hang = 1066, Lie = 1067, SnAddr = 1068, SnCount = 16, Done = 1084, CsvPath = rightCsv },
                R2 = new EyeCfg { Name = "R2", IsLeft = false, StationNo = 4, Trigger = 1096, Ceng = 1097, Hang = 1098, Lie = 1099, SnAddr = 1100, SnCount = 16, Done = 1116, CsvPath = rightCsv }
            };
        }

        /// <summary>配置文件路径（放在 exe 同目录）</summary>
        public static string ConfigPath(string dir)
        {
            return Path.Combine(dir, "config.ini");
        }

        /// <summary>全部配置写入 ini 文件（所有字段都写，重启后自动读回）</summary>
        public void Save(string path)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# 眼镜层/行/列二维码读取程序 配置文件（自动生成，可直接手工编辑）");
            sb.AppendLine("Ip=" + Ip);
            sb.AppendLine("Port=" + Port);
            sb.AppendLine("Unit=" + Unit);
            sb.AppendLine("Interval=" + Interval);
            sb.AppendLine("Password=" + Password);
            sb.AppendLine("MesApiUrl=" + (MesApiUrl ?? ""));
            sb.AppendLine("MesType=" + (MesType ?? ""));
            sb.AppendLine("SnSwapBytes=" + (SnSwapBytes ? "1" : "0"));
            sb.AppendLine();
            foreach (EyeCfg e in AllEyes())
            {
                sb.AppendLine("[" + e.Name + "]");
                sb.AppendLine(e.Name + ".Trigger=" + e.Trigger);
                sb.AppendLine(e.Name + ".Ceng=" + e.Ceng);
                sb.AppendLine(e.Name + ".Hang=" + e.Hang);
                sb.AppendLine(e.Name + ".Lie=" + e.Lie);
                sb.AppendLine(e.Name + ".SnAddr=" + e.SnAddr);
                sb.AppendLine(e.Name + ".SnCount=" + e.SnCount);
                sb.AppendLine(e.Name + ".Done=" + e.Done);
            }
            sb.AppendLine();
            sb.AppendLine("PairTrigger=" + PairTrigger);
            sb.AppendLine("PairKeySta1=" + PairKeySta1);
            sb.AppendLine("PairKeyCeng=" + PairKeyCeng);
            sb.AppendLine("PairKeyHang=" + PairKeyHang);
            sb.AppendLine("PairKeyLie=" + PairKeyLie);
            sb.AppendLine("PairKey2Sta=" + PairKey2Sta);
            sb.AppendLine("PairKey2Ceng=" + PairKey2Ceng);
            sb.AppendLine("PairKey2Hang=" + PairKey2Hang);
            sb.AppendLine("PairKey2Lie=" + PairKey2Lie);
            sb.AppendLine("PairAllTrigger=" + PairAllTrigger);
            sb.AppendLine("PairAllDone=" + PairAllDone);
            sb.AppendLine("PairResL1=" + PairResL1);
            sb.AppendLine("PairResL2=" + PairResL2);
            sb.AppendLine("PairResR1=" + PairResR1);
            sb.AppendLine("PairResR2=" + PairResR2);
            sb.AppendLine("PairResRows=" + PairResRows);
            sb.AppendLine("PairResCols=" + PairResCols);
            sb.AppendLine("PairDoneTrigger=" + PairDoneTrigger);
            sb.AppendLine("PairTotalAddr=" + PairTotalAddr);
            sb.AppendLine("PairUnpairedAddr=" + PairUnpairedAddr);
            sb.AppendLine("ROutStation=" + ROutStation);
            sb.AppendLine("ROutCeng=" + ROutCeng);
            sb.AppendLine("ROutHang=" + ROutHang);
            sb.AppendLine("ROutLie=" + ROutLie);
            sb.AppendLine("ROutSn=" + ROutSn);
            sb.AppendLine("ROut2Station=" + ROut2Station);
            sb.AppendLine("ROut2Ceng=" + ROut2Ceng);
            sb.AppendLine("ROut2Hang=" + ROut2Hang);
            sb.AppendLine("ROut2Lie=" + ROut2Lie);
            sb.AppendLine("ROut2Sn=" + ROut2Sn);
            sb.AppendLine("LOutSn1=" + LOutSn1);
            sb.AppendLine("LOutSn2=" + LOutSn2);
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        /// <summary>从 ini 文件读回配置；文件不存在或字段缺失时保留默认值</summary>
        public void Load(string path)
        {
            if (!File.Exists(path)) return;

            var d = new System.Collections.Generic.Dictionary<string, string>();
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                string s = line.Trim();
                if (s.Length == 0 || s.StartsWith("#") || s.StartsWith("[")) continue;
                int i = s.IndexOf('=');
                if (i <= 0) continue;
                d[s.Substring(0, i).Trim()] = s.Substring(i + 1).Trim();
            }
            if (d.Count == 0) return;

            Func<string, string> gs = k => d.ContainsKey(k) ? d[k] : null;
            Func<string, ushort, ushort> gu = (k, def) =>
            {
                ushort x; string v = gs(k);
                return ushort.TryParse(v, out x) ? x : def;
            };
            Func<string, int, int> gi = (k, def) =>
            {
                int x; string v = gs(k);
                return int.TryParse(v, out x) ? x : def;
            };
            Func<string, byte, byte> gb = (k, def) =>
            {
                byte x; string v = gs(k);
                return byte.TryParse(v, out x) ? x : def;
            };

            string sIp = gs("Ip");
            if (!string.IsNullOrEmpty(sIp)) Ip = sIp;
            Port = gi("Port", Port);
            Unit = gb("Unit", Unit);
            Interval = gi("Interval", Interval);
            string sPwd = gs("Password");
            if (!string.IsNullOrEmpty(sPwd)) Password = sPwd;
            string sUrl = gs("MesApiUrl");
            if (!string.IsNullOrEmpty(sUrl)) MesApiUrl = sUrl;
            string sType = gs("MesType");
            if (!string.IsNullOrEmpty(sType)) MesType = sType;
            string sSwap = gs("SnSwapBytes");
            if (!string.IsNullOrEmpty(sSwap)) SnSwapBytes = sSwap == "1" || sSwap.Equals("true", StringComparison.OrdinalIgnoreCase);

            foreach (EyeCfg e in AllEyes())
            {
                e.Trigger = gu(e.Name + ".Trigger", e.Trigger);
                e.Ceng = gu(e.Name + ".Ceng", e.Ceng);
                e.Hang = gu(e.Name + ".Hang", e.Hang);
                e.Lie = gu(e.Name + ".Lie", e.Lie);
                e.SnAddr = gu(e.Name + ".SnAddr", e.SnAddr);
                e.SnCount = gu(e.Name + ".SnCount", e.SnCount);
                e.Done = gu(e.Name + ".Done", e.Done);
            }

            PairTrigger = gu("PairTrigger", PairTrigger);
            PairKeySta1 = gu("PairKeySta1", PairKeySta1);
            PairKeyCeng = gu("PairKeyCeng", PairKeyCeng);
            PairKeyHang = gu("PairKeyHang", PairKeyHang);
            PairKeyLie = gu("PairKeyLie", PairKeyLie);
            PairKey2Sta = gu("PairKey2Sta", PairKey2Sta);
            PairKey2Ceng = gu("PairKey2Ceng", PairKey2Ceng);
            PairKey2Hang = gu("PairKey2Hang", PairKey2Hang);
            PairKey2Lie = gu("PairKey2Lie", PairKey2Lie);
            PairAllTrigger = gu("PairAllTrigger", PairAllTrigger);
            PairAllDone = gu("PairAllDone", PairAllDone);
            PairResL1 = gu("PairResL1", PairResL1);
            PairResL2 = gu("PairResL2", PairResL2);
            PairResR1 = gu("PairResR1", PairResR1);
            PairResR2 = gu("PairResR2", PairResR2);
            PairResRows = gu("PairResRows", PairResRows);
            PairResCols = gu("PairResCols", PairResCols);
            PairDoneTrigger = gu("PairDoneTrigger", PairDoneTrigger);
            PairTotalAddr = gu("PairTotalAddr", PairTotalAddr);
            PairUnpairedAddr = gu("PairUnpairedAddr", PairUnpairedAddr);
            ROutStation = gu("ROutStation", ROutStation);
            ROutCeng = gu("ROutCeng", ROutCeng);
            ROutHang = gu("ROutHang", ROutHang);
            ROutLie = gu("ROutLie", ROutLie);
            ROutSn = gu("ROutSn", ROutSn);
            ROut2Station = gu("ROut2Station", ROut2Station);
            ROut2Ceng = gu("ROut2Ceng", ROut2Ceng);
            ROut2Hang = gu("ROut2Hang", ROut2Hang);
            ROut2Lie = gu("ROut2Lie", ROut2Lie);
            ROut2Sn = gu("ROut2Sn", ROut2Sn);
            LOutSn1 = gu("LOutSn1", LOutSn1);
            LOutSn2 = gu("LOutSn2", LOutSn2);
        }

        /// <summary>四个工位配置（轮询、加载CSV、清空时遍历）</summary>
        public EyeCfg[] AllEyes()
        {
            return new[] { L1, L2, R1, R2 };
        }
    }
}
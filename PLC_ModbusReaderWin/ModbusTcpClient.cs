using System;
using System.IO;
using System.Net.Sockets;

namespace PLC_ModbusReaderWin
{
    /// <summary>
    /// 原生 Modbus TCP 客户端（不依赖任何第三方库）。
    /// 支持：读保持寄存器(功能码03)、写单个寄存器(功能码06)。
    /// </summary>
    public class ModbusTcpClient : IDisposable
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private ushort _txId = 0;
        private readonly object _lock = new object();

        public string Ip { get; }
        public int Port { get; }
        public byte UnitId { get; }

        public bool Connected => _client != null && _client.Connected;

        public ModbusTcpClient(string ip, int port, byte unitId = 1)
        {
            Ip = ip; Port = port; UnitId = 0xFF;
        }

        public void Connect()
        {
            _client = new TcpClient();
            _client.Connect(Ip, Port);
            _stream = _client.GetStream();
            _stream.ReadTimeout = 4000;
            _stream.WriteTimeout = 4000;
        }

        public void Close()
        {
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
            _stream = null; _client = null;
        }

        /// <summary>读取 1 个保持寄存器并转 int16</summary>
        public short ReadInt16(ushort addr)
        {
            ushort[] r = ReadHoldingRegisters(addr, 1);
            return unchecked((short)r[0]);
        }

        /// <summary>读保持寄存器，返回 ushort 数组（功能码 03）</summary>
        public ushort[] ReadHoldingRegisters(ushort startAddr, ushort count)
        {
            if (count == 0 || count > 125) throw new ArgumentException("count 必须在 1~125 之间");

            lock (_lock)
            {
                byte[] req = BuildReadRequest(startAddr, count);
                byte[] resp = Execute(req);

                if (resp[1] == 0x83) throw new Exception("Modbus 读异常，异常码=" + resp[2]);
                if (resp[1] != 0x03) throw new Exception("读响应功能码错误: " + resp[1].ToString("X2"));

                int byteCount = resp[2];
                ushort[] data = new ushort[byteCount / 2];
                for (int i = 0; i < data.Length; i++)
                    data[i] = (ushort)((resp[3 + i * 2] << 8) | resp[4 + i * 2]);
                return data;
            }
        }

        /// <summary>写单个保持寄存器（功能码 06）</summary>
        public void WriteSingleRegister(ushort addr, ushort value)
        {
            lock (_lock)
            {
                byte[] req = BuildWriteRequest(addr, value);
                byte[] resp = Execute(req);

                if (resp[1] == 0x86) throw new Exception("Modbus 写异常，异常码=" + resp[2]);
                if (resp[1] != 0x06) throw new Exception("写响应功能码错误: " + resp[1].ToString("X2"));
            }
        }

        /// <summary>批量写保持寄存器（功能码 16，一次写多个连续寄存器）</summary>
        public void WriteHoldingRegisters(ushort startAddr, ushort[] values)
        {
            if (values == null || values.Length == 0 || values.Length > 123)
                throw new ArgumentException("values 长度必须在 1~123 之间");

            lock (_lock)
            {
                byte[] req = BuildWriteMultiRequest(startAddr, values);
                byte[] resp = Execute(req);

                if (resp[1] == 0x90) throw new Exception("Modbus 写多寄存器异常，异常码=" + resp[2]);
                if (resp[1] != 0x10) throw new Exception("写多寄存器响应功能码错误: " + resp[1].ToString("X2"));
            }
        }

        // ============ 报文构造 ============
        private byte[] BuildReadRequest(ushort startAddr, ushort count)
        {
            byte[] req = new byte[12];
            _txId++;
            req[0] = (byte)(_txId >> 8); req[1] = (byte)_txId;   // 事务标识
            req[2] = 0; req[3] = 0;                               // 协议标识=0
            req[4] = 0; req[5] = 6;                               // 后续长度=6
            req[6] = UnitId;                                      // 单元标识
            req[7] = 0x03;                                        // 功能码：读保持寄存器
            req[8] = (byte)(startAddr >> 8); req[9] = (byte)startAddr;
            req[10] = (byte)(count >> 8); req[11] = (byte)count;
            return req;
        }

        private byte[] BuildWriteRequest(ushort addr, ushort value)
        {
            byte[] req = new byte[12];
            _txId++;
            req[0] = (byte)(_txId >> 8); req[1] = (byte)_txId;
            req[2] = 0; req[3] = 0;
            req[4] = 0; req[5] = 6;
            req[6] = UnitId;
            req[7] = 0x06;                                        // 功能码：写单个寄存器
            req[8] = (byte)(addr >> 8); req[9] = (byte)addr;
            req[10] = (byte)(value >> 8); req[11] = (byte)value;
            return req;
        }

        private byte[] BuildWriteMultiRequest(ushort startAddr, ushort[] values)
        {
            int byteLen = values.Length * 2;
            byte[] req = new byte[13 + byteLen];
            _txId++;
            req[0] = (byte)(_txId >> 8); req[1] = (byte)_txId;
            req[2] = 0; req[3] = 0;
            req[4] = 0; req[5] = (byte)(7 + byteLen);        // MBAP 长度
            req[6] = UnitId;
            req[7] = 0x10;                                    // 功能码：写多个保持寄存器
            req[8] = (byte)(startAddr >> 8); req[9] = (byte)startAddr;
            req[10] = (byte)(values.Length >> 8); req[11] = (byte)values.Length;
            req[12] = (byte)byteLen;
            for (int i = 0; i < values.Length; i++)
            {
                req[13 + i * 2] = (byte)(values[i] >> 8);
                req[14 + i * 2] = (byte)values[i];
            }
            return req;
        }

        // ============ 收发 ============
        private byte[] Execute(byte[] request)
        {
            if (!Connected) throw new InvalidOperationException("未连接");
            _stream.Write(request, 0, request.Length);
            _stream.Flush();

            // ★ 改成读 6 字节 MBAP 头：事务2 + 协议2 + 长度2（不含 UnitID）
            byte[] head = new byte[6];
            ReadFull(head);
            ushort len = (ushort)((head[4] << 8) | head[5]);   // len = UnitID(1) + PDU
            if (len < 1) throw new Exception("响应长度错误");

            // ★ 再读 len 字节 = UnitID + PDU，直接返回
            byte[] resp = new byte[len];
            ReadFull(resp);
            // resp[0]=UnitID  resp[1]=功能码  resp[2]=字节数  resp[3..]=数据
            return resp;
        }

        private void ReadFull(byte[] buf)
        {
            int off = 0;
            while (off < buf.Length)
            {
                int n = _stream.Read(buf, off, buf.Length - off);
                if (n == 0) throw new IOException("连接已断开");
                off += n;
            }
        }

        public void Dispose() => Close();
    }
}

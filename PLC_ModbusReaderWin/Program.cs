using System;
using System.Threading;
using System.Windows.Forms;

namespace PLC_ModbusReaderWin
{
    internal static class Program
    {
        /// <summary>进程唯一标识（保证程序只能打开一次）</summary>
        private const string MutexName = "Global\\PLC_ModbusReaderWin_SingleInstance";

        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("软件已经打开！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }
}

# -*- coding: utf-8 -*-
import io
p = r"C:\Users\64975\Doubao\chats\2026-10-08\new-chat-1\PLC_ModbusReaderWin\MainForm.cs"
with io.open(p, "r", encoding="utf-8") as f: t = f.read()

old = """        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            // 等比缩放已禁用（与锚定布局冲突导致重叠错位），改用 Anchor 自适应布局
        }"""
new = """        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            // 轻量自适应：右眼表横向拉伸，右边缘停在日志区左边（不重叠、不卡）
            try
            {
                int w = grpLog.Left - grpR.Left - 12;
                if (w > 80) grpR.Width = w;
            }
            catch { }
        }"""
assert old in t, "onresize not found"
t = t.replace(old, new, 1)

with io.open(p, "w", encoding="utf-8", newline="") as f: f.write(t)
print("manual fill OK")

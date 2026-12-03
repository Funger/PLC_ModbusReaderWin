# -*- coding: utf-8 -*-
import io
p = r"C:\Users\64975\Doubao\chats\2026-10-08\new-chat-1\PLC_ModbusReaderWin\MainForm.cs"
with io.open(p, "r", encoding="utf-8") as f: t = f.read()

def rep(old, new, tag):
    global t
    assert old in t, "NOT FOUND: " + tag
    t = t.replace(old, new, 1)

# 禁用等比缩放：OnResize 不再启动 Timer / 不做 RestoreBase+Scale
rep("""        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            if (!_canScale || _resizeTimer == null) return;
            _resizeTimer.Stop();
            _resizeTimer.Start();   // 防抖：拖动手势过程中不立即缩放，停手后再算
        }""",
"""        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            // 等比缩放已禁用（与锚定布局冲突导致重叠错位），改用 Anchor 自适应布局
        }""", "disable scale")

with io.open(p, "w", encoding="utf-8", newline="") as f: f.write(t)
print("scale disabled")

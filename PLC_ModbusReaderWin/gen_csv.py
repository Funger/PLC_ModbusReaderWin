# -*- coding: utf-8 -*-
# 生成测试 CSV：2 工位 × 10 层 × 6 穴 = 120 个位置（左右眼各 120，位置不重复）
# SN 沿用原参考规律：左眼从 10 起，右眼从 12 起
import csv, os

base = r"C:\Users\64975\Doubao\chats\2026-10-08\new-chat-1\PLC_ModbusReaderWin\bin\Debug\Data"
os.makedirs(base, exist_ok=True)

def gen(path, sn_start):
    seq = 1
    sn = sn_start
    with open(path, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f)
        w.writerow(["序号", "工位号", "层数", "穴位号", "SN码", "是否可配对"])
        for st in range(1, 3):        # 2 工位
            for lay in range(1, 11):   # 10 层
                for hole in range(1, 7):  # 每层 6 穴
                    w.writerow([seq, st, lay, hole, sn, ""])
                    seq += 1
                    sn += 1
    print("WROTE", os.path.basename(path), "rows:", seq - 1)

gen(os.path.join(base, "LeftEye.csv"), 10)
gen(os.path.join(base, "RightEye.csv"), 12)

# 校验：位置是否 2×10×6 不重复
def check(p):
    keys = set()
    with open(p, encoding="utf-8-sig") as f:
        r = csv.reader(f)
        next(r)
        for row in r:
            if row:
                keys.add((row[1], row[2], row[3]))
    return len(keys)
print("LeftEye distinct positions:", check(os.path.join(base, "LeftEye.csv")))
print("RightEye distinct positions:", check(os.path.join(base, "RightEye.csv")))

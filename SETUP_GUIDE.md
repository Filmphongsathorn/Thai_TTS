# Thai TTS & Translator — Setup Guide

## ไฟล์ในโปรเจกต์

```
ThaiTTS/
├── ThaiTTS.csproj       ← Project file (.NET 6 Windows)
├── Program.cs           ← Entry point
├── Form1.cs             ← Logic ทั้งหมด (TTS + Theme + Translation)
└── Form1.Designer.cs    ← UI Layout
```

---

## ความต้องการของระบบ

| รายการ | เวอร์ชัน |
|---|---|
| Windows | 10 / 11 (64-bit) |
| Visual Studio | 2022 (Community ก็ได้ฟรี) |
| .NET SDK | 6.0 ขึ้นไป |
| Workload | **.NET Desktop Development** |

---

## วิธีติดตั้ง (Visual Studio 2022)

### ขั้นตอนที่ 1 — สร้างโปรเจกต์

1. เปิด **Visual Studio 2022**
2. คลิก **Create a new project**
3. ค้นหา **"Windows Forms App"** (C#) — เลือกแบบที่ **ไม่ใช่** `.NET Framework`
4. ตั้งชื่อว่า `ThaiTTS`
5. Framework: **`.NET 6.0`**
6. คลิก **Create**

### ขั้นตอนที่ 2 — แทนที่ไฟล์

แทนที่ไฟล์ที่ VS สร้างมาด้วยไฟล์ที่ให้มา:

| ไฟล์เดิมของ VS | แทนด้วย |
|---|---|
| `Form1.cs` | `Form1.cs` (logic ทั้งหมด) |
| `Form1.Designer.cs` | `Form1.Designer.cs` (UI) |
| `Program.cs` | `Program.cs` |

> ลบ `Form1.resx` ออกถ้ามี — ไม่จำเป็น

### ขั้นตอนที่ 3 — ติดตั้ง NuGet Package

1. คลิกขวาที่ Project → **Manage NuGet Packages**
2. Browse → ค้นหา `System.Speech`
3. ติดตั้ง version **8.0.0**

หรือใช้ Package Manager Console:
```
Install-Package System.Speech -Version 8.0.0
```

### ขั้นตอนที่ 4 — Build & Run

กด **F5** หรือ **Ctrl+F5** — แอปจะเปิดขึ้นมา ✓

---

## วิธีติดตั้ง (Command Line)

```bash
dotnet new winforms -n ThaiTTS -f net6.0
cd ThaiTTS
dotnet add package System.Speech --version 8.0.0
# คัดลอก 3 ไฟล์ .cs มาแทนที่ไฟล์เดิม
dotnet run
```

---

## ติดตั้งเสียงภาษาไทย (Microsoft Pattara)

1. **Settings** → **Time & Language** → **Speech**
2. คลิก **Add voices**
3. ค้นหา **Thai** → ติดตั้ง **Thai (Thailand)**
4. รีสตาร์ทแอป — เสียงจะปรากฏใน ComboBox

---

## ฟีเจอร์ทั้งหมด

### 🔊 แท็บ TTS (พูดข้อความ)
| ฟีเจอร์ | รายละเอียด |
|---|---|
| เลือกเสียง | แสดงเสียงทั้งหมดในระบบ (ไทยก่อน → อังกฤษ) |
| ตรวจจับภาษา | สแกนตัวอักษร Unicode Thai แล้วเลือกเสียงให้อัตโนมัติ |
| ระดับเสียง | 0–100 → `SpeechSynthesizer.Volume` |
| ความเร็ว | -10 ถึง +10 → `SpeechSynthesizer.Rate` |
| เล่น/หยุด/ต่อ | ควบคุม async ไม่บล็อก UI thread |

### 🌐 แท็บแปลภาษา
| ฟีเจอร์ | รายละเอียด |
|---|---|
| แปลภาษา | ใช้ Google Translate free endpoint (ไม่ต้อง API key) |
| 12 ภาษา | ไทย, อังกฤษ, จีน, ญี่ปุ่น, เกาหลี, ฝรั่งเศส, เยอรมัน, สเปน, รัสเซีย, เวียดนาม, อาหรับ |
| คำอ่าน | แสดง phonetic/transliteration ถ้ามี (เช่น ไทย → อ่านว่า...) |
| สลับภาษา | กด ⇌ สลับต้นทาง/ปลายทาง พร้อมข้อความ |
| ฟังต้นทาง | กดฟังข้อความต้นทางด้วย TTS |
| ฟังคำแปล | กดฟังคำแปลด้วย TTS |
| ส่งไป TTS | ส่งคำแปลไปยังแท็บ TTS โดยตรง |

### 🎨 ธีม
| ธีม | รายละเอียด |
|---|---|
| 🌙 Dark | พื้นหลังมืด เหมาะกับการใช้งานกลางคืน |
| ☀ Light | พื้นหลังสว่าง เหมาะกับกลางวัน |
| สลับได้ทันที | กดปุ่มมุมบนขวา — เปลี่ยนทุก control พร้อมกัน |

---

## หมายเหตุสำคัญ — Translation Endpoint

การแปลภาษาใช้ endpoint นี้:
```
https://translate.googleapis.com/translate_a/single?client=gtx&...
```
- **ฟรี ไม่ต้อง API key**
- เป็น endpoint เดียวกับที่ Google Chrome ใช้ภายใน
- ใช้งานได้ตราบเท่าที่มี Internet
- Google อาจ rate-limit ถ้าส่ง request เยอะมากในเวลาสั้น

---

## Troubleshooting

| ปัญหา | วิธีแก้ |
|---|---|
| ไม่มีเสียงใน ComboBox | Settings → Speech → Add voices |
| ภาษาไทยอ่านไม่ได้ | ติดตั้ง Microsoft Pattara voice |
| `System.Speech` หาไม่เจอ | เพิ่ม NuGet package `System.Speech` |
| Build error เรื่อง WinForms | ตรวจสอบ target เป็น `net6.0-windows` |
| แปลไม่ได้ | ตรวจสอบ Internet connection |

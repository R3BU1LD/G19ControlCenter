<img width="1408" height="768" alt="image_b9249c5" src="https://github.com/user-attachments/assets/ae59041b-9f21-4d3b-ba68-b43b6b7e0528" />

---

> ### -- R3BU1LD is back with an new episode on how to save oure Logitech G19 Gaming keyboard
>
> In this episode iam going to do my best to make an application for everyone to use that have an G19 Keyboard and beeing able to use it again before CORE ISOLATION started to break things.
>
> Well i can asure you all that this it iam dissapointed and iam not going to trow an towel in to the ring for this . No i have waited long enough and its time . time to bring back that is ours to have
>
> Give me time to bring you the best of me back in to your keyboard ..
>
> -- As today i can tell everyone that i have brought back the keyboard in its old glory..
>
> But know this iam not finished with the project and this projects can have some bugs along the way , Iam realy working on it as hard as i can
>
---
# -- Earlyer today --
> ### Preview Beta will come soon !

> Thank you for your patience :)

---
** New Status Update 11-30-2026**
> ## ! Iam happy to announce my first working Logitech G19 Gaming Keyboard is alive and kicking .. 

> You can download the first Beta that can work with you at this point 

---

> -- Notice to all
> Keep in mind that this is an early stage Beta that has beeing worked on with allot of time and stress .
> This program isnt perfect enough for me so iam going to build allot of modules that can work with the app.
> For now you have an fully working application that can be used to use atleast 70% of the older functionality like color changing saving the colors behind M1 . M2 . M3 buttons you can see this in the live vieuw
> I have added allot of colors for you to command basic colors and 3 sliders for more control over the colors ..
> I have tested this program non stop to be safe for anyone else to use .. Dont worry about crashes i have faced it for you ..
> Iam still working on the application to be more perfectionist on the UI making it better and bigger and full of goodies that can bring your G19 to an new fase of life ..
>
> Its safe now to say that Core Isolation wont affect this program in any way XD yes i have tested this extremely and you can keep that isolation in any way you like off on this program wont look at that as this program is > build on the latest .NET 11.0 Framework.
---

---
# ⌨️ Logitech G19 Control Center (.NET 11) — Work in Progress

A lightweight, modern open-source replacement for the legacy Logitech Gaming Software (LGS), built specifically to bring the legendary **Logitech G19 Gaming Keyboard** back to life on **Windows 10 & Windows 11**.

> **Status:** Active Development (Pre-Beta) — Core hardware communication, LCD rendering, RGB profiles, and Windows Startup are working!

---

## ✨ Current Features
* **320x240 Color LCD Support:** Direct USB rendering via WinUSB (currently displaying a live digital clock, date, active M-profile, and last pressed G-key, plus a real-time preview in the app).
* **Full RGB Backlight Control:** 16 one-click color presets + smooth R/G/B sliders with live hardware sync.
* **M1 / M2 / M3 Hardware Profiles:** On-the-fly switching between 3 color profiles, synchronized with the physical **M1, M2, M3** LEDs on the keyboard and saved automatically in `g19_colors.json`.
* **G1 – G12 Macro Key Detection:** Hardware-level RawInput listener for `PID_C229` G-keys without needing legacy Logitech drivers.
* **System Tray & Windows Startup:** Runs quietly in the background next to the Windows clock, with a dedicated **Settings** window to enable *Start with Windows* (`--minimized`).

---

## 🛠️ Driver Setup (Required once via Zadig)
Because Windows 11 no longer supports the legacy Logitech LCD driver out of the box, the G19's display interface needs **WinUSB**:
1. Download and open [Zadig](https://akeo.ie).
2. Go to **Options** → **List All Devices**.
3. Select **`G19 Gaming Keyboard (Display interface) (Interface 0)`** (`VID: 046D`, `PID: C229`, `MI_00`).
4. Set the target driver to **WinUSB** and click **Replace Driver**.
5. ⚠️ **Important:** Leave `Interface 1` (`Macro interface`, `MI_01`) on the default **`HidUsb`** driver so G-keys and RGB lighting keep working!

---

## 🚀 Roadmap to Beta v0.1
- [x] WinUSB 320x240 RGB565 LCD driver & live preview
- [x] RGB backlight sliders & 16 presets
- [x] M1 / M2 / M3 LED sync & persistent color profiles
- [x] System Tray & *Start with Windows* (`--minimized`)
- [ ] **UI Macro Editor** (assign custom apps, URLs, or keystrokes to G1–G12 per M-profile)
- [ ] **LCD Widgets & Soft-Button Navigation** (CPU/RAM monitor, media info, and multi-page switching)
- [ ] **Single-file self-contained release build**

---

## 💻 Tech Stack
* **Framework:** C# / WPF on **.NET 11** (Windows x64)
* **USB / HID:** `LibUsbDotNet` (LCD) + Native Win32 HID / RawInput P/Invoke (RGB, M-LEDs & G-Keys)

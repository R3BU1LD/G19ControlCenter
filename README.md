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

# ⌨️ Logitech G19 Control Center (Windows 10 / 11)

A lightweight, modern replacement for the legacy Logitech Gaming Software (LGS), designed to bring the **Logitech G19 Gaming Keyboard** back to life on **Windows 10 & Windows 11**.

> **Release Model:** Freeware binary releases for daily use. Source code is currently kept private during active development.

---

# ⌨️ Logitech G19 Control Center (Windows 10 / 11)

A lightweight, modern replacement for the legacy Logitech Gaming Software (LGS), built to bring the legendary **Logitech G19 Gaming Keyboard** back to life on **Windows 10 & Windows 11**.

> **Release Model:** Freeware binary releases for daily use. Source code is currently kept private during active development.

---

## ✨ Current Features
* **🖥️ 320x240 Color LCD Display:** Direct USB rendering via WinUSB showing a live digital clock, date, active M-profile indicator, and last pressed G-key—complete with a real-time preview inside the app.
* **🎨 Full RGB Backlight Control:** 16 one-click color presets + smooth R/G/B sliders with instant hardware sync.
* **🔘 Dedicated M1 / M2 / M3 Color Profiles:** On-the-fly switching between 3 independent backlight color profiles, synchronized with the physical **M1, M2, M3** LEDs on the keyboard and automatically saved in `g19_colors.json`.
* **⚡ Built-in G1 – G12 Macro Editor:** Assign custom actions to all 12 programmable G-keys right from the toolbar (**⚡ Macro Editor**):
  * Launch any application, game, or website (with file browser support)
  * Automatically type custom text strings
  * Trigger Media controls (*Play/Pause, Next, Previous, Volume Mute*)
  * Saved persistently in `g19_macros.json` with built-in debounce protection
* **⚙️ Toolbar, System Tray & Windows Startup:** Minimizes cleanly next to the Windows clock, with a dedicated **⚙ Settings** window to enable **Start with Windows** (`--minimized`).

---

## 📦 Installation & Quick Start

### Step 1: One-Time Driver Setup (Zadig)
To allow direct communication with the G19's color LCD on Windows 11:
1. Download [Zadig](https://akeo.ie) and run it.
2. Click **Options** → **List All Devices**.
3. Select **`G19 Gaming Keyboard (Display interface) (Interface 0)`** (`VID: 046D`, `PID: C229`, `MI_00`).
4. Set the target driver to **WinUSB** and click **Replace Driver**.
5. ⚠️ **Important:** Leave `Interface 1` (`Macro interface`, `MI_01`) on **`HidUsb`** so G-keys, M-LEDs, and RGB lighting keep working!

### Step 2: Run G19 Control Center
1. Go to the **[Releases](../../releases)** page and download the latest `G19ControlCenter-win-x64.zip`.
2. Extract it to a permanent folder (e.g. `C:\Program Files\G19ControlCenter\`).
3. Run **`G19ControlCenter.exe`**.
4. *(Optional)* Click **⚙ Settings** in the top toolbar to enable **Start with Windows** + **Start minimized to tray**.

---

## 🗺️ Roadmap
- [x] WinUSB 320x240 RGB565 LCD driver & live preview
- [x] 16 RGB color presets & live R/G/B sliders
- [x] Synced M1 / M2 / M3 color profiles & physical LED control
- [x] Visual G1 – G12 Macro Editor (`g19_macros.json`)
- [x] Toolbar, System Tray & *Start with Windows* (`--minimized`)
- [ ] **Suppress default F1–F12 pass-through** when pressing G1–G12
- [ ] **Modular LCD Screens** (Live CPU/RAM Monitor, Media/Spotify widget & LCD button navigation)

---

## 💬 Feedback & Feature Requests
Found a bug or have an idea for a new LCD module? Feel free to open an **Issue** on this repository!


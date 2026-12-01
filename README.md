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

---

> <img width="979" height="689" alt="Schermafbeelding 2026-12-01 113021" src="https://github.com/user-attachments/assets/5d794077-c1eb-4b1e-b065-b14cd8856f51" />
---

## With Core Isolation started to have negative affect on Logitech Software

<img width="4080" height="3060" alt="IMG_20261201_111341" src="https://github.com/user-attachments/assets/4dcea9bb-4acb-4fff-95f3-4850444d9948" />

---

## After I was done with it

<img width="4080" height="1753" alt="IMG_20261201_111709" src="https://github.com/user-attachments/assets/fc982e31-0ac3-4935-9822-e6fec70a8317" />

---

> You can download the first Beta that can work with you at this point 

---

> ### 📢 Notice to All
> * Please keep in mind that this is an early-stage **Beta** that was built with a lot of time, passion, and late-night stress!
> * It isn't perfect enough for me just yet, so I'm going to build many more modules to expand what the app can do.
> * For now, you have a fully working application that already restores at least **70% of the classic functionality**—such as changing RGB colors, saving your custom colors under the **M1, M2, and M3** buttons, and seeing everything update in the live view.
> * I've added a wide selection of one-click color presets along with **3 RGB sliders** for full control over your backlight.
> * I have tested this program non-stop to make sure it is safe and reliable for everyone to use. **Don't worry about crashes—I already faced them all for you!**
> * I am still perfecting the UI to make it bigger, better, and packed with goodies to give your G19 a whole new lease on life.
> * **Windows Core Isolation (Memory Integrity) Safe:** It is safe to say that Core Isolation won't affect this program in any way! Yes, I tested this thoroughly—you can leave Core Isolation **ON or OFF** however you like, as this application is built cleanly on the latest **.NET 11.0 Framework**.

---

---
# ⌨️ Logitech G19 Control Center (.NET 11) — Work in Progress

> **Status:** Active Development (Pre-Beta) — Core hardware communication, LCD rendering, RGB profiles, and Windows Startup are working Macros keys are working now . More to come!

---

# ⌨️ Logitech G19 Control Center — Beta v1.0 (Windows 10 / 11)

A lightweight, modern replacement for the legacy Logitech Gaming Software (LGS), built to bring the legendary **Logitech G19 Gaming Keyboard** back to life on **Windows 10 & Windows 11**.

> **Release Model:** Freeware binary releases (`Beta v1.0`) for daily use.

---

## ✨ Features in Beta v1.0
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

### Step 2: Run G19 Control Center (Beta v1.0)
1. Go to the **[Releases](../../releases)** page and download **`G19ControlCenter-Beta-v1.0-win-x64.zip`**.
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


> ## Version 2.0 Beta has just released you can download now the latest version to date have fun everyone
>
---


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

> <img width="963" height="678" alt="Schermafbeelding 2026-12-01 145631" src="https://github.com/user-attachments/assets/b9ea9592-7fd3-4e96-ac48-659cbdab5d25" />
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
<p align="center">
<img width="240" height="240"  alt="CoreSafe" src="https://github.com/user-attachments/assets/dd52bb14-3e06-45da-afa6-7e8e91252c0c" />
<p

> ## This application is tested under heavy conditions and Passed the Core Isolation security checkup everything looks safe to use no more blockades !
---



This is the checklist for Beta 1.0 
## 🗺️ Roadmap
- ✅ WinUSB 320x240 RGB565 LCD driver & live preview
- ✅ 16 RGB color presets & live R/G/B sliders
- ✅ Synced M1 / M2 / M3 color profiles & physical LED control
- ✅ Visual G1 – G12 Macro Editor (`g19_macros.json`)
- ✅ Toolbar, System Tray & *Start with Windows* (`--minimized`)
- [ ] **Suppress default F1–F12 pass-through** when pressing G1–G12
- [ ] **Modular LCD Screens** (Live CPU/RAM Monitor, Media/Spotify widget & LCD button navigation)

---
## Whats new in V2

<img width="964" height="680" alt="Schermafbeelding 2026-12-03 150320" src="https://github.com/user-attachments/assets/a26ce580-6e9e-4816-a011-32741be45fa2" />


---
## 🗺️ Roadmap
- ✅ WinUSB 320x240 RGB565 LCD driver & live preview
- ✅ 16 RGB color presets & live R/G/B sliders
- ✅ Synced M1 / M2 / M3 color profiles & physical LED control
- ✅ Visual G1 – G12 Macro Editor (`g19_macros.json`)
- ✅ Toolbar, System Tray & *Start with Windows* (`--minimized`)
- ✅ **Suppress default F1–F12 pass-through** when pressing G1–G12
- ✅ **Modular LCD Screens** (Live CPU/RAM Monitor, Media/Spotify widget & LCD button navigation)
- ✅ Passed the Core Isolation security check ( you are save to use Core Isolation with this program )
- ✅ Changed the UI in an more friendly perspective
- ✅ Added New Modules to the UI and LCD Display You have now fancy clocks for your display from digital to analog clocks directcly shown in the lcd screen 
- ✅ Gave more control on the navigation buttons . You can new select modules directly into the LCD screen .
- ✅ Adjusted some of the G Keys and how they should act you can program this thru the MR button and change the G keys at your will you will be prompted by the applictation
- when you have already an program or hotkey under it.
- ✅ Added an Demo Button so you can see the colors randomize with all the rgb and lcd clock <- if you have selected neon + profile clock even that will change with the same colors.
- ✅ Added an better Media display module , now you see the media you play directly in the lcd you can control it thru the media buttons on your keyboard.
- ✅ Added an better cpu and memmory module to be more eye catchy
- ✅ Cleaned up some UI object that isnt relative anymore ( I want you to have an stable application that is lighweight and easyer to use. you dont need all this developer debuggers.
- However i left this in an new spot if anyone enccounterd problems than you have an option to save the log and send it over to me so i can help .
- ✅ This program became more stable over time and i realy hope that people can enjoy there Logitech G19 Gaming Keyboard without any fuzz and trouble.
- ✅ Thinking about Community Templates .
- In the near future if you wanna help build some fancy display modules ill make that possible for you to do including instruction how you could help .

---
## 💬 Feedback & Feature Requests
Found a bug or have an idea for a new LCD module? Feel free to open an **Issue** on this repository!

---
> ## *Announcement 12-02-2026*
Iam proude to announce that the program is going to be bigger and better than before however iam still developing over time trying to improve the application 
---
Version V2 is underway and boy you going to need an bigger boat for this one .. Much improvement much more modules added . this can't be explained at this point but be sure this is gonna make allot of people happy
--
> ###  Hold on folks
> I need to test this program much more to be sure you peeps gonna have an great time with the G19 once again ..
> For now you can download the first Beta 1.0 ..
> Later this week i will release my proudest software packadge i could build to date to help allot of you people that having the same Core Isolation problem and not able to run the original software from Logitech because > Logitech refuses to work under heavy conditions .
> But not anymore 2022 the year Logitech stoped supporting G19 keyboard leaving people in the dust while the Keyboard still able to run with the right people working on it .
> This community is realy great and i respect that and thats why iam here to help others that helped me creating the biggest ideas i could think off.
>
> So soon the more stable version will come with some pre build goodies around it so you will enjoy every button you can push on it . 


Once again thank you for your patience ..

However i cant do this without some of you guys out there so here the credits to you all that gave me the oppertunity to build an application that brings back the G19 Gaming back in our lives !
---
> # Pay them a visit if you have the time give them some coffee :) if you realy enjoy this program 

## 🙏 Credits & Acknowledgements

* **[endlessmind](https://github.com/endlessmind)** — Special thanks for the foundational reverse-engineering work on the Logitech G19 USB display protocol ([G19LCD](https://github.com/endlessmind/G19LCD) & [Logitech-G19-display-reverse-engineering](https://github.com/endlessmind/Logitech-G19-display-reverse-engineering)), which documented the 320×240 RGB565 frame structure.
* **[LibUsbDotNet](https://github.com)** — User-mode USB communication library used for display rendering and Interrupt IN button polling (`Endpoint 0x81`).
* **[Zadig](https://akeo.ie)** — WinUSB driver installation utility enabling legacy-free operation under Windows 11 Core Isolation.


---



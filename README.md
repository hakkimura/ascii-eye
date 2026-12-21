# ASCII Eye — live ASCII eye wallpaper

**Author: HakkiMura**

![ASCII Eye preview](docs/preview.png)

A small Windows desktop app that turns a live, animated ASCII eye into your desktop wallpaper (behind the icons). The eye follows the mouse, blinks, reacts to clicks and sits in the tray with a compact settings window.

## Features

- 8 themes: **Ice**, **Orange**, **Pink**, **Hacker**, **Scarlet**, **Amethyst**, **Black**, **White** (black ink eye on a white wallpaper).
- Detailed eye: textured iris (fibres, crypts, collarette, limbal ring), eyelid folds, lash line, specular highlights and side shading.
- Follows the mouse, auto saccades, blinking, click reactions, gaze smoothing, FPS and blink-rate sliders.
- Presets: save, update, apply and delete.
- **Photo and GIF wallpapers — support for any pictures you add**: the **My Wallpapers** tab lets you upload JPG/PNG/BMP/TIFF photos and animated GIFs—any picture can become a wallpaper. It has its own settings: **photo density** (80–400%), **photo brightness** and an animation toggle. The eye's **character density** slider also goes up to **400%**, for a much finer ASCII grid on both the eye and photo wallpapers. Uploaded pictures are copied into the saved library and selected in the thumbnail wheel; press the bottom **Set as Wallpaper** button to put the selected picture on the wallpaper. **Put Eye on Wallpaper** returns the eye while keeping the picture in the gallery.
- **Photo wallpaper themes and color**: the **Photo wallpaper theme** block has all 8 eye themes as buttons, so the selected palette works on photos too. The photo theme is stored separately from the eye theme: switching themes on **My Wallpapers** never changes the eye wallpaper, and switching the eye theme never changes the photo wallpaper. **Custom Color** opens the built-in dark color picker (hue/saturation/brightness sliders, HEX and RGB) without any standard "custom colors" boxes; changes preview on the photo wallpaper in real time, and Cancel restores the previous color. **From Photo** colors every ASCII symbol from the corresponding pixel of the original picture, preserving hue and keeping midtones/highlights one-to-one. Dark shadows stay dark and neutral like in the source photo (no green/olive tint), while very dark details remain visible; neighboring cells are softly blended and the glyph atlas uses 32 brightness levels for smoother transitions. Every photo—already saved or newly uploaded—is processed automatically with edge-preserving smoothing, fine-detail sharpening and adaptive per-image contrast across its tonal range, so small details (faces, hair, text, contours) stay crisp at any density up to 400%.
- **Saved wallpapers with mouse-wheel thumbnails**: the **Saved wallpapers** block shows a scrollable wheel of thumbnails (3 columns; scroll with the mouse wheel, click to select) and a counter. There is no separate apply button—select a photo and press **Set as Wallpaper** at the bottom. The **Gallery…** button spans the block width and opens all saved photos with a large preview, apply and delete buttons.
- **Animated GIF wallpapers**: upload a `.gif` on the **My Wallpapers** tab — every frame is decoded and converted to ASCII and played in a loop using the GIF's own frame delays. Photo settings apply per frame: character density, photo brightness, eye themes, custom colour and **From Photo** colours. **Animate photo / GIF** turns playback on; unchecking it (or pressing **Pause**) freezes the current frame. Very long or heavy GIFs are automatically capped (up to 160 frames, a 64 MB frame cache and a work budget) with even frame subsampling, so the loop keeps its original timing and the app stays responsive; the original GIF stays in the saved library.
- **Photo animation** toggle: for a static photo, only the ASCII characters in place change over time (no image swaying or shifting); for an animated GIF, the frames themselves are played without glyph wobble. When unchecked, the wallpaper is completely static.
- RU / ENG interface (switch in the top-right corner of the settings window, saved in `config.ini`).
- **Taskbar color for the eye wallpaper**: when the ASCII eye is active, the taskbar gets a dark muted tint derived from the current eye theme. The **Match taskbar to eye color** checkbox on the Eye tab turns this on or off. Photo wallpapers never tint the taskbar, and turning the checkbox off, switching to a photo wallpaper or exiting restores the original Windows taskbar color.
- Your previous wallpaper is saved at startup and restored when the app exits.
- Fixed-size settings window (880×510) with two tabs—**Eye** and **My Wallpapers**—plus tray icon and autostart option. Changes apply instantly. On the **Eye** tab the bottom-left button is **Put Eye on Wallpaper**: it returns the eye from a photo wallpaper (the photo stays in the gallery); on the **My Wallpapers** tab the bottom-left button is **Set as Wallpaper**: it applies the photo selected in the wheel, and **Exit** is always on the right.
- **Windows 10 and Windows 11 ready**: on Windows 11 24H2 (build 26100+) and newer the eye is hosted as a layered `WS_EX_LAYERED` child window of `Progman` right behind the desktop icons, with click-through (`WM_NCHITTEST`/`WM_MOUSEACTIVATE`) so the icons stay clickable; on Windows 10 and older Windows 11 builds the classic `WorkerW` host is used. Explorer-restart reattachment, hidden desktop icons, per-monitor DPI awareness, automatic retries while Explorer is starting, and a standard compatibility paint path on Windows 11 are supported; `--compat` can force the compatibility path on any Windows version.
- Optimized rendering: static photo wallpapers are not redrawn, animated photo wallpapers update at 20 fps, GIF frames are converted to ASCII once at load time and cached as compact glyph arrays, and on Windows 10 wallpaper frames are presented directly with cached eye geometry and precomputed glyphs, keeping CPU and memory use low.

## Download

1. Download `AsciiEye.exe` and put it into any folder together with `JetBrainsMono-Regular.ttf` and `JetBrainsMono-Bold.ttf` (all three files are in this repository).
2. Run `AsciiEye.exe` on Windows 10 or Windows 11 (.NET Framework 4.x is built into Windows).
3. Click the tray icon to open settings; right-click the tray icon → Exit.

The fonts are optional — without them the app falls back to Consolas — but the eye looks best with JetBrains Mono next to the exe.

The app remembers the current wallpaper before enabling itself and restores it on exit. Taskbar tint is used only for the eye wallpaper (and can be disabled with the checkbox); photo wallpapers keep the default Windows taskbar color.

## Why Windows / SmartScreen / antivirus may warn about the app

The portable build is not code-signed and is not submitted to Microsoft, so Windows and security products may complain even though the program is harmless:

- **No Authenticode signature**: there is no code-signing certificate, so Windows cannot verify the publisher. SmartScreen also has no reputation for a fresh build, and every rebuild changes the file hash and starts this reputation from zero.
- **Mark of the Web**: a file downloaded from GitHub gets an "internet" mark. That is what triggers the blue **"Windows protected your PC"** SmartScreen prompt and the "blocked" state in file properties.
- **Behaviour heuristics**: the app attaches its own window to the desktop (`Progman`/`WorkerW`), tints the taskbar through documented per-user theme settings, and restores the previous wallpaper when you exit. Antivirus behaviour monitoring may treat these Win32 calls as suspicious in a small unsigned program. The app makes no network connections, installs no services or drivers, and does not read keyboard input — the click reaction only asks Windows for the time of the last input event while the desktop is focused.

What to do if Windows blocks it:

- **SmartScreen: "Windows protected your PC"** — click **More info** → **Run anyway** only if you downloaded the file from this repository.
- **The file is marked as blocked** — right-click `AsciiEye.exe` → **Properties** → tick **Unblock** → **OK** before running.
- **Microsoft Defender flags or quarantines the file** — this is a false positive. Report it at [Microsoft Security Intelligence](https://www.microsoft.com/en-us/wdsi/filesubmission) and, if you trust the source, allow the file in Windows Security → **Protection history**.
- **Windows 11 Smart App Control** — the message "This app can't run because Smart App Control is blocking it" means Smart App Control only accepts apps with a trusted signature or store reputation. An unsigned build cannot pass it; turn Smart App Control off in Windows Security → **App & browser control** (this lowers protection) or use a signed build.

The executable carries its embedded eye icon, a standard Win32 manifest (`asInvoker`, Windows 10/11 compatibility, PerMonitorV2 DPI awareness), and full version metadata (product, company, version 1.3.0.0).

## Build

Requires the built-in C# compiler from .NET Framework 4.x:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /optimize+ `
  /win32icon:AsciiEye.ico /win32manifest:AsciiEye.manifest /out:AsciiEye.exe `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  AsciiEye.cs SettingsForm.cs AssemblyInfo.cs
```

Put `JetBrainsMono-Regular.ttf` and `JetBrainsMono-Bold.ttf` next to `AsciiEye.exe` (or into `%LOCALAPPDATA%\AsciiEye\fonts\`), otherwise the app falls back to Consolas.

## Project files

| File | Purpose |
| --- | --- |
| `AsciiEye.cs` | Rendering engine, themes, photo pixel colors, animated GIF frame decoding/caching, wallpaper restore, tray, localization |
| `SettingsForm.cs` | Settings window with Eye / My Wallpapers tabs, saved photo gallery and preview, presets, RU/ENG switch |
| `AsciiEye.ico` | Application / tray / window icon |
| `AsciiEye.manifest` | Win32 manifest: `asInvoker`, Windows 10/11 compatibility, PerMonitorV2 DPI awareness |
| `AssemblyInfo.cs` | Assembly metadata (title, product, company, version 1.2.0.0) |
| `JetBrainsMono-*.ttf` | Bundled font (SIL Open Font License 1.1, see `OFL-JetBrainsMono.txt`) |
| `AsciiEye.exe` | Prebuilt Windows binary |
| `README.txt` | Short plain-text readme |

## Credits

- Author: **HakkiMura**
- Font: [JetBrains Mono](https://www.jetbrains.com/lp/mono/) — SIL Open Font License 1.1 (`OFL-JetBrainsMono.txt`).

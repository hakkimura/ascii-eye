# ASCII Eye — live ASCII eye wallpaper

**Author: HakkiMura**

![ASCII Eye preview](docs/preview.png)

A small Windows desktop app that turns a live, animated ASCII eye into your desktop wallpaper (behind the icons). The eye follows the mouse, blinks, reacts to clicks and sits in the tray with a compact settings window.

Небольшое приложение для Windows: живой ASCII-глаз работает как обои рабочего стола за иконками, следит за мышкой, моргает и настраивается из трея.

## Features / Возможности

- 8 themes / 8 тем: **Ice / Ледяной**, **Orange / Оранжевый**, **Pink / Розовый**, **Hacker / Хакер**, **Scarlet / Алый**, **Amethyst / Аметист**, **Black / Чёрный**, **White / Белый** (black ink eye on a white wallpaper).
- Detailed eye: textured iris (fibres, crypts, collarette, limbal ring), eyelid folds, lash line, specular highlights and side shading.
- Follows the mouse, auto saccades, blinking, click reactions, gaze smoothing, FPS and blink-rate sliders.
- Presets: save, update, apply and delete.
- Separate **«МОИ ОБОИ» / "MY WALLPAPERS"** tab for custom photo wallpapers with its own settings: upload JPG/PNG/BMP/GIF, **photo density** (80–400%), **photo brightness** and animation toggle. The eye's **character density** slider also goes up to **400%**, for a much finer ASCII grid on both the eye and photo wallpapers. Uploaded pictures are copied into the saved library and selected in the wheel; press the bottom **«СДЕЛАТЬ ОБОЯМИ»** button to put the selected photo on the wallpaper. **«УБРАТЬ С ОБОЕВ»** returns the eye while keeping the photo in the gallery.
- **Photo wallpaper themes and color**: the **«ТЕМА ДЛЯ ФОТО-ОБОЕВ»** block has all 8 eye themes as buttons, so the selected palette works on photos too. The photo theme is stored separately from the eye theme: switching themes on **«МОИ ОБОИ»** never changes the eye wallpaper, and switching the eye theme never changes the photo wallpaper. **«СВОЙ ЦВЕТ»** opens the built-in dark color picker (hue/saturation/brightness sliders, HEX and RGB) without any standard "custom colors" boxes; changes preview on the photo wallpaper in real time, and Cancel restores the previous color. **«ОТ ФОТО»** colors every ASCII symbol from the corresponding pixel of the original picture, preserving hue and keeping midtones/highlights one-to-one. Dark shadows stay dark and neutral like in the source photo (no green/olive tint), while very dark details remain visible; neighboring cells are softly blended and the glyph atlas uses 32 brightness levels for smoother transitions. Every photo — already saved or newly uploaded — is processed automatically with edge-preserving smoothing, fine-detail sharpening and adaptive per-image contrast across its tonal range, so small details (faces, hair, text, contours) stay crisp at any density up to 400%.
- **Saved wallpapers with mouse-wheel thumbnails**: the **«СОХРАНЁННЫЕ ОБОИ»** block shows a scrollable wheel of thumbnails (3 columns; scroll with the mouse wheel, click to select) and the counter; there is no separate apply button — select a photo and press **«СДЕЛАТЬ ОБОЯМИ»** at the bottom. The **«ГАЛЕРЕЯ…»** button spans the block width and opens all saved photos with a large preview, apply and delete buttons.
- Photo animation toggle **«Анимация фото-обоев»**: when on, only the ASCII characters in place change over time (no image swaying or shifting); when off, the photo wallpaper is completely static.
- RU / ENG interface (switch in the top-right corner of the settings window, saved in `config.ini`).
- **Taskbar color for the eye wallpaper**: when the ASCII eye is active, the taskbar gets a dark muted tint derived from the current eye theme. The checkbox **«Панель задач под цвет глаза» / "Match taskbar to eye color"** on the Eye tab turns this on or off. Photo wallpapers never tint the taskbar, and turning the checkbox off, switching to a photo wallpaper or exiting restores the original Windows taskbar color.
- Your previous wallpaper is saved at startup and restored when the app exits.
- Fixed-size settings window (880×510) with two tabs — **Eye / Глаз** and **My Wallpapers / Мои обои**; tray icon, autostart option. Changes apply instantly. On the **Eye / Глаз** tab the bottom-left button is **«ПОСТАВИТЬ ГЛАЗ НА ОБОИ»**: it returns the eye from photo wallpaper (the photo stays in the gallery); on the **My Wallpapers / Мои обои** tab the bottom-left button is **«СДЕЛАТЬ ОБОЯМИ»**: it applies the photo selected in the wheel, and **«ВЫХОД»** is always on the right.

## Download / Запуск

1. Download `AsciiEye-portable.zip` (or `AsciiEye.exe` + the two `.ttf` files next to it).
2. Unpack the zip into any folder and run `AsciiEye.exe` on Windows 10/11 (.NET Framework 4.x is built into Windows).
3. Click the tray icon to open settings; right-click the tray icon → Exit / Выход.

The app remembers the current wallpaper before enabling itself and restores it on exit. Taskbar tint is used only for the eye wallpaper (and can be disabled with the checkbox); photo wallpapers keep the default Windows taskbar color.

## Build / Сборка

Requires the built-in C# compiler from .NET Framework 4.x:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /optimize+ `
  /win32icon:AsciiEye.ico /out:AsciiEye.exe `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  AsciiEye.cs SettingsForm.cs
```

Put `JetBrainsMono-Regular.ttf` and `JetBrainsMono-Bold.ttf` next to `AsciiEye.exe` (or into `%LOCALAPPDATA%\AsciiEye\fonts\`), otherwise the app falls back to Consolas.

## Project files

| File | Purpose |
| --- | --- |
| `AsciiEye.cs` | Rendering engine, themes, photo pixel colors, wallpaper restore, tray, localization |
| `SettingsForm.cs` | Settings window with Eye / My Wallpapers tabs, saved photo gallery and preview, presets, RU/ENG switch |
| `AsciiEye.ico` | Application / tray / window icon |
| `JetBrainsMono-*.ttf` | Bundled font (SIL Open Font License 1.1, see `OFL-JetBrainsMono.txt`) |
| `AsciiEye.exe`, `AsciiEye-portable.zip` | Prebuilt Windows binaries |
| `README.txt` | Short offline readme for the portable zip |

## Credits

- Author: **HakkiMura**
- Font: [JetBrains Mono](https://www.jetbrains.com/lp/mono/) — SIL Open Font License 1.1 (`OFL-JetBrainsMono.txt`).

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
- Custom photo wallpaper: open **«СВОИ ФОТО — ASCII-ОБОИ»** in settings, click **«ЗАГРУЗИТЬ ФОТО»** and choose any JPG/PNG/BMP/GIF — the picture becomes a full-screen detailed ASCII wallpaper in the colors of the active theme; **«УБРАТЬ ФОТО»** returns the eye. The photo path is saved in `config.ini`.
- Photo animation toggle **«Анимация фото-обоев»**: when on, the photo gently ripples, shimmers and sparkles as ASCII; when off, the photo wallpaper is completely static.
- Taskbar auto-color for custom photos: when a photo is active, the taskbar tint is calculated from the photo's dominant color (checkbox **«Панель задач под цвет фото»**); with the eye wallpaper it matches the theme as before.
- RU / ENG interface (switch in the top-right corner of the settings window, saved in `config.ini`).
- Taskbar tint matches the theme background (light taskbar for the White theme) or the dominant color of a custom photo; restored on exit.
- Your previous wallpaper is saved at startup and restored when the app exits.
- Fixed-size settings window (880×604), tray icon, autostart option.

## Download / Запуск

1. Download `AsciiEye-portable.zip` (or `AsciiEye.exe` + the two `.ttf` files next to it).
2. Unpack the zip into any folder and run `AsciiEye.exe` on Windows 10/11 (.NET Framework 4.x is built into Windows).
3. Click the tray icon to open settings; right-click the tray icon → Exit / Выход.

The app remembers the current wallpaper before enabling itself and restores it on exit (also restores Windows taskbar colors and light/dark taskbar mode).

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
| `AsciiEye.cs` | Rendering engine, themes, wallpaper embedding, taskbar/wallpaper restore, tray, localization |
| `SettingsForm.cs` | Settings window, presets, RU/ENG switch |
| `AsciiEye.ico` | Application / tray / window icon |
| `JetBrainsMono-*.ttf` | Bundled font (SIL Open Font License 1.1, see `OFL-JetBrainsMono.txt`) |
| `AsciiEye.exe`, `AsciiEye-portable.zip` | Prebuilt Windows binaries |
| `README.txt` | Short offline readme for the portable zip |

## Credits

- Author: **HakkiMura**
- Font: [JetBrains Mono](https://www.jetbrains.com/lp/mono/) — SIL Open Font License 1.1 (`OFL-JetBrainsMono.txt`).

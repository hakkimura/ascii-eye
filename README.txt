ASCII Eye — live ASCII eye wallpaper
====================================
Author: HakkiMura

Why Windows may warn (SmartScreen "Windows protected your PC", Defender, Smart App Control): the app is unsigned (no code-signing certificate) and a fresh build has no SmartScreen reputation yet; a file downloaded from the internet also gets the Mark of the Web. The app attaches its window to the desktop and tints the taskbar through per-user theme settings, which behaviour heuristics may find suspicious in a small unsigned program; it makes no network connections and installs no drivers or services. If blocked: right-click AsciiEye.exe -> Properties -> tick Unblock -> OK; for SmartScreen click More info -> Run anyway only if you downloaded it from the author's repository; Defender false positives can be reported at Microsoft Security Intelligence and allowed in Protection history; on Windows 11 with Smart App Control an unsigned app is blocked until Smart App Control is turned off in Windows Security -> App & browser control (this lowers protection).

Run: double-click AsciiEye.exe (Windows 10 or Windows 11; .NET Framework 4.x is built into Windows).
The app immediately becomes your desktop wallpaper: the eye is drawn behind desktop icons. For the eye wallpaper, the taskbar gets a dark tint matching the theme; you can turn this off with the "Match taskbar to eye color" checkbox on the Eye tab. Photo wallpapers never change the taskbar color—Windows keeps its normal taskbar color.

Windows 11 compatibility: on Windows 11 24H2 (build 26100+) and newer the eye is drawn as a layered WS_EX_LAYERED child window of Progman behind desktop icons, with click-through so icons stay clickable. On Windows 10 and older Windows 11 builds the classic WorkerW host is used. Explorer restarts, hidden desktop icons, per-monitor DPI awareness, automatic retries while Explorer is starting, and the compatibility paint path on Windows 11 are supported. On Windows 10, frames are presented directly for maximum performance. Use AsciiEye.exe --compat to force the compatibility paint path on any Windows version.

Tray icon (black eye; if hidden, click the ^ arrow near the clock):
  • click the icon — open the settings window with two tabs: Eye and My Wallpapers (themes, size sliders, brightness, tilt, gaze range, FPS, motion smoothing, blink intensity, presets, autostart);
  • right-click — Settings… / Exit.
The settings window has a fixed compact size (880×510); changes apply instantly. At the bottom left of the Eye tab is "Put Eye on Wallpaper": returns the eye from a photo wallpaper (the photo stays in the gallery); Exit is on the right. On the My Wallpapers tab, the bottom-left button is "Set as Wallpaper".

MY WALLPAPERS TAB — PHOTO AND GIF WALLPAPERS FROM ANY PICTURES YOU ADD:
  • "Upload Photo / GIF" — choose JPG/PNG/BMP/TIFF or animated GIF: the file is copied into the saved library and selected in the wheel; to put it on the wallpaper, press "Set as Wallpaper" at the bottom left;
  • "Put Eye on Wallpaper" — return to the regular eye (the picture stays in the gallery);
  • photo wallpapers have their own "Photo density" and "Photo brightness" sliders — they do not change the eye settings; character density for both the eye and photo wallpapers ranges from 80% to 400%;
  • animated GIF: every frame is decoded and converted to ASCII and played in a loop using the GIF's own frame delays; photo theme, custom color and "From Photo" colors apply to every frame; very long or heavy GIFs are capped (up to 160 frames, 64 MB frame cache, work budget) with even frame subsampling so the original loop timing is kept;
  • "Animate photo / GIF" checkbox — for a static photo ASCII characters change in place without swaying; for a GIF it plays the frames (no glyph wobble); when unchecked (or Pause is on), the wallpaper freezes on the current frame;
  • "Photo wallpaper theme": all 8 eye themes as separate buttons — the selected palette applies only to the photo wallpaper and does not change the eye theme (eye and photo themes are stored separately); "Custom Color" opens the built-in dark color picker (hue, saturation and brightness sliders, HEX and RGB) without standard "custom colors" boxes; the color applies to the photo wallpaper in real time, and Cancel restores the previous color; "From Photo" colors every ASCII symbol with the actual color of the corresponding source pixel; shadows stay dark and neutral like the original, without a green/olive tint; neighboring cells are softly blended with edge preservation, details are enhanced, and contrast adapts automatically to each photo; glyphs use 32 brightness levels for smoother transitions; the same processing applies to all saved and newly uploaded photos;
  • "Saved wallpapers": a 3-column thumbnail wheel — scroll with the mouse wheel, click to select a photo (double-click also only selects); there is no separate "Apply" button — put the selected photo on the wallpaper with "Set as Wallpaper" at the bottom left; the full-width "Gallery…" button opens a window with all saved photos, a large preview, apply and delete buttons;
  • the active photo/GIF path, animation choice and photo settings are saved in config.ini and restored on the next launch; pictures are fitted to the screen while preserving aspect ratio.

Interface language: in the top-right corner of the settings window, the RU / ENG buttons switch the settings window, tray menu and HUD between Russian and English (the choice is saved in config.ini).

When exiting via the tray, the wallpaper that was active before launch is restored (the app remembers it at startup and restores it on exit), and the taskbar returns to its original Windows color. Photo wallpapers never change the taskbar.
The whole folder can be copied anywhere—keep the font files next to AsciiEye.exe.

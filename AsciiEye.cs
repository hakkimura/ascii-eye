using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AsciiEyeApp
{
    static class Native
    {
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] public static extern IntPtr SetParent(IntPtr child, IntPtr parent);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
        [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        public static uint LastInputTick()
        {
            LASTINPUTINFO lii = new LASTINPUTINFO();
            lii.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (!GetLastInputInfo(ref lii)) return 0;
            return lii.dwTime;
        }
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int cmd);
        [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(POINT p);
        [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr hWnd, uint flags);
        [DllImport("user32.dll")] public static extern IntPtr GetParent(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern int GetSystemMetrics(int nIndex);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)] static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)] static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)] static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)] static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);
        public static int GetWindowLong(IntPtr hWnd, int nIndex)
        {
            return IntPtr.Size == 8 ? unchecked((int)GetWindowLongPtr64(hWnd, nIndex).ToInt64()) : GetWindowLong32(hWnd, nIndex);
        }
        public static void SetWindowLong(IntPtr hWnd, int nIndex, int value)
        {
            if (IntPtr.Size == 8) SetWindowLongPtr64(hWnd, nIndex, new IntPtr(value));
            else SetWindowLong32(hWnd, nIndex, value);
        }
        public static void EnableDpiAwareness()
        {
            try { if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch { }
            try { SetProcessDPIAware(); } catch { }
        }

        public static bool ForceCompat = false;

        public static bool IsWindows11()
        {
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion", false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("CurrentBuildNumber");
                        int build;
                        if (v != null && int.TryParse(v.ToString(), out build) && build >= 22000) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool IsWindows11LayeredHost()
        {
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion", false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("CurrentBuildNumber");
                        int build;
                        if (v != null && int.TryParse(v.ToString(), out build) && build >= 26100) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder sb, int max);
        public struct POINT { public int X, Y; }
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern IntPtr GetShellWindow();
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        public struct RECT { public int Left, Top, Right, Bottom; }
        [DllImport("winmm.dll")] public static extern uint timeBeginPeriod(uint uPeriod);
        [DllImport("winmm.dll")] public static extern uint timeEndPeriod(uint uPeriod);
        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll", SetLastError = true)] public static extern int SetDIBitsToDevice(IntPtr hdc, int x, int y, int dx, int dy, int sx, int sy, int start, int lines, IntPtr bits, ref BITMAPINFO bmi, uint usage);
        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public int biSize, biWidth, biHeight;
            public short biPlanes, biBitCount;
            public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
        }

        static bool CoversPrimaryScreen(IntPtr h, long screenArea)
        {
            RECT r;
            if (!GetWindowRect(h, out r)) return false;
            long w = r.Right - r.Left, hh = r.Bottom - r.Top;
            if (w <= 0 || hh <= 0) return false;
            return w * hh >= screenArea * 3 / 4;
        }

        public static IntPtr FindWallpaperHost(out bool viaProgman, out bool layeredBehindIcons)
        {
            viaProgman = false;
            layeredBehindIcons = false;
            IntPtr progman = FindWindow("Progman", null);
            IntPtr res;
            if (progman != IntPtr.Zero)
            {
                SendMessageTimeout(progman, 0x052C, new IntPtr(0xD), new IntPtr(0x1), 0x0002, 1000, out res);
                System.Threading.Thread.Sleep(100);
                SendMessageTimeout(progman, 0x052C, IntPtr.Zero, IntPtr.Zero, 0x0002, 800, out res);
                System.Threading.Thread.Sleep(100);
                if (IsWindows11LayeredHost())
                {
                    IntPtr defView = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
                    IntPtr childWorker = FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);
                    if (defView != IntPtr.Zero && childWorker != IntPtr.Zero)
                    {
                        viaProgman = true;
                        layeredBehindIcons = true;
                        return progman;
                    }
                }
            }

            List<IntPtr> workers = new List<IntPtr>();
            IntPtr firstWorkerWithDef = IntPtr.Zero;
            EnumWindowsProc cb = delegate(IntPtr h, IntPtr l)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder(64);
                GetClassName(h, sb, 64);
                string cls = sb.ToString();
                if (cls == "WorkerW")
                {
                    workers.Add(h);
                    if (firstWorkerWithDef == IntPtr.Zero && FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero)
                        firstWorkerWithDef = h;
                }
                return true;
            };
            EnumWindows(cb, IntPtr.Zero);

            int sw = GetSystemMetrics(0), sh = GetSystemMetrics(1);
            long screenArea = (long)Math.Max(1, sw) * Math.Max(1, sh);

            // Classic Windows 10/11 layout: a WorkerW hosting SHELLDLL_DefView (icons),
            // with a plain WorkerW directly behind it that hosts the wallpaper.
            if (firstWorkerWithDef != IntPtr.Zero)
            {
                IntPtr behind = FindWindowEx(IntPtr.Zero, firstWorkerWithDef, "WorkerW", null);
                if (behind != IntPtr.Zero && behind != firstWorkerWithDef && CoversPrimaryScreen(behind, screenArea)) return behind;
                int idx = workers.IndexOf(firstWorkerWithDef);
                for (int i = idx + 1; i < workers.Count; i++)
                    if (CoversPrimaryScreen(workers[i], screenArea)) return workers[i];
            }

            // Windows 11 / 24H2: desktop icons may live under Progman, or be hidden.
            // Pick a visible full-screen WorkerW that has no SHELLDLL_DefView child.
            for (int i = 0; i < workers.Count; i++)
            {
                IntPtr w = workers[i];
                if (w == firstWorkerWithDef) continue;
                if (FindWindowEx(w, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero) continue;
                if (IsWindowVisible(w) && CoversPrimaryScreen(w, screenArea)) return w;
            }
            for (int i = 0; i < workers.Count; i++)
            {
                IntPtr w = workers[i];
                if (w == firstWorkerWithDef) continue;
                if (CoversPrimaryScreen(w, screenArea)) return w;
            }

            if (progman != IntPtr.Zero)
            {
                IntPtr childWorker = FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);
                if (childWorker != IntPtr.Zero) return childWorker;
                viaProgman = true;
                return progman;
            }
            return IntPtr.Zero;
        }

        public static IntPtr FindWorkerW()
        {
            bool viaProgman, layeredBehindIcons;
            return FindWallpaperHost(out viaProgman, out layeredBehindIcons);
        }
    }

    static class IconFactory
    {
        public static Bitmap DrawEye(int size)
        {
            int big = 192;
            Bitmap hi = new Bitmap(big, big, PixelFormat.Format32bppArgb);
            string ramp = " .,:;-~=+*!|/()[]{}<>?0123456789aceosx$#%&@";
            char[] chars = ramp.ToCharArray();
            using (Graphics g = Graphics.FromImage(hi))
            {
                g.Clear(Color.Black);
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                int cols = 30, rows = 24;
                float cw = big / (float)cols, ch = big / (float)rows;
                using (Font f = new Font("Consolas", 8f, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    double ct = 0.987, st = -0.16;
                    for (int r = 0; r < rows; r++)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            double px = (c + 0.5) * cw, py = (r + 0.5) * ch;
                            double u = (px - big * 0.5) / (big * 0.45), v = (py - big * 0.5) / (big * 0.45);
                            double x = u * ct - v * st, y = u * st + v * ct;
                            if (Math.Abs(x) >= 1) continue;
                            double f2 = Math.Pow(Math.Max(0.0, 1 - x * x), 0.45);
                            double yTop = -0.56 * f2, yBot = 0.48 * f2;
                            if (y <= yTop || y >= yBot) continue;
                            double rr = Math.Sqrt(x * x + y * y);
                            double br;
                            if (rr < 0.15) continue;
                            else if (rr < 0.42)
                            {
                                double th = Math.Atan2(y, x);
                                br = 0.35 + 0.42 * (0.5 + 0.5 * Math.Sin(th * 14 + rr * 22));
                                if (rr > 0.36) br *= 0.72;
                                if (x > -0.21 && x < -0.08 && y > -0.29 && y < -0.14) br = 1.0;
                            }
                            else { int h = Math.Abs((c * 37 + r * 91) % 17); br = 0.72 + 0.22 * (h / 17.0); }
                            double bd = br + ((((c * 53 + r * 29) % 13) / 13.0) - 0.5) * 0.05;
                            int idx = (int)(bd * chars.Length);
                            if (idx < 2) continue;
                            if (idx >= chars.Length) idx = chars.Length - 1;
                            int gray = (int)(70 + 185 * Math.Min(1.0, Math.Max(0.0, br)));
                            using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, gray, gray, gray)))
                                g.DrawString(chars[idx].ToString(), f, sb, new RectangleF(c * cw, r * ch, cw, ch), sf);
                        }
                    }
                }
            }
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g2 = Graphics.FromImage(bmp))
            {
                g2.Clear(Color.Black);
                g2.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g2.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g2.DrawImage(hi, new Rectangle(0, 0, size, size));
            }
            hi.Dispose();
            return bmp;
        }
    }

    static class TaskbarTint
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, UIntPtr wParam, string lParam, uint flags, uint timeout, out UIntPtr result);

        static bool loaded, hasBackup;
        static int oldAccent = -1, oldColor = -1, oldGlow = -1, oldPrev = -1, oldMenu = -1, oldStart = -1, oldSysLight = -1, oldAuto = -1;
        static byte[] oldPal = null;
        static readonly string BkPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "taskbar_backup.ini");
        const string DwmKey = @"Software\Microsoft\Windows\DWM";
        const string PersKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        const string AccKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent";

        static int GetInt(string key, string name, int def) { try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(key, false)) { if (k == null) return def; object v = k.GetValue(name); return v is int ? (int)v : def; } } catch { return def; } }
        static void SetInt(string key, string name, int value) { try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(key, true)) { if (k == null) return; if (value == -1) k.DeleteValue(name, false); else k.SetValue(name, value, RegistryValueKind.DWord); } } catch { } }
        static byte[] GetBytes(string key, string name) { try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(key, false)) { if (k == null) return null; return k.GetValue(name) as byte[]; } } catch { return null; } }
        static void SetBytes(string key, string name, byte[] value) { try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(key, true)) { if (k == null) return; if (value == null) k.DeleteValue(name, false); else k.SetValue(name, value, RegistryValueKind.Binary); } } catch { } }
        static string ToHex(byte[] b) { if (b == null) return ""; System.Text.StringBuilder sb = new System.Text.StringBuilder(); for (int i = 0; i < b.Length; i++) sb.Append(b[i].ToString("X2")); return sb.ToString(); }
        static byte[] FromHex(string s) { if (string.IsNullOrEmpty(s)) return null; try { int n = s.Length / 2; byte[] b = new byte[n]; for (int i = 0; i < n; i++) b[i] = Convert.ToByte(s.Substring(i * 2, 2), 16); return b; } catch { return null; } }

        static void EnsureBackup()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                if (File.Exists(BkPath))
                {
                    foreach (string line in File.ReadAllLines(BkPath))
                    {
                        int eq = line.IndexOf('=');
                        if (eq < 1) continue;
                        string k = line.Substring(0, eq), v = line.Substring(eq + 1);
                        int iv;
                        if (k == "palette") oldPal = FromHex(v);
                        else if (int.TryParse(v, out iv))
                        {
                            if (k == "accent") oldAccent = iv;
                            else if (k == "color") oldColor = iv;
                            else if (k == "glow") oldGlow = iv;
                            else if (k == "prev") oldPrev = iv;
                            else if (k == "menu") oldMenu = iv;
                            else if (k == "start") oldStart = iv;
                            else if (k == "syslight") oldSysLight = iv;
                            else if (k == "autocolor") oldAuto = iv;
                        }
                    }
                    hasBackup = true;
                    return;
                }
                oldAccent = GetInt(DwmKey, "AccentColor", -1);
                oldColor = GetInt(DwmKey, "ColorizationColor", -1);
                oldGlow = GetInt(DwmKey, "ColorizationAfterglow", -1);
                oldPrev = GetInt(PersKey, "ColorPrevalence", -1);
                oldMenu = GetInt(AccKey, "AccentColorMenu", -1);
                oldStart = GetInt(AccKey, "StartColorMenu", -1);
                oldSysLight = GetInt(PersKey, "SystemUsesLightTheme", -1);
                oldAuto = GetInt(DwmKey, "AutoColorization", -1);
                oldPal = GetBytes(AccKey, "AccentPalette");
                hasBackup = true;
                Directory.CreateDirectory(Path.GetDirectoryName(BkPath));
                File.WriteAllLines(BkPath, new string[] { "accent=" + oldAccent, "color=" + oldColor, "glow=" + oldGlow, "prev=" + oldPrev, "menu=" + oldMenu, "start=" + oldStart, "syslight=" + oldSysLight, "autocolor=" + oldAuto, "palette=" + ToHex(oldPal) });
            }
            catch { }
        }
        static void Broadcast()
        {
            try { UIntPtr res; SendMessageTimeout(new IntPtr(0xFFFF), 0x001A, UIntPtr.Zero, "ImmersiveColorSet", 0x0002, 1500, out res); } catch { }
        }
        static byte B(double v) { return (byte)Math.Max(0, Math.Min(255, Math.Round(v))); }
        public static void Apply(Color a, Color bgc, bool lightBg)
        {
            try
            {
                EnsureBackup();
                double dr = bgc.R, dg = bgc.G, db = bgc.B;
                Color e = Color.FromArgb(B(dr * 2), B(dg * 2), B(db * 2));
                int dw = unchecked((int)(0xFF000000u | ((uint)e.B << 16) | ((uint)e.G << 8) | e.R));
                byte[] pal = new byte[32];
                double[] lt = new double[] { 0.44, 0.31, 0.18 };
                int idx = 0;
                for (int i = 0; i < 3; i++) { pal[idx++] = B(e.R + (255 - e.R) * lt[i]); pal[idx++] = B(e.G + (255 - e.G) * lt[i]); pal[idx++] = B(e.B + (255 - e.B) * lt[i]); pal[idx++] = 0; }
                pal[idx++] = e.R; pal[idx++] = e.G; pal[idx++] = e.B; pal[idx++] = 0;
                double[] sh = new double[] { 0.71, 0.50, 0.33 };
                for (int i = 0; i < 3; i++) { pal[idx++] = B(e.R * sh[i]); pal[idx++] = B(e.G * sh[i]); pal[idx++] = B(e.B * sh[i]); pal[idx++] = 0; }
                if (oldPal != null && oldPal.Length >= 32) { pal[28] = oldPal[28]; pal[29] = oldPal[29]; pal[30] = oldPal[30]; pal[31] = oldPal[31]; } else { pal[28] = 16; pal[29] = 124; pal[30] = 16; pal[31] = 0; }
                int startDw = unchecked((int)(0xFF000000u | ((uint)B(e.B * 0.71) << 16) | ((uint)B(e.G * 0.71) << 8) | B(e.R * 0.71)));
                SetInt(DwmKey, "AccentColor", dw);
                SetInt(DwmKey, "ColorizationColor", dw);
                SetInt(DwmKey, "ColorizationAfterglow", dw);
                SetInt(DwmKey, "AutoColorization", 0);
                if (lightBg)
                {
                    SetInt(PersKey, "ColorPrevalence", 0);
                    SetInt(PersKey, "SystemUsesLightTheme", 1);
                }
                else
                {
                    SetInt(PersKey, "ColorPrevalence", 1);
                    SetInt(PersKey, "SystemUsesLightTheme", oldSysLight);
                }
                SetInt(AccKey, "AccentColorMenu", dw);
                SetInt(AccKey, "StartColorMenu", startDw);
                SetBytes(AccKey, "AccentPalette", pal);
                Broadcast();
            }
            catch { }
        }
        public static void Restore()
        {
            try
            {
                if (!loaded && !File.Exists(BkPath)) return;
                if (!loaded) EnsureBackup();
                if (!hasBackup) return;
                SetInt(DwmKey, "AccentColor", oldAccent);
                SetInt(DwmKey, "ColorizationColor", oldColor);
                SetInt(DwmKey, "ColorizationAfterglow", oldGlow);
                SetInt(DwmKey, "AutoColorization", oldAuto);
                SetInt(PersKey, "ColorPrevalence", oldPrev);
                SetInt(PersKey, "SystemUsesLightTheme", oldSysLight);
                SetInt(AccKey, "AccentColorMenu", oldMenu);
                SetInt(AccKey, "StartColorMenu", oldStart);
                SetBytes(AccKey, "AccentPalette", oldPal);
                Broadcast();
                try { File.Delete(BkPath); } catch { }
                loaded = false; hasBackup = false;
            }
            catch { }
        }
        public static void RestoreIfBackupExists()
        {
            try { if (File.Exists(BkPath)) Restore(); } catch { }
        }
    }

    static class WallpaperGuard
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern bool SystemParametersInfo(uint action, uint param, string value, uint winIni);
        [DllImport("user32.dll")]
        static extern bool RedrawWindow(IntPtr hwnd, IntPtr rect, IntPtr rgn, uint flags);
        const string DeskKey = @"Control Panel\Desktop";
        const uint SPI_SETDESKWALLPAPER = 0x0014;
        const uint SPIF_UPDATEINIFILE = 0x0001, SPIF_SENDCHANGE = 0x0002;
        static readonly string BkPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "wallpaper_backup.ini");
        static bool restored;

        static string ReadReg(string name)
        {
            try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(DeskKey, false)) { if (k == null) return null; object v = k.GetValue(name); return v == null ? null : v.ToString(); } }
            catch { return null; }
        }

        public static void Backup()
        {
            try
            {
                string path = ReadReg("WallPaper") ?? "";
                string style = ReadReg("WallpaperStyle") ?? "10";
                string tile = ReadReg("TileWallpaper") ?? "0";
                string dir = Path.GetDirectoryName(BkPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string cached = "";
                if (path.Length > 0 && !File.Exists(path))
                {
                    try
                    {
                        string tr = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Themes\TranscodedWallpaper");
                        if (File.Exists(tr))
                        {
                            cached = Path.Combine(dir, "wallpaper_cache.jpg");
                            File.Copy(tr, cached, true);
                        }
                    }
                    catch { cached = ""; }
                }
                File.WriteAllLines(BkPath, new string[] { "path=" + path, "style=" + style, "tile=" + tile, "cached=" + cached });
                restored = false;
            }
            catch { }
        }

        public static void Restore()
        {
            if (restored) return;
            try
            {
                string path = null, style = null, tile = null, cached = null;
                if (File.Exists(BkPath))
                {
                    foreach (string line in File.ReadAllLines(BkPath))
                    {
                        int eq = line.IndexOf('=');
                        if (eq < 1) continue;
                        string k = line.Substring(0, eq), v = line.Substring(eq + 1);
                        if (k == "path") path = v;
                        else if (k == "style") style = v;
                        else if (k == "tile") tile = v;
                        else if (k == "cached") cached = v;
                    }
                }
                if (path == null) path = ReadReg("WallPaper") ?? "";
                string apply = null;
                if (path.Length == 0) apply = "";
                else if (File.Exists(path)) apply = path;
                else if (!string.IsNullOrEmpty(cached) && File.Exists(cached)) apply = cached;
                try
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(DeskKey, true))
                    {
                        if (k != null)
                        {
                            if (style != null) k.SetValue("WallpaperStyle", style, RegistryValueKind.String);
                            if (tile != null) k.SetValue("TileWallpaper", tile, RegistryValueKind.String);
                            if (apply != null) k.SetValue("WallPaper", apply, RegistryValueKind.String);
                        }
                    }
                }
                catch { }
                if (apply != null) SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, apply, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
                RedrawWindow(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0x0185);
                restored = true;
            }
            catch { restored = true; }
        }
    }

    static class State
    {
        public const double DensityMin = 0.8, DensityMax = 4.0;
        public static int ThemeIdx = 0;
        public static int PhotoThemeIdx = 0;
        public static bool Particles = true, Scanlines = true, ShowHud = true, AutoSaccade = true, Paused = false, TopMost = false;
        public static double Density = 1.0, EyeSize = 1.0, PupilSize = 1.0, IrisSize = 1.0, Brightness = 1.0, TiltDeg = 9.2, Smooth = 1.0, BlinkIntensity = 1.0;
        public static int Fps = 30;
        public static bool FollowMouse = true;
        public static bool TaskbarTint = true;
        public static double GazeRange = 1.0;
        public static string PhotoPath = "";
        public static bool PhotoAnimate = true;
        public static double PhotoDensity = 1.0, PhotoBrightness = 1.0;
        public static bool PhotoCustomColor = false;
        public static int PhotoCustomArgb = 0;
        public static int PhotoAutoAccentArgb = 0;
        public static readonly List<string> PhotoLibrary = new List<string>();
        public static bool WallpaperMode = true;
        public static bool English = false;
        public const string Author = "HakkiMura";
        public static EyeContext Ctx;

        public static string T(string ru, string en) { return English ? en : ru; }

        static string ConfigPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "config.ini"); }
        }

        public static void Load()
        {
            bool sawPhotoTheme = false;
            try
            {
                if (File.Exists(ConfigPath))
                {
                    foreach (string line in File.ReadAllLines(ConfigPath))
                    {
                        int eq = line.IndexOf('=');
                        if (eq < 1) continue;
                        string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                        string v = line.Substring(eq + 1).Trim();
                        if (k == "theme") { int ti; if (int.TryParse(v, out ti)) ThemeIdx = Math.Max(0, Math.Min(7, ti)); }
                        else if (k == "phototheme") { int ti; if (int.TryParse(v, out ti)) PhotoThemeIdx = Math.Max(0, Math.Min(7, ti)); sawPhotoTheme = true; }
                        else if (k == "particles") Particles = v != "0";
                        else if (k == "scanlines") Scanlines = v != "0";
                        else if (k == "hud") ShowHud = v != "0";
                        else if (k == "auto") AutoSaccade = v != "0";
                        else if (k == "topmost") TopMost = v == "1";
                        else if (k == "density") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) Density = Math.Max(DensityMin, Math.Min(DensityMax, d)); }
                        else if (k == "eyesize") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) EyeSize = Math.Max(0.75, Math.Min(1.35, d)); }
                        else if (k == "pupilsize") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) PupilSize = Math.Max(0.6, Math.Min(1.5, d)); }
                        else if (k == "irisize") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) IrisSize = Math.Max(0.7, Math.Min(1.5, d)); }
                        else if (k == "follow") FollowMouse = v != "0";
                        else if (k == "taskbar") TaskbarTint = v != "0";
                        else if (k == "photo") PhotoPath = v;
                        else if (k == "photoanim") PhotoAnimate = v != "0";
                        else if (k == "photodensity") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) PhotoDensity = Math.Max(DensityMin, Math.Min(DensityMax, d)); }
                        else if (k == "photobrightness") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) PhotoBrightness = Math.Max(0.6, Math.Min(1.5, d)); }
                        else if (k == "photocustom") PhotoCustomColor = v == "1";
                        else if (k == "photocolor") { int ci; if (int.TryParse(v, out ci)) PhotoCustomArgb = ci; }
                        else if (k == "gaze") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) GazeRange = Math.Max(0.5, Math.Min(1.6, d)); }
                        else if (k == "brightness") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) Brightness = Math.Max(0.6, Math.Min(1.5, d)); }
                        else if (k == "tilt") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) TiltDeg = Math.Max(0, Math.Min(20, d)); }
                        else if (k == "fps") { int fi; if (int.TryParse(v, out fi)) Fps = Math.Max(15, Math.Min(120, fi)); }
                        else if (k == "smooth") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) Smooth = Math.Max(0.4, Math.Min(2.5, d)); }
                        else if (k == "blink") { double d; if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) BlinkIntensity = Math.Max(0, Math.Min(2.0, d)); }
                        else if (k == "lang") English = v.Trim().ToLowerInvariant().StartsWith("en");
                    }
                }
            }
            catch { }
            if (!sawPhotoTheme) PhotoThemeIdx = ThemeIdx;
            try { LoadPhotoLibrary(); } catch { }
        }

        public static void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllLines(ConfigPath, new string[] {
                    "theme=" + ThemeIdx,
                    "phototheme=" + PhotoThemeIdx,
                    "particles=" + (Particles ? "1" : "0"),
                    "scanlines=" + (Scanlines ? "1" : "0"),
                    "hud=" + (ShowHud ? "1" : "0"),
                    "auto=" + (AutoSaccade ? "1" : "0"),
                    "topmost=" + (TopMost ? "1" : "0"),
                    "density=" + Density.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "eyesize=" + EyeSize.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "pupilsize=" + PupilSize.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "irisize=" + IrisSize.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "brightness=" + Brightness.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "tilt=" + TiltDeg.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "follow=" + (FollowMouse ? "1" : "0"),
                    "taskbar=" + (TaskbarTint ? "1" : "0"),
                    "gaze=" + GazeRange.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "fps=" + Fps,
                    "smooth=" + Smooth.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "blink=" + BlinkIntensity.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "photo=" + PhotoPath,
                    "photoanim=" + (PhotoAnimate ? "1" : "0"),
                    "photodensity=" + PhotoDensity.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "photobrightness=" + PhotoBrightness.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "photocustom=" + (PhotoCustomColor ? "1" : "0"),
                    "photocolor=" + PhotoCustomArgb,
                    "lang=" + (English ? "en" : "ru")
                });
            }
            catch { }
            try { SavePhotoLibrary(); } catch { }
            try { if (Ctx != null && Ctx.Form != null) Ctx.Form.ForceApply(); } catch { }
        }

        public static string PhotoLibraryDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "photos"); }
        }

        static string PhotoListPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "photos.txt"); }
        }

        static string CanonicalPath(string p)
        {
            try { return Path.GetFullPath(p); } catch { return p ?? ""; }
        }

        static bool IsInsidePhotoLibraryDir(string path)
        {
            try
            {
                string dir = Path.GetFullPath(PhotoLibraryDir).TrimEnd('\\') + "\\";
                string full = Path.GetFullPath(path);
                return full.StartsWith(dir, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        public static bool IsInPhotoLibrary(string path)
        {
            string c = CanonicalPath(path);
            for (int i = 0; i < PhotoLibrary.Count; i++)
                if (string.Equals(CanonicalPath(PhotoLibrary[i]), c, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        static string SafePhotoFileName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "photo";
            char[] bad = Path.GetInvalidFileNameChars();
            for (int i = 0; i < name.Length; i++)
                for (int j = 0; j < bad.Length; j++)
                    if (name[i] == bad[j]) { name = name.Replace(bad[j], '_'); break; }
            name = name.Trim().Trim('.');
            return name.Length == 0 ? "photo" : name;
        }

        public static void SavePhotoLibrary()
        {
            try
            {
                string dir = Path.GetDirectoryName(PhotoListPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllLines(PhotoListPath, PhotoLibrary.ToArray());
            }
            catch { }
        }

        static void LoadPhotoLibrary()
        {
            PhotoLibrary.Clear();
            try
            {
                Directory.CreateDirectory(PhotoLibraryDir);
                if (File.Exists(PhotoListPath))
                {
                    foreach (string line in File.ReadAllLines(PhotoListPath))
                    {
                        string p = line.Trim();
                        if (p.Length == 0 || !File.Exists(p)) continue;
                        if (IsInPhotoLibrary(p)) continue;
                        PhotoLibrary.Add(CanonicalPath(p));
                    }
                }
                bool changed = false;
                if (!string.IsNullOrEmpty(PhotoPath) && File.Exists(PhotoPath))
                {
                    string full = CanonicalPath(PhotoPath);
                    if (IsInsidePhotoLibraryDir(full))
                    {
                        if (!IsInPhotoLibrary(full)) { PhotoLibrary.Add(full); changed = true; }
                    }
                    else
                    {
                        string saved = ImportPhotoToLibrary(full);
                        if (!string.IsNullOrEmpty(saved)) { PhotoPath = saved; changed = true; }
                    }
                }
                if (changed) { SavePhotoLibrary(); Save(); }
            }
            catch { }
        }

        public static string ImportPhotoToLibrary(string sourcePath)
        {
            try
            {
                if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath)) return null;
                Directory.CreateDirectory(PhotoLibraryDir);
                string full = CanonicalPath(sourcePath);
                if (IsInsidePhotoLibraryDir(full))
                {
                    if (!IsInPhotoLibrary(full)) { PhotoLibrary.Add(full); SavePhotoLibrary(); }
                    return full;
                }
                string baseName = SafePhotoFileName(Path.GetFileNameWithoutExtension(full));
                if (baseName.Length > 40) baseName = baseName.Substring(0, 40);
                string ext = Path.GetExtension(full);
                string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
                string dest = Path.Combine(PhotoLibraryDir, stamp + "-" + baseName + ext);
                int n = 2;
                while (File.Exists(dest))
                {
                    dest = Path.Combine(PhotoLibraryDir, stamp + "-" + baseName + "-" + n + ext);
                    n++;
                }
                File.Copy(full, dest, false);
                PhotoLibrary.Add(CanonicalPath(dest));
                SavePhotoLibrary();
                return CanonicalPath(dest);
            }
            catch { return null; }
        }

        public static bool RemovePhotoFromLibrary(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string target = CanonicalPath(path);
            bool removed = false;
            for (int i = PhotoLibrary.Count - 1; i >= 0; i--)
            {
                if (string.Equals(CanonicalPath(PhotoLibrary[i]), target, StringComparison.OrdinalIgnoreCase))
                {
                    PhotoLibrary.RemoveAt(i);
                    removed = true;
                }
            }
            if (IsInsidePhotoLibraryDir(target)) { try { if (File.Exists(target)) File.Delete(target); } catch { } }
            if (!string.IsNullOrEmpty(PhotoPath) && string.Equals(CanonicalPath(PhotoPath), target, StringComparison.OrdinalIgnoreCase)) PhotoPath = "";
            SavePhotoLibrary();
            return removed;
        }

        public static Bitmap LoadPhotoThumbnail(string path, int w, int h)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path) || w < 1 || h < 1) return null;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image img = Image.FromStream(fs, false, true))
                {
                    Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.FromArgb(6, 7, 10));
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        double s = Math.Min(w / (double)img.Width, h / (double)img.Height);
                        int dw = Math.Max(1, (int)Math.Round(img.Width * s));
                        int dh = Math.Max(1, (int)Math.Round(img.Height * s));
                        g.DrawImage(img, new Rectangle((w - dw) / 2, (h - dh) / 2, dw, dh));
                    }
                    return bmp;
                }
            }
            catch { return null; }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Native.EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            TaskbarTint.RestoreIfBackupExists();
            State.Load();
            bool forceWindow = false;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i].ToLowerInvariant();
                if (a == "--theme" && i + 1 < args.Length)
                {
                    string t = args[++i].ToLowerInvariant();
                    if (t == "classic") State.ThemeIdx = 0;
                    else if (t == "edward") State.ThemeIdx = 1;
                    else if (t == "yuno") State.ThemeIdx = 2;
                    else if (t == "hacker") State.ThemeIdx = 3;
                    else if (t == "scarlet") State.ThemeIdx = 4;
                    else if (t == "violet") State.ThemeIdx = 5;
                    else if (t == "black") State.ThemeIdx = 6;
                    else if (t == "white") State.ThemeIdx = 7;
                }
                else if (a == "--window" || a == "--preview") forceWindow = true;
                else if (a == "--fullscreen") forceWindow = true;
                else if (a == "--compat") Native.ForceCompat = true;
                else if (a == "--photo" && i + 1 < args.Length) State.PhotoPath = args[++i];
            }
            State.WallpaperMode = !forceWindow;
            EyeContext ctx = new EyeContext();
            State.Ctx = ctx;
            Application.Run(ctx);
        }
    }

    sealed class Theme
    {
        public string Id, Title, Credit, Brand1, Brand2, Brand3, Foot;
        public string Track, Drift, Paused, StareLabel;
        public string TitleEn, CreditEn, Brand1En, Brand2En, Brand3En, FootEn;
        public bool Ring, Embers, Hearts, Stare, HeartEmblem, Matrix, LightBg;
        public int RingStyle;
        public double[] StopPos;
        public Color[] StopCol;
        public Color[] SparkColors;
        public Color[] HeartColors;
        public Color Accent, Accent2, Bg, Panel, Amb1, Amb2, AmbC1;
        public double Amb1Strength, Amb2Strength, AccentSoftAlpha;
        public string LTitle { get { return State.English && TitleEn != null ? TitleEn : Title; } }
        public string LCredit { get { return State.English && CreditEn != null ? CreditEn : Credit; } }
        public string LBrand1 { get { return State.English && Brand1En != null ? Brand1En : Brand1; } }
        public string LBrand2 { get { return State.English && Brand2En != null ? Brand2En : Brand2; } }
        public string LBrand3 { get { return State.English && Brand3En != null ? Brand3En : Brand3; } }
        public string LFoot { get { return State.English && FootEn != null ? FootEn : Foot; } }
    }

    sealed class Ember
    {
        public double U, V, Vy, Ph, Fl, Size, Alpha;
        public int CharIdx;
        public Color Color;
    }

    sealed class Heart
    {
        public double U, V, Vy, Ph, Ph2, Size, Alpha;
        public Color Color;
    }

    sealed class BurstP
    {
        public double X, Y, Vx, Vy, Life, Max, Size;
        public int CharIdx;
        public Color Color;
    }

    sealed class EyeContext : ApplicationContext
    {
        public EyeForm Form;
        public SettingsForm SettingsWin;
        NotifyIcon tray;
        ContextMenuStrip menu;
        Icon trayIcon;
        Bitmap trayBmp;
        ToolStripMenuItem miPreview, miPause, miParticles, miScan, miHud, miAuto, miAutoStart, miExit;
        ToolStripMenuItem[] miThemes = new ToolStripMenuItem[8];
        ToolStripMenuItem[] miEye = new ToolStripMenuItem[5];
        ToolStripMenuItem[] miPupil = new ToolStripMenuItem[5];
        static readonly double[] EyeVals = new double[] { 0.75, 0.90, 1.00, 1.15, 1.35 };
        static readonly double[] PupVals = new double[] { 0.6, 0.8, 1.0, 1.2, 1.5 };
        ToolStripMenuItem[] miDens = new ToolStripMenuItem[6];
        static readonly double[] DensVals = new double[] { 0.80, 0.90, 1.00, 1.10, 1.20, 1.35 };
        const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        const string RunName = "AsciiEye";

        public EyeContext()
        {
            if (State.WallpaperMode) WallpaperGuard.Backup();
            try { AppDomain.CurrentDomain.ProcessExit += delegate { try { WallpaperGuard.Restore(); } catch { } }; } catch { }
            BuildTray();
            EyeForm f = new EyeForm(this, State.WallpaperMode);
            Form = f; MainForm = f;
            f.Show();
            try { tray.ShowBalloonTip(5000, "ASCII Eye", State.T("Глаз работает на обоях. Нажмите на значок в трее, чтобы открыть настройки.", "The eye is running as your wallpaper. Click the tray icon to open settings."), ToolTipIcon.Info); } catch { }
        }

        public void SwitchMode(bool wallpaper)
        {
            State.WallpaperMode = wallpaper;
            if (wallpaper) WallpaperGuard.Backup();
            EyeForm nf = new EyeForm(this, wallpaper);
            EyeForm old = Form;
            Form = nf;
            MainForm = nf;
            nf.Show();
            if (!wallpaper)
            {
                try { nf.Activate(); Native.SetForegroundWindow(nf.Handle); } catch { }
            }
            if (old != null && old != nf)
            {
                try { old.Close(); } catch { }
            }
        }

        public bool IsAutoStart()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    if (k == null) return false;
                    return k.GetValue(RunName) != null;
                }
            }
            catch { return false; }
        }

        public void SetAutoStart(bool on)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (k == null) return;
                    if (on) k.SetValue(RunName, "\"" + Application.ExecutablePath + "\"");
                    else k.DeleteValue(RunName, false);
                }
            }
            catch { }
        }

        public void ApplyNow()
        {
            try { if (Form != null) Form.ForceApply(); } catch { }
        }

        public void OpenSettings()
        {
            if (SettingsWin == null || SettingsWin.IsDisposed) SettingsWin = new SettingsForm();
            SettingsWin.Show();
            SettingsWin.Activate();
            try { Native.SetForegroundWindow(SettingsWin.Handle); } catch { }
        }

        public void Quit()
        {
            State.Save();
            ExitThread();
        }

        Icon MakeTrayIcon()
        {
            try { trayIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { trayIcon = null; }
            if (trayIcon == null) { trayBmp = IconFactory.DrawEye(32); trayIcon = Icon.FromHandle(trayBmp.GetHicon()); }
            return trayIcon;
        }

        void BuildTray()
        {
            menu = new ContextMenuStrip();
            miPreview = new ToolStripMenuItem(State.T("Настройки…", "Settings…"));
            miPreview.Click += delegate { OpenSettings(); };
            menu.Items.Add(miPreview);
            menu.Items.Add(new ToolStripSeparator());
            miExit = new ToolStripMenuItem(State.T("Выход", "Exit"));
            miExit.Click += delegate { State.Save(); ExitThread(); };
            menu.Items.Add(miExit);

            tray = new NotifyIcon();
            tray.Icon = MakeTrayIcon();
            tray.Text = State.T("ASCII Eye — живые обои", "ASCII Eye — live wallpaper");
            tray.ContextMenuStrip = menu;
            tray.Visible = true;
            tray.MouseClick += delegate(object s, MouseEventArgs me)
            {
                if (me.Button == MouseButtons.Left) OpenSettings();
            };
        }

        public void RefreshLanguage()
        {
            try { if (miPreview != null) miPreview.Text = State.T("Настройки…", "Settings…"); } catch { }
            try { if (miExit != null) miExit.Text = State.T("Выход", "Exit"); } catch { }
            try { if (tray != null) tray.Text = State.T("ASCII Eye — живые обои", "ASCII Eye — live wallpaper"); } catch { }
        }

        protected override void ExitThreadCore()
        {
            try
            {
                EyeForm f = Form;
                Form = null;
                try { MainForm = null; } catch { }
                if (f != null && !f.IsDisposed) { try { f.Close(); } catch { } }
                try { if (SettingsWin != null && !SettingsWin.IsDisposed) SettingsWin.Close(); } catch { }
                System.Threading.Thread.Sleep(120);
            }
            catch { }
            try { WallpaperGuard.Restore(); } catch { }
            try { TaskbarTint.Restore(); } catch { }
            try { if (tray != null) { tray.Visible = false; tray.Dispose(); } } catch { }
            try { System.Threading.Thread.Sleep(250); } catch { }
            base.ExitThreadCore();
        }
    }

    sealed class EyeForm : Form
    {
        const string RAMP = " .'`,:;\"~-_=+*!|/\\()[]{}<>?0123456789aceosx$#%&@";
        static readonly char[] CHARS = RAMP.ToCharArray();
        static readonly string[] CHAR_TEXT = MakeCharText();
        static string[] MakeCharText()
        {
            string[] a = new string[CHARS.Length];
            for (int i = 0; i < a.Length; i++) a[i] = CHARS[i].ToString();
            return a;
        }
        static readonly string[] DIGIT_TEXT = new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        static readonly int RAMP_LEN = CHARS.Length;
        const int LEVELS = 32;
        const double TAU = Math.PI * 2;
        static readonly string MONO = PickMono();
        static FontFamily monoFamily;
        static string PickMono()
        {
            try
            {
                string exeDir = System.IO.Path.GetDirectoryName(Application.ExecutablePath);
                string fontDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "fonts");
                string[] dirs = new string[] { exeDir, fontDir };
                string reg = null, bold = null;
                foreach (string dd in dirs) { string r0 = System.IO.Path.Combine(dd, "JetBrainsMono-Regular.ttf"); if (System.IO.File.Exists(r0)) { reg = r0; bold = System.IO.Path.Combine(dd, "JetBrainsMono-Bold.ttf"); break; } }
                if (reg != null && System.IO.File.Exists(reg))
                {
                    PrivateFontCollection pfc = new PrivateFontCollection();
                    pfc.AddFontFile(reg);
                    if (System.IO.File.Exists(bold)) pfc.AddFontFile(bold);
                    if (pfc.Families.Length > 0) { monoFamily = pfc.Families[0]; return monoFamily.Name; }
                }
            }
            catch { }
            return "Consolas";
        }
        static Font MakeFont(string family, float px, FontStyle style)
        {
            if (family == MONO && monoFamily != null) return new Font(monoFamily, px, style, GraphicsUnit.Pixel);
            return new Font(family, px, style, GraphicsUnit.Pixel);
        }

        readonly EyeContext ctx;
        readonly bool wallpaperMode;
        readonly bool layeredHost;
        readonly bool compatPresent;
        bool forceWindowFallback;
        static bool systemWin11Known = false;
        static bool systemWin11Value = false;
        static bool SystemWindows11
        {
            get
            {
                if (!systemWin11Known) { systemWin11Value = Native.IsWindows11(); systemWin11Known = true; }
                return systemWin11Value;
            }
        }
        float hudBottom = 26f;

        readonly Theme[] themes;
        readonly Random rand = new Random();
        readonly Stopwatch sw = new Stopwatch();
        readonly Timer timer = new Timer();
        readonly Timer layoutTimer = new Timer();

        Theme photoCustomTheme;
        int photoPaletteVersion = 0;
        bool syncedPaletteInit = false;
        bool syncedPalettePhoto, syncedPaletteCustom;
        int syncedPaletteArg, syncedPaletteVer;

        Theme Current
        {
            get
            {
                if (photoActive)
                {
                    if (State.PhotoCustomColor && photoCustomTheme != null) return photoCustomTheme;
                    return themes[State.PhotoThemeIdx];
                }
                return themes[State.ThemeIdx];
            }
        }

        int syncedTheme = -1;
        bool syncedEnglish = false;
        bool syncedScan, syncedHud, syncedTopMost, syncedTint, syncedParticles, syncedPhotoAnimate;
        Color tintBgApplied = Color.Empty;
        bool tintLight;
        double syncedDensity = -1, syncedEye = -1;
        int syncedFps = -1;

        int W, H;
        int cellW = 8, cellH = 14, cols, rows, offX, offY, fontPx = 14;
        float[] noise;
        int[] cellDst;
        int atlasW, atlasH;
        int[] atlasPix;
        GlyphRun[] glyphRuns;
        sealed class GlyphRun { public int[] Off; public int[] Pix; public byte[] A; }
        Color[] lut = new Color[256];
        int[] bgBuf;
        int[] frameBuf;
        int[] photoBuf;
        bool photoActive;
        bool needsRender = true;
        bool photoNeedsCompose = true;
        bool fullFrameValid = false;
        string photoCachedPath = "";
        double photoCachedBrightness = -1;
        bool photoCachedScan;
        int photoCachedModeType = -1, photoCachedModeTheme = -1;
        int photoCachedW = -1, photoCachedH = -1, photoCachedCols = -1, photoCachedRows = -1, photoCachedCellW = -1, photoCachedCellH = -1;
        float[] photoAnimPh1, photoAnimSp1, photoAnimPh2, photoAnimSp2;
        byte[] photoAnimAmp;
        static readonly float[] SinLut = CreateSinLut();
        int[] photoCellColor;
        int[] photoCellDst;
        int[] photoCellList;
        int photoCellCount;
        byte[] photoCellIdx, photoCellLvl;
        bool photoPixelColors;
        double photoMxLo = 0.0, photoMxRange = 1.0;
        Color photoAutoAccent = Color.Empty, photoAutoLight = Color.Empty, photoAutoDark = Color.Empty;
        bool photoCustomValid;
        bool photoCustomFromPhoto;
        int photoCustomArgbCache;
        const int MaxGifFrames = 160;
        const long GifFrameMemoryBudget = 64L * 1024 * 1024;
        const long GifWorkBudget = 5000000L;
        sealed class PhotoFrameData
        {
            public byte[] Idx;
            public byte[] Lvl;
            public int[] Color;
            public int[] List;
            public int Count;
            public double Delay;
        }
        sealed class PhotoFrameStats
        {
            public readonly int[] LumHist = new int[256];
            public readonly int[] MxHist = new int[256];
            public readonly double[] HueR = new double[24], HueG = new double[24], HueB = new double[24], HueW = new double[24];
            public double SumR, SumG, SumB, BrightR, BrightG, BrightB, DarkR, DarkG, DarkB;
            public int BrightN, DarkN, SampleN;
            public void Add(int[] rgb)
            {
                for (int i = 0; i < rgb.Length; i++)
                {
                    int v = rgb[i];
                    int R = (v >> 16) & 255, G = (v >> 8) & 255, B = v & 255;
                    double lv = (0.2126 * R + 0.7152 * G + 0.0722 * B) / 255.0;
                    int bin = (int)(lv * 255.0);
                    if (bin < 0) bin = 0; else if (bin > 255) bin = 255;
                    LumHist[bin]++;
                    int mx = Math.Max(R, Math.Max(G, B));
                    int mn = Math.Min(R, Math.Min(G, B));
                    MxHist[mx]++;
                    SumR += R; SumG += G; SumB += B; SampleN++;
                    if (lv > 0.62) { BrightR += R; BrightG += G; BrightB += B; BrightN++; }
                    if (lv < 0.16) { DarkR += R; DarkG += G; DarkB += B; DarkN++; }
                    if (mx > mn)
                    {
                        double sat = (mx - mn) / (double)mx;
                        double w = sat * sat * lv;
                        if (w > 0.00005)
                        {
                            double delta = mx - mn;
                            double hue;
                            if (mx == R) hue = 60.0 * (((G - B) / delta) % 6.0);
                            else if (mx == G) hue = 60.0 * (((B - R) / delta) + 2.0);
                            else hue = 60.0 * (((R - G) / delta) + 4.0);
                            if (hue < 0) hue += 360.0;
                            int hb = (int)(hue / 15.0) % 24;
                            if (hb < 0) hb = 0; else if (hb > 23) hb = 23;
                            HueR[hb] += R * w; HueG[hb] += G * w; HueB[hb] += B * w; HueW[hb] += w;
                        }
                    }
                }
            }
        }
        PhotoFrameData[] photoFrames;
        int photoFrameIndex;
        double photoFrameElapsed;
        bool photoIsGif;
        Bitmap frameBmp;
        int[] currentFrame;
        bool directPresent = true;
        bool wallpaperAttached = false, wallpaperAttachPending = false, wallHostIsProgman = false;
        double wallpaperAttachStart = 0, wallpaperRetryAt = 0, nextParentCheckAt = 0;
        IntPtr wallHost = IntPtr.Zero;
        IntPtr wallDc = IntPtr.Zero, wallHwnd = IntPtr.Zero, presentPtr = IntPtr.Zero;
        Graphics wallGfx;
        GCHandle presentPin;
        int[] presentBuf;
        Native.BITMAPINFO presentBmi;
        int bgW, bgH; string bgTheme; bool bgScan;
        float[] eyeGX, eyeGY, eyeGUp, eyeGLo, eyeGRingRad, eyeGRingAng, eyeSclBase, eyeGZ, eyeGShadeX;
        bool eyeGeomValid = false;
        double eyeGeomTilt = double.NaN;
        bool eyeGeomRing = false;
        int eyeC0, eyeC1, eyeR0, eyeR1;
        int[] prevRowMinC, prevRowMaxC, curRowMinC, curRowMaxC;
        int prevRowR0 = 1, prevRowR1 = 0;
        bool prevStarsDrawn = false;

        Bitmap hudCache;
        bool hudDirty = true;
        string hudKey = "";

        readonly Dictionary<string, Font> fontCache = new Dictionary<string, Font>();
        readonly StringFormat cellFmt = new StringFormat();
        readonly StringFormat centerFmt = new StringFormat();
        readonly StringFormat typoFmt = StringFormat.GenericTypographic;
        readonly SolidBrush reuseBrush = new SolidBrush(Color.White);

        struct EyeGeom { public double Cx, Cy, R; }
        EyeGeom eye;

        double gazeX, gazeY, gazeTx, gazeTy;
        double idleTx, idleTy;
        int ptrX, ptrY; bool ptrHas;
        double lastPointerTime = -100, nextSaccadeAt = 2.0;
        double clock, wake;
        double blinkStart = -1, blinkDur = 0.22, blinkAmount;
        int blinkQueue;
        double nextBlinkAt = 2.4;
        double pulse, stare, nextStareAt = 9.0, stareEnd;
        bool staring;
        uint lastInputTick;
        bool inputTickInit;
        string statusText = "";

        bool fullscreen;
        Rectangle normalBounds;

        bool panelOpen, draggingSlider;
        RectangleF panelRect, btnFs, btnTheme, btnWall, btnExit, sliderTrack, sliderHit;
        RectangleF[] optRects = new RectangleF[5];
        int hoverBtn = -1;

        Star[] stars = new Star[0];
        struct Star { public int Col, Row, CharIdx; public double Ph, Sp, Base, Size; public bool Bright; }
        readonly List<Ember> embers = new List<Ember>();
        readonly List<Heart> hearts = new List<Heart>();
        readonly List<BurstP> burst = new List<BurstP>();
        MatrixDrop[] mtx = new MatrixDrop[0];
        sealed class MatrixDrop { public int Col; public double Y, Vy, Len; }

        double lastT;

        public EyeForm(EyeContext context, bool wallpaper)
        {
            ctx = context;
            wallpaperMode = wallpaper;
            layeredHost = wallpaperMode && Native.IsWindows11LayeredHost();
            compatPresent = wallpaperMode && (SystemWindows11 || Native.ForceCompat);
            if (compatPresent) directPresent = false;
            themes = new Theme[] { MakeClassic(), MakeEdward(), MakeYuno(), MakeHacker(), MakeScarlet(), MakeViolet(), MakeBlack(), MakeWhite() };
            SetupEnglishThemes();

            if (compatPresent)
            {
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);
                DoubleBuffered = true;
            }
            else if (wallpaperMode)
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);
            }
            else
            {
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);
                DoubleBuffered = true;
            }
            KeyPreview = true;
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            cellFmt.Alignment = StringAlignment.Center;
            cellFmt.LineAlignment = StringAlignment.Center;
            cellFmt.FormatFlags = StringFormatFlags.NoClip | StringFormatFlags.NoWrap;
            centerFmt.Alignment = StringAlignment.Center;
            centerFmt.LineAlignment = StringAlignment.Center;
            centerFmt.FormatFlags = StringFormatFlags.NoClip | StringFormatFlags.NoWrap;

            if (wallpaperMode)
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                Rectangle sb = Screen.PrimaryScreen.Bounds;
                Bounds = sb;
                BackColor = Color.FromArgb(4, 9, 22);
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                ShowInTaskbar = true;
                StartPosition = FormStartPosition.CenterScreen;
                BackColor = Color.FromArgb(6, 7, 11);
                Text = Current.LTitle;
                MinimumSize = new Size(640, 400);
                float dpiScale = 1f;
                try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) { dpiScale = g.DpiX / 96f; } } catch { }
                ClientSize = new Size((int)(1240 * dpiScale), (int)(700 * dpiScale));
                TopMost = State.TopMost;
            }

            BuildLut();

            timer.Interval = Math.Max(1, (int)Math.Round(1000.0 / Math.Max(15, Math.Min(120, State.Fps))));
            timer.Tick += OnTick;
            layoutTimer.Interval = 70;
            layoutTimer.Tick += OnLayoutTimer;

            try { Native.timeBeginPeriod(1); } catch { }
            sw.Start();
            lastT = 0;
            timer.Start();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (layeredHost) cp.ExStyle |= 0x80000 | 0x20;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (wallpaperMode)
            {
                if (!TryAttachWallpaper())
                {
                    wallpaperAttachPending = true;
                    wallpaperAttachStart = sw.Elapsed.TotalSeconds;
                    wallpaperRetryAt = 0;
                    Native.ShowWindow(Handle, 0);
                    return;
                }
                wallpaperAttached = true;
            }
            RebuildLayout();
            if (!wallpaperMode) Activate();
        }

        bool TryAttachWallpaper()
        {
            if (!IsHandleCreated || !wallpaperMode) return false;
            bool viaProgman, layeredBehindIcons;
            IntPtr host = Native.FindWallpaperHost(out viaProgman, out layeredBehindIcons);
            if (host == IntPtr.Zero) return false;
            IntPtr h = Handle;
            Native.ShowWindow(h, 0);
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Rectangle sb = Screen.PrimaryScreen.Bounds;
            int scrW = Math.Max(1, Native.GetSystemMetrics(0));
            int scrH = Math.Max(1, Native.GetSystemMetrics(1));
            int w = Math.Max(scrW, sb.Width), hgt = Math.Max(scrH, sb.Height);
            Native.SetParent(h, host);
            int style = Native.GetWindowLong(h, -16);
            style = (style & ~unchecked((int)0x80000000)) | 0x40000000 | 0x10000000;
            Native.SetWindowLong(h, -16, style);
            if (layeredBehindIcons) Native.SetLayeredWindowAttributes(h, 0, 255, 2);
            IntPtr insertAfter;
            if (viaProgman)
            {
                IntPtr defView = Native.FindWindowEx(host, IntPtr.Zero, "SHELLDLL_DefView", null);
                insertAfter = defView != IntPtr.Zero ? defView : new IntPtr(1);
            }
            else insertAfter = IntPtr.Zero;
            uint flags = 0x0020 | 0x0010 | 0x0040;
            Native.SetWindowPos(h, insertAfter, 0, 0, w, hgt, flags);
            Native.ShowWindow(h, 4);
            if (layeredBehindIcons) Native.SetWindowPos(h, insertAfter, 0, 0, w, hgt, flags);
            if (Native.GetParent(h) != host) return false;
            wallHost = host;
            wallHostIsProgman = viaProgman;
            wallpaperAttached = true;
            wallpaperAttachPending = false;
            nextParentCheckAt = sw.Elapsed.TotalSeconds + 2.0;
            ReleaseWallDc();
            return true;
        }

        bool EnterWallpaperMode()
        {
            return TryAttachWallpaper();
        }

        Theme MakeClassic()
        {
            Theme t = new Theme();
            t.Id = "classic"; t.Title = "ЛЕДЯНОЙ — ASCII EYE";
            t.Credit = "[ ЛЕДЯНОЙ · ASCII EYE ]";
            t.Brand1 = "ЛЕДЯНОЙ"; t.Brand2 = "ВЗГЛЯД"; t.Brand3 = "LIVE WALLPAPER";
            t.Foot = "ЛЕДЯНОЙ — ASCII EYE";
            t.Track = "TRACKING"; t.Drift = "SACCADE"; t.Paused = "PAUSED"; t.StareLabel = "TARGET LOCKED";
            t.Ring = true; t.Embers = true; t.Hearts = false; t.Stare = false; t.HeartEmblem = false; t.RingStyle = 1;
            t.StopPos = new double[] { 0.00, 0.16, 0.36, 0.56, 0.76, 0.91, 1.00 };
            t.StopCol = new Color[] {
                Color.FromArgb(4, 12, 34), Color.FromArgb(6, 34, 78), Color.FromArgb(10, 84, 140),
                Color.FromArgb(30, 150, 180), Color.FromArgb(90, 200, 205), Color.FromArgb(200, 240, 225),
                Color.FromArgb(255, 252, 238) };
            t.SparkColors = new Color[] { Color.FromArgb(80, 190, 255), Color.FromArgb(150, 235, 255), Color.FromArgb(40, 110, 230), Color.FromArgb(210, 245, 255) };
            t.HeartColors = new Color[] { Color.FromArgb(255, 95, 162), Color.FromArgb(255, 135, 189), Color.FromArgb(224, 51, 122), Color.FromArgb(255, 179, 209) };
            t.Accent = Color.FromArgb(84, 190, 245); t.Accent2 = Color.FromArgb(130, 220, 250);
            t.AccentSoftAlpha = 0.66;
            t.Bg = Color.FromArgb(2, 6, 18); t.Panel = Color.FromArgb(3, 8, 22);
            t.Amb1 = Color.FromArgb(24, 72, 190); t.Amb1Strength = 0.10;
            t.Amb2 = Color.FromArgb(12, 44, 130); t.Amb2Strength = 0.09;
            t.AmbC1 = Color.FromArgb(4, 11, 32);
            return t;
        }

        Theme MakeEdward()
        {
            Theme t = new Theme();
            t.Id = "edward"; t.Title = "ОРАНЖЕВЫЙ — ASCII EYE";
            t.Credit = "[ ОРАНЖЕВЫЙ · ASCII EYE ]";
            t.Brand1 = "ОРАНЖЕВЫЙ"; t.Brand2 = "ОГОНЬ"; t.Brand3 = "ALCHEMY";
            t.Foot = "ОРАНЖЕВЫЙ — ASCII EYE";
            t.Track = "TRACKING"; t.Drift = "SACCADE"; t.Paused = "PAUSED"; t.StareLabel = "TARGET LOCKED";
            t.Ring = true; t.Embers = true; t.Hearts = false; t.Stare = false; t.HeartEmblem = false; t.RingStyle = 2;
            t.StopPos = new double[] { 0.00, 0.16, 0.36, 0.56, 0.76, 0.91, 1.00 };
            t.StopCol = new Color[] {
                Color.FromArgb(16, 12, 10), Color.FromArgb(56, 30, 16), Color.FromArgb(128, 66, 22),
                Color.FromArgb(205, 125, 36), Color.FromArgb(252, 185, 84), Color.FromArgb(255, 236, 196),
                Color.FromArgb(255, 250, 236) };
            t.SparkColors = new Color[] { Color.FromArgb(255, 184, 74), Color.FromArgb(255, 217, 138), Color.FromArgb(127, 211, 255), Color.FromArgb(199, 236, 255) };
            t.HeartColors = new Color[] { Color.FromArgb(255, 95, 162), Color.FromArgb(255, 135, 189), Color.FromArgb(224, 51, 122), Color.FromArgb(255, 179, 209) };
            t.Accent = Color.FromArgb(232, 164, 68); t.Accent2 = Color.FromArgb(120, 196, 236);
            t.AccentSoftAlpha = 0.66;
            t.Bg = Color.FromArgb(4, 4, 7); t.Panel = Color.FromArgb(7, 7, 11);
            t.Amb1 = Color.FromArgb(200, 120, 40); t.Amb1Strength = 0.08;
            t.Amb2 = Color.FromArgb(70, 130, 210); t.Amb2Strength = 0.05;
            t.AmbC1 = Color.FromArgb(8, 9, 15);
            return t;
        }

        Theme MakeYuno()
        {
            Theme t = new Theme();
            t.Id = "yuno"; t.Title = "РОЗОВЫЙ — ASCII EYE";
            t.Credit = "[ РОЗОВЫЙ · ASCII EYE ]";
            t.Brand1 = "РОЗОВЫЙ"; t.Brand2 = "ВЗГЛЯД"; t.Brand3 = "MIDNIGHT";
            t.Foot = "РОЗОВЫЙ — ASCII EYE";
            t.Track = "WATCHING"; t.Drift = "DRIFT"; t.Paused = "PAUSED"; t.StareLabel = "TARGET LOCKED";
            t.Ring = true; t.Embers = false; t.Hearts = true; t.Stare = true; t.HeartEmblem = true; t.RingStyle = 3;
            t.StopPos = new double[] { 0.00, 0.16, 0.36, 0.56, 0.76, 0.91, 1.00 };
            t.StopCol = new Color[] {
                Color.FromArgb(16, 4, 10), Color.FromArgb(60, 10, 26), Color.FromArgb(136, 20, 52),
                Color.FromArgb(216, 40, 90), Color.FromArgb(252, 110, 150), Color.FromArgb(255, 214, 226),
                Color.FromArgb(255, 246, 242) };
            t.SparkColors = new Color[] { Color.FromArgb(255, 122, 184), Color.FromArgb(255, 179, 214), Color.FromArgb(255, 61, 134), Color.FromArgb(224, 51, 122) };
            t.HeartColors = new Color[] { Color.FromArgb(255, 95, 162), Color.FromArgb(255, 135, 189), Color.FromArgb(224, 51, 122), Color.FromArgb(255, 179, 209) };
            t.Accent = Color.FromArgb(232, 80, 148); t.Accent2 = Color.FromArgb(240, 150, 200);
            t.AccentSoftAlpha = 0.68;
            t.Bg = Color.FromArgb(7, 3, 11); t.Panel = Color.FromArgb(11, 4, 14);
            t.Amb1 = Color.FromArgb(200, 40, 100); t.Amb1Strength = 0.09;
            t.Amb2 = Color.FromArgb(100, 30, 120); t.Amb2Strength = 0.08;
            t.AmbC1 = Color.FromArgb(12, 5, 18);
            return t;
        }

        Theme MakeSimple(string id, string title, string b1, string b2, string b3, Color[] stops, Color accent, Color accent2, Color bg, Color panel, Color amb1, double a1, Color amb2, double a2, Color ambc)
        {
            Theme t = new Theme();
            t.Id = id; t.Title = title + " — ASCII EYE"; t.Credit = "[ " + b1 + " · ASCII EYE ]";
            t.Brand1 = b1; t.Brand2 = b2; t.Brand3 = b3; t.Foot = title + " — ASCII EYE";
            t.Track = "TRACKING"; t.Drift = "SACCADE"; t.Paused = "PAUSED"; t.StareLabel = "TARGET LOCKED";
            t.Ring = true; t.Embers = true; t.Hearts = false; t.Stare = false; t.HeartEmblem = false; t.RingStyle = 2;
            t.StopPos = new double[] { 0.00, 0.16, 0.36, 0.56, 0.76, 0.91, 1.00 };
            t.StopCol = stops;
            t.SparkColors = new Color[] { stops[4], stops[5], stops[2], stops[6] };
            t.HeartColors = new Color[] { Color.FromArgb(255, 95, 162), Color.FromArgb(255, 135, 189), Color.FromArgb(224, 51, 122), Color.FromArgb(255, 179, 209) };
            t.Accent = accent; t.Accent2 = accent2; t.AccentSoftAlpha = 0.68;
            t.Bg = bg; t.Panel = panel; t.Amb1 = amb1; t.Amb1Strength = a1; t.Amb2 = amb2; t.Amb2Strength = a2; t.AmbC1 = ambc;
            return t;
        }
        Theme MakeHacker() { Theme t = MakeSimple("hacker", "ХАКЕР", "ХАКЕР", "КОД", "TERMINAL", new Color[] { Color.FromArgb(2, 12, 8), Color.FromArgb(4, 36, 20), Color.FromArgb(8, 88, 48), Color.FromArgb(24, 170, 92), Color.FromArgb(80, 240, 140), Color.FromArgb(190, 255, 220), Color.FromArgb(240, 255, 244) }, Color.FromArgb(70, 255, 140), Color.FromArgb(150, 255, 190), Color.FromArgb(1, 8, 4), Color.FromArgb(3, 12, 8), Color.FromArgb(30, 200, 90), 0.10, Color.FromArgb(16, 120, 180), 0.07, Color.FromArgb(3, 18, 10)); t.Embers = false; t.Matrix = true; t.RingStyle = 4; return t; }
        Theme MakeScarlet() { Theme t = MakeSimple("scarlet", "АЛЫЙ", "АЛЫЙ", "ЖАР", "SCARLET", new Color[] { Color.FromArgb(24, 2, 2), Color.FromArgb(110, 4, 4), Color.FromArgb(196, 8, 8), Color.FromArgb(248, 20, 14), Color.FromArgb(255, 46, 30), Color.FromArgb(255, 90, 60), Color.FromArgb(255, 150, 120) }, Color.FromArgb(255, 40, 30), Color.FromArgb(255, 110, 80), Color.FromArgb(10, 1, 1), Color.FromArgb(18, 3, 3), Color.FromArgb(255, 30, 20), 0.12, Color.FromArgb(150, 10, 10), 0.08, Color.FromArgb(30, 4, 4)); t.Ring = true; t.RingStyle = 5; return t; }
        Theme MakeViolet() { Theme t = MakeSimple("violet", "АМЕТИСТ", "АМЕТИСТ", "СУМРАК", "AMETHYST", new Color[] { Color.FromArgb(10, 4, 24), Color.FromArgb(42, 14, 84), Color.FromArgb(84, 30, 156), Color.FromArgb(146, 72, 236), Color.FromArgb(198, 142, 255), Color.FromArgb(236, 222, 255), Color.FromArgb(250, 246, 255) }, Color.FromArgb(175, 110, 255), Color.FromArgb(210, 170, 255), Color.FromArgb(5, 2, 12), Color.FromArgb(10, 5, 22), Color.FromArgb(120, 60, 230), 0.10, Color.FromArgb(60, 30, 160), 0.08, Color.FromArgb(12, 6, 30)); t.Hearts = true; t.Stare = true; t.RingStyle = 6; return t; }
        Theme MakeBlack() { Theme t = MakeSimple("black", "ЧЁРНЫЙ", "ЧЁРНЫЙ", "ТЕНЬ", "MONOCHROME", new Color[] { Color.FromArgb(8, 8, 10), Color.FromArgb(30, 30, 34), Color.FromArgb(74, 74, 80), Color.FromArgb(132, 132, 140), Color.FromArgb(200, 200, 208), Color.FromArgb(238, 238, 242), Color.FromArgb(255, 255, 255) }, Color.FromArgb(205, 205, 215), Color.FromArgb(235, 235, 245), Color.FromArgb(2, 2, 3), Color.FromArgb(8, 8, 10), Color.FromArgb(70, 70, 80), 0.04, Color.FromArgb(40, 40, 50), 0.04, Color.FromArgb(6, 6, 8)); t.Ring = true; t.Embers = false; t.RingStyle = 7; return t; }
        Theme MakeWhite() { Theme t = MakeSimple("white", "БЕЛЫЙ", "БЕЛЫЙ", "СВЕТ", "PAPER", new Color[] { Color.FromArgb(0, 0, 0), Color.FromArgb(8, 8, 8), Color.FromArgb(16, 16, 16), Color.FromArgb(24, 24, 24), Color.FromArgb(36, 36, 36), Color.FromArgb(50, 50, 50), Color.FromArgb(70, 70, 70) }, Color.FromArgb(18, 18, 18), Color.FromArgb(72, 72, 72), Color.FromArgb(255, 255, 255), Color.FromArgb(242, 242, 242), Color.FromArgb(0, 0, 0), 0.0, Color.FromArgb(0, 0, 0), 0.0, Color.FromArgb(248, 248, 248)); t.LightBg = true; t.Embers = false; t.Ring = true; t.RingStyle = 7; return t; }
        void SetThemeEn(Theme t, string title, string credit, string b1, string b2, string b3, string foot)
        {
            t.TitleEn = title; t.CreditEn = credit; t.Brand1En = b1; t.Brand2En = b2; t.Brand3En = b3; t.FootEn = foot;
        }
        void SetupEnglishThemes()
        {
            SetThemeEn(themes[0], "ICE — ASCII EYE", "[ ICE · ASCII EYE ]", "ICE", "GAZE", "LIVE WALLPAPER", "ICE — ASCII EYE");
            SetThemeEn(themes[1], "ORANGE — ASCII EYE", "[ ORANGE · ASCII EYE ]", "ORANGE", "FIRE", "ALCHEMY", "ORANGE — ASCII EYE");
            SetThemeEn(themes[2], "PINK — ASCII EYE", "[ PINK · ASCII EYE ]", "PINK", "GAZE", "MIDNIGHT", "PINK — ASCII EYE");
            SetThemeEn(themes[3], "HACKER — ASCII EYE", "[ HACKER · ASCII EYE ]", "HACKER", "CODE", "TERMINAL", "HACKER — ASCII EYE");
            SetThemeEn(themes[4], "SCARLET — ASCII EYE", "[ SCARLET · ASCII EYE ]", "SCARLET", "FLAME", "SCARLET", "SCARLET — ASCII EYE");
            SetThemeEn(themes[5], "AMETHYST — ASCII EYE", "[ AMETHYST · ASCII EYE ]", "AMETHYST", "DUSK", "AMETHYST", "AMETHYST — ASCII EYE");
            SetThemeEn(themes[6], "BLACK — ASCII EYE", "[ BLACK · ASCII EYE ]", "BLACK", "SHADOW", "MONOCHROME", "BLACK — ASCII EYE");
            SetThemeEn(themes[7], "WHITE — ASCII EYE", "[ WHITE · ASCII EYE ]", "WHITE", "LIGHT", "PAPER", "WHITE — ASCII EYE");
        }
        static double Clamp(double v, double a, double b) { return v < a ? a : (v > b ? b : v); }
        static double Smooth(double x) { x = Clamp(x, 0, 1); return x * x * (3 - 2 * x); }
        static int ClampI(int v, int a, int b) { return v < a ? a : (v > b ? b : v); }

        void BuildLut()
        {
            Theme t = Current;
            int n = t.StopPos.Length;
            for (int i = 0; i < 256; i++)
            {
                double tt = i / 255.0;
                int k = 0;
                for (int j = 0; j < n - 1; j++) { if (tt >= t.StopPos[j] && tt <= t.StopPos[j + 1]) { k = j; break; } }
                double span = Math.Max(1e-6, t.StopPos[k + 1] - t.StopPos[k]);
                double f = (tt - t.StopPos[k]) / span;
                Color a = t.StopCol[k], b = t.StopCol[k + 1];
                lut[i] = Color.FromArgb(
                    ClampI((int)Math.Round((a.R + (b.R - a.R) * f) * 0.64), 0, 255),
                    ClampI((int)Math.Round((a.G + (b.G - a.G) * f) * 0.64), 0, 255),
                    ClampI((int)Math.Round((a.B + (b.B - a.B) * f) * 0.64), 0, 255));
            }
        }

        Color PaletteColor(int l)
        {
            int i = (int)Math.Round(((l + 0.8) / LEVELS) * 255);
            return lut[ClampI(i, 0, 255)];
        }

        Font GetFont(string family, float px, bool bold)
        {
            px = Math.Max(5f, (float)Math.Round(px * 2f) / 2f);
            string key = family + "|" + px + "|" + (bold ? "b" : "r");
            Font f;
            if (!fontCache.TryGetValue(key, out f))
            {
                f = MakeFont(family, px, bold ? FontStyle.Bold : FontStyle.Regular);
                fontCache[key] = f;
            }
            return f;
        }

        int IndexOfChar(char c)
        {
            for (int i = 0; i < CHARS.Length; i++) if (CHARS[i] == c) return i;
            return 1;
        }

        void RebuildLayout()
        {
            W = ClientSize.Width; H = ClientSize.Height;
            if (W < 32 || H < 32) return;

            bool photoLayout = !string.IsNullOrEmpty(State.PhotoPath) && File.Exists(State.PhotoPath);
            double layoutDensity = photoLayout ? State.PhotoDensity : State.Density;
            int targetRows = (int)Math.Round(76 * layoutDensity);
            cellH = Math.Max(4, (int)Math.Round((double)H / targetRows));
            fontPx = Math.Max(4, (int)Math.Round(cellH * 0.94));
            try
            {
                using (Graphics mg = CreateGraphics())
                using (Font mf = MakeFont(MONO, fontPx, FontStyle.Bold))
                {
                    SizeF sz = mg.MeasureString("M", mf, new PointF(0, 0), typoFmt);
                    cellW = Math.Max(4, (int)Math.Ceiling(sz.Width));
                }
            }
            catch { cellW = 8; }
            cols = W / cellW; rows = H / cellH;
            int gridX0 = (W - cols * cellW) / 2, gridY0 = (H - rows * cellH) / 2;
            offX = gridX0; offY = gridY0;

            noise = new float[cols * rows];
            cellDst = new int[cols * rows];
            uint s = 2654435761u;
            for (int r = 0; r < rows; r++)
            {
                int rowBase = (gridY0 + r * cellH) * W + gridX0;
                int rowIdx = r * cols;
                for (int c = 0; c < cols; c++)
                {
                    s ^= s << 13; s ^= s >> 17; s ^= s << 5;
                    noise[rowIdx + c] = (s >> 8) / 16777216f;
                    cellDst[rowIdx + c] = rowBase + c * cellW;
                }
            }

            eye.Cx = W * 0.5; eye.Cy = H * 0.49; eye.R = Math.Min(W * 0.25, H * 0.44) * State.EyeSize;

            hudBottom = 26f;
            if (wallpaperMode)
            {
                try
                {
                    Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                    Rectangle sb = Screen.PrimaryScreen.Bounds;
                    int tb = Math.Max(0, sb.Bottom - wa.Bottom);
                    hudBottom = 26f + tb;
                }
                catch { }
            }

            BuildAtlas();
            BuildBackground(false);
            BuildStars();
            BuildParticles();

            frameBuf = photoLayout ? null : new int[W * H];
            currentFrame = null;
            if (presentPin.IsAllocated) { presentPin.Free(); presentBuf = null; presentPtr = IntPtr.Zero; }
            if (frameBmp != null) { frameBmp.Dispose(); frameBmp = null; }
            if (!wallpaperMode || compatPresent || !directPresent) frameBmp = new Bitmap(W, H, PixelFormat.Format32bppRgb);
            hudDirty = true;
            draggingSlider = false;
            fullFrameValid = false;
            eyeGeomValid = false;
            prevRowMinC = new int[rows]; prevRowMaxC = new int[rows];
            curRowMinC = new int[rows]; curRowMaxC = new int[rows];
            for (int i = 0; i < rows; i++) { prevRowMaxC[i] = -1; curRowMaxC[i] = -1; }
            prevRowR0 = 1; prevRowR1 = 0;
            prevStarsDrawn = false;
            needsRender = true;
            photoNeedsCompose = true;
        }

        void BuildAtlas()
        {
            int aw = CHARS.Length * cellW, ah = LEVELS * cellH;
            using (Bitmap bmp = new Bitmap(aw, ah, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    g.TextRenderingHint = TextRenderingHint.AntiAlias;
                    using (Font f = MakeFont(MONO, fontPx, FontStyle.Bold))
                    {
                        for (int l = 0; l < LEVELS; l++)
                        {
                            using (SolidBrush br = new SolidBrush(PaletteColor(l)))
                            {
                                for (int i = 1; i < CHARS.Length; i++)
                                {
                                    g.DrawString(CHARS[i].ToString(), f, br, new RectangleF(i * cellW, l * cellH, cellW, cellH), cellFmt);
                                }
                            }
                        }
                    }
                }
                BitmapData bd = bmp.LockBits(new Rectangle(0, 0, aw, ah), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
                atlasW = aw; atlasH = ah;
                atlasPix = new int[aw * ah];
                for (int y = 0; y < ah; y++)
                    Marshal.Copy(IntPtr.Add(bd.Scan0, y * bd.Stride), atlasPix, y * aw, aw);
                bmp.UnlockBits(bd);
            }
            BuildGlyphRuns();
        }

        void BuildGlyphRuns()
        {
            int w = W;
            int cw = cellW, chh = cellH, aw = atlasW;
            int[] ap = atlasPix;
            GlyphRun[] runs = new GlyphRun[RAMP_LEN * LEVELS];
            for (int l = 0; l < LEVELS; l++)
            {
                int sy = l * chh;
                for (int ch = 0; ch < RAMP_LEN; ch++)
                {
                    int sx = ch * cw;
                    List<int> offs = new List<int>(cw * chh);
                    List<int> pixs = new List<int>(cw * chh);
                    List<byte> al = new List<byte>(cw * chh);
                    for (int yy = 0; yy < chh; yy++)
                    {
                        int si = (sy + yy) * aw + sx;
                        int ro = yy * w;
                        for (int xx = 0; xx < cw; xx++)
                        {
                            int sp = ap[si + xx];
                            int a = (int)((uint)sp >> 24);
                            if (a == 0) continue;
                            offs.Add(ro + xx);
                            pixs.Add(sp);
                            al.Add((byte)a);
                        }
                    }
                    runs[ch * LEVELS + l] = new GlyphRun { Off = offs.ToArray(), Pix = pixs.ToArray(), A = al.ToArray() };
                }
            }
            glyphRuns = runs;
        }

        void CompositeGlyph(int col, int row, int charIdx, int lvl)
        {
            CompositeGlyphAt(frameBuf, cellDst[row * cols + col], charIdx, lvl);
        }

        void CompositeGlyphAt(int[] fb, int dst, int charIdx, int lvl)
        {
            if (lvl < 0) lvl = 0; else if (lvl >= LEVELS) lvl = LEVELS - 1;
            if (charIdx < 1) charIdx = 1; else if (charIdx >= RAMP_LEN) charIdx = RAMP_LEN - 1;
            GlyphRun run = glyphRuns[charIdx * LEVELS + lvl];
            int[] off = run.Off;
            if (off.Length == 0) return;
            int[] pix = run.Pix;
            for (int i = 0; i < off.Length; i++)
            {
                int di = dst + off[i];
                int sp = pix[i];
                int a = (int)((uint)sp >> 24);
                int d = fb[di];
                int na = 255 - a;
                int nb = (sp & 0xFF) + (((d & 0xFF) * na) >> 8);
                int ng = ((sp >> 8) & 0xFF) + ((((d >> 8) & 0xFF) * na) >> 8);
                int nr = ((sp >> 16) & 0xFF) + ((((d >> 16) & 0xFF) * na) >> 8);
                if (nb > 255) nb = 255; if (ng > 255) ng = 255; if (nr > 255) nr = 255;
                fb[di] = unchecked((int)0xFF000000) | (nr << 16) | (ng << 8) | nb;
            }
        }

        void CompositeGlyphColoredAt(int[] fb, int dst, int charIdx, int lvl, int rgb)
        {
            if (lvl < 0) lvl = 0; else if (lvl >= LEVELS) lvl = LEVELS - 1;
            if (charIdx < 1) charIdx = 1; else if (charIdx >= RAMP_LEN) charIdx = RAMP_LEN - 1;
            GlyphRun run = glyphRuns[charIdx * LEVELS + lvl];
            int[] off = run.Off;
            if (off.Length == 0) return;
            byte[] al = run.A;
            int cr = (rgb >> 16) & 255, cg = (rgb >> 8) & 255, cb = rgb & 255;
            for (int i = 0; i < off.Length; i++)
            {
                int di = dst + off[i];
                int a = al[i];
                int d = fb[di];
                int na = 255 - a;
                int nb = ((cb * a) >> 8) + (((d & 0xFF) * na) >> 8);
                int ng = ((cg * a) >> 8) + ((((d >> 8) & 0xFF) * na) >> 8);
                int nr = ((cr * a) >> 8) + ((((d >> 16) & 0xFF) * na) >> 8);
                if (nb > 255) nb = 255; if (ng > 255) ng = 255; if (nr > 255) nr = 255;
                fb[di] = unchecked((int)0xFF000000) | (nr << 16) | (ng << 8) | nb;
            }
        }

        void EmitCellAnimated(int cell, int col, int row, double b, double hash)
        {
            double flick = FastSin(hash * 43.0 + clock * 1.4 + col * 0.7 + row * 1.3) * 0.6 + FastSin(clock * 3.2 + hash * 29.0) * 0.4;
            double bd = b + (hash - 0.5) * 0.035 + flick * 0.005;
            if (bd < 0.04) return;
            if (bd > 1) bd = 1;
            int baseIdx = (int)(bd * RAMP_LEN);
            double ph = hash * 61.7 + col * 0.37 + row * 0.53;
            int amp = hash < 0.30 ? 0 : (hash < 0.85 ? 1 : 2);
            int wob = (int)Math.Round(FastSin(clock * (0.55 + hash * 0.65) + ph) * amp + FastSin(clock * 1.6 + hash * 37.0 + col * 0.9) * (amp * 0.28));
            int idx = baseIdx + wob;
            int maxIdx = RAMP_LEN - 1;
            if (idx > maxIdx) idx = maxIdx - (idx - maxIdx);
            if (idx < 1) idx = 1 + (1 - idx);
            if (idx < 1) idx = 1; else if (idx > maxIdx) idx = maxIdx;
            int lvl = (int)(b * LEVELS);
            if (lvl >= LEVELS) lvl = LEVELS - 1;
            CompositeGlyphAt(frameBuf, cellDst[cell], idx, lvl);
        }

        void EmitCell(int cell, double b, double hash)
        {
            double bd = b + (hash - 0.5) * 0.042;
            if (bd < 0.04) return;
            if (bd > 1) bd = 1;
            int idx = (int)(bd * RAMP_LEN);
            if (idx < 1) idx = 1; else if (idx >= RAMP_LEN) idx = RAMP_LEN - 1;
            int lvl = (int)(bd * LEVELS);
            if (lvl >= LEVELS) lvl = LEVELS - 1;
            CompositeGlyphAt(frameBuf, cellDst[cell], idx, lvl);
        }

        void BuildBackground(bool force)
        {
            Theme th = Current;
            if (!force && bgBuf != null && bgW == W && bgH == H && bgTheme == th.Id && bgScan == State.Scanlines) return;
            bgW = W; bgH = H; bgTheme = th.Id; bgScan = State.Scanlines;
            bgBuf = new int[W * H];
            Color bgc = th.Bg, c0 = th.AmbC1, g1 = th.Amb1, g2 = th.Amb2;
            double s1 = th.Amb1Strength * 0.40, s2 = th.Amb2Strength * 0.40;
            double cor = Math.Sqrt((W * 0.5) * (W * 0.5) + (H * 0.5) * (H * 0.5));
            double ax = 0.46 * W, ay = 0.34 * H, bx = 0.70 * W, by = 0.22 * H;
            double vx = 0.75 * W, vy = 0.70 * H;
            double cx = W * 0.5, cy = H * 0.485;
            bool scan = State.Scanlines;
            for (int y = 0; y < H; y++)
            {
                double ddy = y - H * 0.5;
                double gyy = (y - H * 0.485) / ay;
                double byy = (y - H * 0.96) / by;
                double vyy = (y - H * 0.5) / vy;
                bool scanRow = scan && (y % 3 == 0);
                for (int x = 0; x < W; x++)
                {
                    double ddx = x - cx;
                    double dist = Math.Sqrt(ddx * ddx + ddy * ddy);
                    double f = dist / (0.7 * cor); if (f > 1) f = 1;
                    double r = c0.R + (bgc.R - c0.R) * f;
                    double g = c0.G + (bgc.G - c0.G) * f;
                    double b = c0.B + (bgc.B - c0.B) * f;

                    double gxx = (x - cx) / ax;
                    double e1 = Math.Sqrt(gxx * gxx + gyy * gyy);
                    double k1 = 1 - e1 / 0.65;
                    if (k1 > 0) { if (k1 > 1) k1 = 1; r += g1.R * s1 * k1; g += g1.G * s1 * k1; b += g1.B * s1 * k1; }

                    double bxx = (x - cx) / bx;
                    double e2 = Math.Sqrt(bxx * bxx + byy * byy);
                    double k2 = 1 - e2 / 0.65;
                    if (k2 > 0) { if (k2 > 1) k2 = 1; r += g2.R * s2 * k2; g += g2.G * s2 * k2; b += g2.B * s2 * k2; }

                    if (!th.LightBg)
                    {
                        double vxx = (x - cx) / vx;
                        double e3 = Math.Sqrt(vxx * vxx + vyy * vyy);
                        double k3 = (e3 - 0.55) / 0.45;
                        if (k3 > 0)
                        {
                            if (k3 > 1) k3 = 1;
                            double sm = k3 * k3 * (3 - 2 * k3);
                            double dk = 1 - 0.55 * sm;
                            r *= dk; g *= dk; b *= dk;
                        }
                    }
                    if (scanRow) { double sd = th.LightBg ? -4 : 5; r += sd; g += sd; b += sd; }
                    int ri = ClampI((int)r, 0, 255), gi = ClampI((int)g, 0, 255), bi = ClampI((int)b, 0, 255);
                    bgBuf[y * W + x] = unchecked((int)0xFF000000) | (ri << 16) | (gi << 8) | bi;
                }
            }
        }

        void BuildStars()
        {
            int n = (int)Math.Round(cols * rows * 0.0055);
            stars = new Star[n];
            char[] glyphs = new char[] { '.', '.', '\'', '+', '*', ':' };
            for (int i = 0; i < n; i++)
            {
                Star s = new Star();
                s.Col = rand.Next(cols);
                s.Row = rand.Next(rows);
                s.CharIdx = IndexOfChar(glyphs[rand.Next(glyphs.Length)]);
                s.Ph = rand.NextDouble() * TAU;
                s.Sp = 0.25 + rand.NextDouble() * 1.1;
                s.Base = 0.2 + rand.NextDouble() * 0.55;
                s.Bright = rand.NextDouble() < 0.12;
                s.Size = rand.NextDouble() < 0.15 ? 1.15 : 0.9;
                stars[i] = s;
            }
        }

        void BuildParticles()
        {
            embers.Clear();
            hearts.Clear();
            int nE = (int)Math.Round(cols * rows * 0.0034);
            char[] eGlyphs = new char[] { '+', '*', '.', '\'' };
            for (int i = 0; i < nE; i++)
            {
                Ember e = new Ember();
                e.U = rand.NextDouble(); e.V = rand.NextDouble();
                e.Vy = 0.02 + rand.NextDouble() * 0.035;
                e.Ph = rand.NextDouble() * TAU;
                e.Fl = 0.8 + rand.NextDouble() * 2.2;
                e.Size = 0.75 + rand.NextDouble() * 0.55;
                e.Alpha = 0.3 + rand.NextDouble() * 0.55;
                double g = rand.NextDouble();
                e.CharIdx = IndexOfChar(eGlyphs[g < 0.35 ? 0 : (g < 0.65 ? 1 : (g < 0.85 ? 2 : 3))]);
                e.Color = Current.SparkColors[rand.Next(Current.SparkColors.Length)];
                embers.Add(e);
            }
            for (int i = 0; i < 20; i++)
            {
                Heart h = new Heart();
                h.U = rand.NextDouble(); h.V = rand.NextDouble();
                h.Vy = 0.012 + rand.NextDouble() * 0.026;
                h.Ph = rand.NextDouble() * TAU;
                h.Ph2 = rand.NextDouble() * TAU;
                h.Size = 0.8 + rand.NextDouble() * 0.8;
                h.Alpha = 0.25 + rand.NextDouble() * 0.4;
                h.Color = Current.HeartColors[rand.Next(Current.HeartColors.Length)];
                hearts.Add(h);
            }
            if (Current.Matrix)
            {
                int nm = Math.Max(12, cols / 3);
                mtx = new MatrixDrop[nm];
                for (int i = 0; i < nm; i++)
                {
                    MatrixDrop d = new MatrixDrop();
                    d.Col = rand.Next(cols); d.Y = rand.NextDouble() * H * 1.4; d.Vy = 60 + rand.NextDouble() * 150; d.Len = 8 + rand.NextDouble() * 14;
                    mtx[i] = d;
                }
            }
            else mtx = new MatrixDrop[0];
        }

        void TriggerBlink(double dur) { blinkStart = clock; blinkDur = dur; }

        static bool IsDesktopForeground()
        {
            try
            {
                IntPtr fg = Native.GetForegroundWindow();
                if (fg == IntPtr.Zero) return false;
                System.Text.StringBuilder sb = new System.Text.StringBuilder(64);
                Native.GetClassName(fg, sb, 64);
                string cls = sb.ToString();
                return cls == "Progman" || cls == "WorkerW" || cls == "SHELLDLL_DefView";
            }
            catch { return false; }
        }

        int DesiredTimerIntervalMs()
        {
            if (State.Paused) return 250;
            if (photoActive && photoBuf != null)
                return State.PhotoAnimate ? 50 : 250;
            int fps = Math.Max(15, Math.Min(120, State.Fps));
            return Math.Max(1, (int)Math.Round(1000.0 / fps));
        }

        void SyncTimerInterval()
        {
            try
            {
                int ms = DesiredTimerIntervalMs();
                if (timer.Interval != ms)
                {
                    bool run = timer.Enabled;
                    if (run) timer.Stop();
                    timer.Interval = ms;
                    if (run) timer.Start();
                }
            }
            catch { }
        }

        void ApplyFps() { SyncTimerInterval(); }

        void SyncState()
        {
            bool didLayout = false;
            if (W >= 32)
            {
                EnsurePhotoCache();
                EnsurePhotoCustomTheme();
            }
            bool palPhoto = photoActive;
            bool palCustom = photoActive && State.PhotoCustomColor && photoCustomTheme != null;
            int palArg = palCustom ? State.PhotoCustomArgb : (palPhoto ? State.PhotoThemeIdx : State.ThemeIdx);
            int palVer = palCustom ? photoPaletteVersion : 0;
            if (!syncedPaletteInit || syncedPalettePhoto != palPhoto || syncedPaletteCustom != palCustom || syncedPaletteArg != palArg || syncedPaletteVer != palVer)
            {
                syncedPaletteInit = true;
                syncedPalettePhoto = palPhoto;
                syncedPaletteCustom = palCustom;
                syncedPaletteArg = palArg;
                syncedPaletteVer = palVer;
                syncedTheme = State.ThemeIdx;
                ApplyTheme();
            }
            if (syncedEnglish != State.English)
            {
                syncedEnglish = State.English;
                if (ctx != null) ctx.RefreshLanguage();
                Text = Current.LTitle;
                hudDirty = true;
            }
            bool wantTint = !photoActive && State.TaskbarTint;
            Color wantBg = Current.Bg;
            bool wantLight = Current.LightBg;
            if (syncedTint != wantTint || (wantTint && (tintBgApplied != wantBg || tintLight != wantLight)))
            {
                syncedTint = wantTint;
                if (wantTint)
                {
                    tintBgApplied = wantBg;
                    tintLight = wantLight;
                    TaskbarTint.Apply(Current.Accent, wantBg, wantLight);
                }
                else
                {
                    tintBgApplied = Color.Empty;
                    tintLight = false;
                    TaskbarTint.Restore();
                }
            }
            if (syncedScan != State.Scanlines) { syncedScan = State.Scanlines; BuildBackground(true); fullFrameValid = false; needsRender = true; photoNeedsCompose = true; }
            if (syncedParticles != State.Particles) { syncedParticles = State.Particles; fullFrameValid = false; needsRender = true; }
            if (syncedPhotoAnimate != State.PhotoAnimate)
            {
                syncedPhotoAnimate = State.PhotoAnimate;
                if (!State.PhotoAnimate) { photoNeedsCompose = true; needsRender = true; }
            }
            if (Math.Abs(syncedEye - State.EyeSize) > 1e-6) { syncedEye = State.EyeSize; RebuildLayout(); didLayout = true; }
            if (syncedHud != State.ShowHud) { syncedHud = State.ShowHud; hudDirty = true; needsRender = true; }
            double activeDensity = photoActive ? State.PhotoDensity : State.Density;
            if (Math.Abs(syncedDensity - activeDensity) > 1e-6) { syncedDensity = activeDensity; RebuildLayout(); didLayout = true; }
            if (didLayout && W >= 32)
            {
                EnsurePhotoCache();
                EnsurePhotoCustomTheme();
            }
            if (syncedFps != State.Fps) { syncedFps = State.Fps; SyncTimerInterval(); }
            bool tm = !wallpaperMode && State.TopMost;
            if (syncedTopMost != tm) { syncedTopMost = tm; try { TopMost = tm; } catch { } }
        }

        void ApplyTheme()
        {
            Text = Current.LTitle;
            BuildLut();
            burst.Clear();
            stare = 0; staring = false; stareEnd = 0; nextStareAt = clock + 9.0 + rand.NextDouble() * 5.0;
            blinkStart = -1; blinkAmount = 0; blinkQueue = 0;
            if (W > 0)
            {
                BuildAtlas();
                BuildBackground(true);
                BuildParticles();
                hudDirty = true;
            }
            eyeGeomValid = false;
            fullFrameValid = false;
            prevRowR0 = 1; prevRowR1 = 0;
            prevStarsDrawn = false;
            needsRender = true;
            photoNeedsCompose = true;
        }

        void Update(double dt)
        {
            clock += dt;
            wake = Math.Min(1, wake + dt * 1.5);
            Theme th = Current;

            Point cp = Cursor.Position;
            Point c = PointToClient(cp);
            bool pointerMoved = !ptrHas || c.X != ptrX || c.Y != ptrY;
            if (pointerMoved)
            {
                ptrX = c.X; ptrY = c.Y; ptrHas = true; lastPointerTime = clock;
            }

            if (wallpaperMode)
            {
                uint tick = Native.LastInputTick();
                if (!inputTickInit) { inputTickInit = true; lastInputTick = tick; }
                else if (tick != lastInputTick)
                {
                    lastInputTick = tick;
                    if (!pointerMoved && IsDesktopForeground())
                    {
                        pulse = 1;
                        TriggerBlink(0.2);
                    }
                }
            }

            if (th.Stare)
            {
                if (!staring && clock > nextStareAt)
                {
                    staring = true;
                    stareEnd = clock + 1.4 + rand.NextDouble() * 1.5;
                    nextStareAt = clock + 14 + rand.NextDouble() * 13;
                }
                if (staring && clock > stareEnd) staring = false;
                stare += ((staring ? 1 : 0) - stare) * (1 - Math.Exp(-dt * 7));
            }

            bool idle = !State.FollowMouse || !ptrHas || (clock - lastPointerTime > 2.6);
            if (idle)
            {
                if (!State.AutoSaccade) { gazeTx = 0; gazeTy = 0; }
                else
                {
                    if (clock > nextSaccadeAt)
                    {
                        nextSaccadeAt = clock + 1.1 + rand.NextDouble() * 2.8;
                        if (rand.NextDouble() < 0.3) { idleTx = 0; idleTy = 0; }
                        else { idleTx = rand.NextDouble() * 1.6 - 0.8; idleTy = rand.NextDouble() * 1.1 - 0.55; }
                    }
                    gazeTx = idleTx; gazeTy = idleTy;
                }
            }
            else
            {
                double pdx = ptrX - eye.Cx;
                double pdy = ptrY - eye.Cy;
                gazeTx = Clamp(pdx / (W * 0.40), -1, 1);
                gazeTy = Clamp(pdy / (H * 0.30), -1, 1);
            }
            double follow = 1 - Math.Exp(-dt * (idle ? 7.5 : 12) / Math.Max(0.25, State.Smooth));
            gazeX += (gazeTx - gazeX) * follow;
            gazeY += (gazeTy - gazeY) * follow;

            double blinkBi = Math.Max(0, Math.Min(2.0, State.BlinkIntensity));
            if (blinkBi > 0.01 && blinkStart < 0 && clock > nextBlinkAt && !(th.Stare && staring))
            {
                blinkStart = clock;
                blinkDur = 0.2 + rand.NextDouble() * 0.05;
                nextBlinkAt = clock + Math.Max(0.35, (2.6 + rand.NextDouble() * 4.4) / blinkBi);
                if (rand.NextDouble() < 0.22 * Math.Min(1.0, blinkBi)) blinkQueue = 1;
            }
            if (blinkStart >= 0)
            {
                double p = (clock - blinkStart) / blinkDur;
                if (p >= 1)
                {
                    if (blinkQueue > 0) { blinkQueue--; blinkStart = clock; blinkDur = 0.16; blinkAmount = 0; }
                    else { blinkStart = -1; blinkAmount = 0; }
                }
                else if (p < 0.44) blinkAmount = Smooth(p / 0.44);
                else if (p < 0.58) blinkAmount = 1;
                else blinkAmount = 1 - Smooth((p - 0.58) / 0.42);
            }

            pulse *= Math.Exp(-dt * 3);

            for (int i = 0; i < embers.Count; i++)
            {
                Ember e = embers[i];
                e.V -= e.Vy * dt;
                if (e.V < -0.02) { e.V = 1.02; e.U = rand.NextDouble(); }
                embers[i] = e;
            }
            for (int i = 0; i < hearts.Count; i++)
            {
                Heart h = hearts[i];
                h.V -= h.Vy * dt;
                if (h.V < -0.03) { h.V = 1.03; h.U = rand.NextDouble(); }
                hearts[i] = h;
            }
            for (int i = burst.Count - 1; i >= 0; i--)
            {
                BurstP b = burst[i];
                b.Life += dt;
                if (b.Life >= b.Max) { burst.RemoveAt(i); continue; }
                b.X += b.Vx * dt;
                b.Y += b.Vy * dt;
                double damp = Math.Exp(-dt * 2.4);
                b.Vx *= damp;
                b.Vy = b.Vy * damp + 40 * dt;
                burst[i] = b;
            }
            for (int i = 0; i < mtx.Length; i++)
            {
                MatrixDrop d = mtx[i];
                d.Y += d.Vy * dt;
                if (d.Y - d.Len * cellH > H) { d.Y = -rand.NextDouble() * 240; d.Col = rand.Next(Math.Max(1, cols)); }
            }
        }

        void SpawnBurst()
        {
            Theme th = Current;
            double yaw = gazeX * 0.62, pitch = gazeY * 0.46;
            double bx = eye.Cx + Math.Sin(yaw) * eye.R * 0.48;
            double by = eye.Cy + Math.Sin(pitch) * eye.R * 0.42;
            char[] glyphs = new char[] { '+', '*', '.', ':', '\'' };
            for (int i = 0; i < 34; i++)
            {
                BurstP p = new BurstP();
                double a = (i / 34.0) * TAU + rand.NextDouble() * 0.25;
                double sp = (0.25 + rand.NextDouble() * 0.75) * eye.R;
                p.X = bx; p.Y = by;
                p.Vx = Math.Cos(a) * sp; p.Vy = Math.Sin(a) * sp;
                p.Life = 0; p.Max = 0.45 + rand.NextDouble() * 0.65;
                p.CharIdx = IndexOfChar(glyphs[rand.Next(glyphs.Length)]);
                p.Size = 0.85 + rand.NextDouble() * 0.5;
                p.Color = th.SparkColors[rand.Next(th.SparkColors.Length)];
                burst.Add(p);
            }
        }

        static Color MixColor(Color a, Color b, double t)
        {
            t = Clamp(t, 0, 1);
            return Color.FromArgb(
                ClampI((int)Math.Round(a.R + (b.R - a.R) * t), 0, 255),
                ClampI((int)Math.Round(a.G + (b.G - a.G) * t), 0, 255),
                ClampI((int)Math.Round(a.B + (b.B - a.B) * t), 0, 255));
        }

        static Color VividColor(double cr, double cg, double cbv, double targetMax, double boost)
        {
            double mx = Math.Max(cr, Math.Max(cg, cbv));
            if (mx < 1) mx = 1;
            double k = targetMax / mx;
            double rr = cr * k, gg = cg * k, bb = cbv * k;
            double avg = (rr + gg + bb) / 3.0;
            rr = avg + (rr - avg) * boost;
            gg = avg + (gg - avg) * boost;
            bb = avg + (bb - avg) * boost;
            double mx2 = Math.Max(rr, Math.Max(gg, bb));
            if (mx2 > targetMax) { double k2 = targetMax / mx2; rr *= k2; gg *= k2; bb *= k2; }
            if (rr < 0) rr = 0; if (gg < 0) gg = 0; if (bb < 0) bb = 0;
            return Color.FromArgb(ClampI((int)Math.Round(rr), 0, 255), ClampI((int)Math.Round(gg), 0, 255), ClampI((int)Math.Round(bb), 0, 255));
        }

        static Color PhotoPixelColor(int r, int g, int b)
        {
            int mx = Math.Max(r, Math.Max(g, b));
            if (mx <= 5) return Color.Black;
            double targetMax = mx;
            if (mx < 48)
            {
                double t = mx / 48.0;
                targetMax = mx + (1.0 - t) * 26.0;
            }
            double scale = targetMax / mx;
            double rr = r * scale, gg = g * scale, bb = b * scale;
            if (mx < 48)
            {
                double lum = 0.2126 * rr + 0.7152 * gg + 0.0722 * bb;
                double desat = 0.35 * (1.0 - mx / 48.0);
                rr += (lum - rr) * desat;
                gg += (lum - gg) * desat;
                bb += (lum - bb) * desat;
            }
            return Color.FromArgb(
                ClampI((int)Math.Round(rr), 0, 255),
                ClampI((int)Math.Round(gg), 0, 255),
                ClampI((int)Math.Round(bb), 0, 255));
        }

        Theme MakePhotoCustomTheme(Color accent, Color light, Color dark, bool fromPhoto)
        {
            Theme t = new Theme();
            t.Id = fromPhoto ? "photo_from_photo" : "photo_custom";
            t.Title = fromPhoto ? "ЦВЕТ ОТ ФОТО — ASCII EYE" : "СВОЙ ЦВЕТ — ASCII EYE";
            t.Credit = fromPhoto ? "[ ОТ ФОТО · ASCII EYE ]" : "[ СВОЙ ЦВЕТ · ASCII EYE ]";
            t.Brand1 = fromPhoto ? "ОТ ФОТО" : "СВОЙ ЦВЕТ"; t.Brand2 = "ФОТО"; t.Brand3 = fromPhoto ? "PIXEL COLORS" : "CUSTOM PALETTE";
            t.Foot = fromPhoto ? "ЦВЕТ ОТ ФОТО — ASCII EYE" : "СВОЙ ЦВЕТ — ASCII EYE";
            t.Track = "TRACKING"; t.Drift = "SACCADE"; t.Paused = "PAUSED"; t.StareLabel = "TARGET LOCKED";
            t.Ring = true; t.Embers = false; t.Hearts = false; t.Stare = false; t.HeartEmblem = false; t.Matrix = false; t.LightBg = false; t.RingStyle = 1;
            t.StopPos = new double[] { 0.00, 0.16, 0.36, 0.56, 0.76, 0.91, 1.00 };
            Color c0 = MixColor(dark, Color.Black, 0.35);
            Color c1 = MixColor(dark, accent, 0.28);
            Color c2 = MixColor(dark, accent, 0.55);
            Color c3 = accent;
            Color c4 = MixColor(accent, light, 0.38);
            Color c5 = MixColor(accent, light, 0.72);
            Color c6 = light;
            t.StopCol = new Color[] { c0, c1, c2, c3, c4, c5, c6 };
            t.SparkColors = new Color[] { accent, light, c2, c5 };
            t.HeartColors = new Color[] { Color.FromArgb(255, 95, 162), Color.FromArgb(255, 135, 189), Color.FromArgb(224, 51, 122), Color.FromArgb(255, 179, 209) };
            t.Accent = accent; t.Accent2 = light; t.AccentSoftAlpha = 0.68;
            t.Bg = dark;
            t.Panel = MixColor(dark, Color.Black, 0.25);
            t.Amb1 = accent; t.Amb1Strength = 0.08;
            t.Amb2 = light; t.Amb2Strength = 0.05;
            t.AmbC1 = MixColor(dark, Color.Black, 0.55);
            if (fromPhoto)
            {
                t.Bg = Color.FromArgb(2, 3, 6);
                t.Panel = Color.FromArgb(6, 7, 10);
                t.AmbC1 = Color.FromArgb(1, 1, 2);
                t.Amb1Strength = 0.0;
                t.Amb2Strength = 0.0;
            }
            if (fromPhoto) SetThemeEn(t, "COLOR FROM PHOTO — ASCII EYE", "[ FROM PHOTO · ASCII EYE ]", "FROM PHOTO", "PHOTO", "PIXEL COLORS", "COLOR FROM PHOTO — ASCII EYE");
            else SetThemeEn(t, "CUSTOM COLOR — ASCII EYE", "[ CUSTOM COLOR · ASCII EYE ]", "CUSTOM COLOR", "PHOTO", "CUSTOM PALETTE", "CUSTOM COLOR — ASCII EYE");
            return t;
        }

        static float[] CreateSinLut()
        {
            float[] lut = new float[4096];
            for (int i = 0; i < lut.Length; i++) lut[i] = (float)Math.Sin(i * TAU / lut.Length);
            return lut;
        }

        static double FastSin(double x)
        {
            int i = (int)(x * 651.8986469044033) & 4095;
            return SinLut[i];
        }

        static double FastCos(double x)
        {
            int i = (int)((x + 1.5707963267948966) * 651.8986469044033) & 4095;
            return SinLut[i];
        }

        static readonly float[] ExpNegLut = CreateExpNegLut();
        static float[] CreateExpNegLut()
        {
            float[] a = new float[1026];
            for (int i = 0; i <= 1024; i++) a[i] = (float)Math.Exp(-i * 12.0 / 1024.0);
            a[1025] = 0f;
            return a;
        }

        static double FastExpNeg(double x)
        {
            if (x <= 0) return 1.0;
            if (x >= 12.0) return 0.0;
            double t = x * (1024.0 / 12.0);
            int i = (int)t;
            double f = t - i;
            float a = ExpNegLut[i];
            return a + (ExpNegLut[i + 1] - a) * f;
        }

        static double FastAtan2(double y, double x)
        {
            if (x == 0.0) return y > 0 ? 1.5707963267948966 : (y < 0 ? -1.5707963267948966 : 0.0);
            double ax = x < 0 ? -x : x, ay = y < 0 ? -y : y;
            bool swap = ay > ax;
            double a = swap ? ax / ay : ay / ax;
            double s = a * a;
            double r = ((-0.0464964749 * s + 0.15931422) * s - 0.327622764) * s * a + a;
            if (swap) r = 1.5707963267948966 - r;
            if (x < 0) r = 3.141592653589793 - r;
            if (y < 0) r = -r;
            return r;
        }

        void EnsurePhotoCustomTheme()
        {
            if (!photoActive || !State.PhotoCustomColor) return;
            bool pixelColors = State.PhotoCustomArgb == 0;
            if (photoCustomTheme != null && photoCustomValid && photoCustomFromPhoto == pixelColors && (pixelColors || photoCustomArgbCache == State.PhotoCustomArgb)) return;
            Color useAccent = photoAutoAccent, useLight = photoAutoLight, useDark = photoAutoDark;
            if (!pixelColors)
            {
                int carg = State.PhotoCustomArgb;
                Color chosen = Color.FromArgb(255, (carg >> 16) & 0xFF, (carg >> 8) & 0xFF, carg & 0xFF);
                useAccent = chosen;
                useLight = MixColor(chosen, Color.White, 0.72);
                useDark = MixColor(chosen, Color.Black, 0.86);
            }
            photoCustomTheme = MakePhotoCustomTheme(useAccent, useLight, useDark, pixelColors);
            photoCustomValid = true;
            photoCustomFromPhoto = pixelColors;
            photoCustomArgbCache = State.PhotoCustomArgb;
            photoPaletteVersion++;
        }

        void ReleasePhotoCache()
        {
            bool had = photoActive || photoBuf != null || photoCellIdx != null;
            photoActive = false;
            photoBuf = null;
            photoCellColor = null;
            photoCellDst = null;
            photoCellList = null;
            photoCellCount = 0;
            photoCellIdx = null;
            photoCellLvl = null;
            photoPixelColors = false;
            photoFrames = null;
            photoFrameIndex = 0;
            photoFrameElapsed = 0;
            photoIsGif = false;
            photoCustomTheme = null;
            photoCustomValid = false;
            photoAnimPh1 = null; photoAnimSp1 = null; photoAnimPh2 = null; photoAnimSp2 = null; photoAnimAmp = null;
            photoCachedPath = "";
            photoCachedModeType = -1; photoCachedModeTheme = -1;
            photoCachedBrightness = -1;
            if (had)
            {
                needsRender = true;
                photoNeedsCompose = true;
                fullFrameValid = false;
            }
        }

        void EnsurePhotoCache()
        {
            string path = State.PhotoPath;
            if (string.IsNullOrEmpty(path)) { ReleasePhotoCache(); return; }
            int modeType = State.PhotoCustomColor ? (State.PhotoCustomArgb == 0 ? 1 : 2) : 0;
            int modeTheme = State.PhotoThemeIdx;
            if (photoActive && photoBuf != null && photoCachedPath == path &&
                photoCachedBrightness == State.PhotoBrightness && photoCachedScan == State.Scanlines &&
                photoCachedW == W && photoCachedH == H && photoCachedCols == cols && photoCachedRows == rows &&
                photoCachedCellW == cellW && photoCachedCellH == cellH &&
                photoCachedModeType == modeType && photoCachedModeTheme == modeTheme) return;
            if (!File.Exists(path)) { ReleasePhotoCache(); return; }
            try
            {
                BuildPhotoCache(path);
                photoCachedPath = path;
                photoCachedModeType = modeType;
                photoCachedModeTheme = modeTheme;
                photoCachedBrightness = State.PhotoBrightness;
                photoCachedScan = State.Scanlines;
                photoCachedW = W; photoCachedH = H; photoCachedCols = cols; photoCachedRows = rows; photoCachedCellW = cellW; photoCachedCellH = cellH;
            }
            catch
            {
                ReleasePhotoCache();
            }
        }

        void BuildPhotoCache(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image img = Image.FromStream(fs, false, true))
            {
                int iw = img.Width, ih = img.Height;
                if (iw <= 0 || ih <= 0) { photoActive = false; return; }
                double targetAspect = W / (double)H;
                double srcAspect = iw / (double)ih;
                RectangleF srcRect;
                if (srcAspect > targetAspect)
                {
                    double cw = ih * targetAspect;
                    srcRect = new RectangleF((float)((iw - cw) * 0.5), 0f, (float)cw, ih);
                }
                else
                {
                    double ch = iw / targetAspect;
                    srcRect = new RectangleF(0f, (float)((ih - ch) * 0.5), iw, (float)ch);
                }
                int gifFrameCount;
                double[] gifDelays;
                if (TryReadGifFrames(img, out gifFrameCount, out gifDelays))
                {
                    BuildAnimatedPhotoCache(img, gifFrameCount, gifDelays, srcRect);
                    return;
                }
                photoFrames = null;
                photoIsGif = false;
                photoFrameIndex = 0;
                photoFrameElapsed = 0;
                double[] lum = new double[cols * rows];
                int[] rgb = new int[cols * rows];
                int[] mxHist = new int[256];
                double[] hueR = new double[24];
                double[] hueG = new double[24];
                double[] hueB = new double[24];
                double[] hueW = new double[24];
                double sumR = 0, sumG = 0, sumB = 0;
                double brightR = 0, brightG = 0, brightB = 0;
                double darkR = 0, darkG = 0, darkB = 0;
                int brightN = 0, darkN = 0;
                int sampleN = 0;
                using (Bitmap small = new Bitmap(cols, rows, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(small))
                    {
                        g.Clear(Color.Black);
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        using (ImageAttributes ia = new ImageAttributes())
                        {
                            ia.SetWrapMode(WrapMode.TileFlipXY);
                            g.DrawImage(img, new Rectangle(0, 0, cols, rows), srcRect.X, srcRect.Y, srcRect.Width, srcRect.Height, GraphicsUnit.Pixel, ia);
                        }
                    }
                    BitmapData sbd = small.LockBits(new Rectangle(0, 0, cols, rows), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                    int[] rowPx = new int[cols];
                    for (int r = 0; r < rows; r++)
                    {
                        Marshal.Copy(IntPtr.Add(sbd.Scan0, r * sbd.Stride), rowPx, 0, cols);
                        for (int c = 0; c < cols; c++)
                        {
                            int v = rowPx[c];
                            int B = v & 0xFF, G = (v >> 8) & 0xFF, R = (v >> 16) & 0xFF;
                            double lv = (0.2126 * R + 0.7152 * G + 0.0722 * B) / 255.0;
                            lum[r * cols + c] = lv;
                            rgb[r * cols + c] = (R << 16) | (G << 8) | B;
                            sumR += R; sumG += G; sumB += B; sampleN++;
                            if (lv > 0.62) { brightR += R; brightG += G; brightB += B; brightN++; }
                            if (lv < 0.16) { darkR += R; darkG += G; darkB += B; darkN++; }
                            int mx = Math.Max(R, Math.Max(G, B));
                            int mn = Math.Min(R, Math.Min(G, B));
                            if (mx > mn)
                            {
                                double sat = (mx - mn) / (double)mx;
                                double w = sat * sat * lv;
                                if (w > 0.00005)
                                {
                                    double delta = mx - mn;
                                    double hue;
                                    if (mx == R) hue = 60.0 * (((G - B) / delta) % 6.0);
                                    else if (mx == G) hue = 60.0 * (((B - R) / delta) + 2.0);
                                    else hue = 60.0 * (((R - G) / delta) + 4.0);
                                    if (hue < 0) hue += 360.0;
                                    int bin = (int)(hue / 15.0) % 24;
                                    if (bin < 0) bin = 0; else if (bin > 23) bin = 23;
                                    hueR[bin] += R * w; hueG[bin] += G * w; hueB[bin] += B * w; hueW[bin] += w;
                                }
                            }
                        }
                    }
                    small.UnlockBits(sbd);
                }
                int[] rgbDetail = new int[cols * rows];
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        int idx = r * cols + c;
                        int center = rgb[idx];
                        int cr = (center >> 16) & 255, cg = (center >> 8) & 255, cb = center & 255;
                        double sr = 0, sg = 0, sb = 0, sw = 0;
                        for (int dr = -1; dr <= 1; dr++)
                        {
                            int rn = r + dr; if (rn < 0) rn = 0; else if (rn >= rows) rn = rows - 1;
                            for (int dc = -1; dc <= 1; dc++)
                            {
                                int cn = c + dc; if (cn < 0) cn = 0; else if (cn >= cols) cn = cols - 1;
                                int sv = rgb[rn * cols + cn];
                                int nR = (sv >> 16) & 255, nG = (sv >> 8) & 255, nB = sv & 255;
                                double w;
                                if (dr == 0 && dc == 0) w = 8.0;
                                else
                                {
                                    int diff = Math.Abs(nR - cr) + Math.Abs(nG - cg) + Math.Abs(nB - cb);
                                    w = Math.Max(0.05, 1.0 - diff / 160.0);
                                }
                                sr += nR * w; sg += nG * w; sb += nB * w; sw += w;
                            }
                        }
                        int smR = (int)Math.Round(sr / sw), smG = (int)Math.Round(sg / sw), smB = (int)Math.Round(sb / sw);
                        int fr = ClampI((int)Math.Round(smR + (cr - smR) * 0.45), 0, 255);
                        int fg = ClampI((int)Math.Round(smG + (cg - smG) * 0.45), 0, 255);
                        int fb = ClampI((int)Math.Round(smB + (cb - smB) * 0.45), 0, 255);
                        rgbDetail[idx] = (fr << 16) | (fg << 8) | fb;
                        lum[idx] = (0.2126 * fr + 0.7152 * fg + 0.0722 * fb) / 255.0;
                        mxHist[Math.Max(fr, Math.Max(fg, fb))]++;
                    }
                }
                rgb = rgbDetail;
                int[] hist = new int[256];
                for (int i = 0; i < lum.Length; i++)
                {
                    int bin = (int)(lum[i] * 255.0);
                    if (bin < 0) bin = 0; else if (bin > 255) bin = 255;
                    hist[bin]++;
                }
                int total = Math.Max(1, lum.Length);
                int loIdx = 0, hiIdx = 255, acc = 0;
                for (int i = 0; i < 256; i++) { acc += hist[i]; if (acc >= total / 100) { loIdx = i; break; } }
                acc = 0;
                for (int i = 255; i >= 0; i--) { acc += hist[i]; if (acc >= total / 100) { hiIdx = i; break; } }
                if (hiIdx - loIdx < 12) { loIdx = 0; hiIdx = 255; }
                double lo = Math.Max(0.0, loIdx / 255.0 - 0.02);
                double hi = Math.Min(1.0, hiIdx / 255.0 + 0.02);
                double range = Math.Max(0.05, hi - lo);
                int hiMx = 255, loMx = 0, mxAcc = 0;
                for (int i = 0; i < 256; i++) { mxAcc += mxHist[i]; if (mxAcc >= total / 100) { loMx = i; break; } }
                mxAcc = 0;
                for (int i = 255; i >= 0; i--) { mxAcc += mxHist[i]; if (mxAcc >= total / 100) { hiMx = i; break; } }
                if (hiMx - loMx < 16) { loMx = 0; hiMx = 255; }
                photoMxLo = Math.Max(0.0, loMx / 255.0 - 0.01);
                photoMxRange = Math.Max(0.08, (hiMx - loMx) / 255.0 + 0.02);

                int best = -1; double bestW = 0;
                for (int i = 0; i < 24; i++) if (hueW[i] > bestW) { bestW = hueW[i]; best = i; }
                int nSamples = Math.Max(1, sampleN);
                double avgR = sumR / nSamples, avgG = sumG / nSamples, avgB = sumB / nSamples;
                Color autoAccent;
                if (best >= 0 && bestW > nSamples * 0.0008)
                    autoAccent = VividColor(hueR[best] / bestW, hueG[best] / bestW, hueB[best] / bestW, 225.0, 1.55);
                else
                {
                    double mxa = Math.Max(avgR, Math.Max(avgG, avgB)); if (mxa < 1) mxa = 1;
                    double ka = 200.0 / mxa;
                    autoAccent = Color.FromArgb(ClampI((int)Math.Round(avgR * ka), 0, 255), ClampI((int)Math.Round(avgG * ka), 0, 255), ClampI((int)Math.Round(avgB * ka), 0, 255));
                }
                Color autoLight;
                if (brightN > 10)
                {
                    double br = brightR / brightN, bg = brightG / brightN, bb2 = brightB / brightN;
                    double mxb = Math.Max(br, Math.Max(bg, bb2)); if (mxb < 1) mxb = 1;
                    double kb = 235.0 / mxb;
                    Color brightAvg = Color.FromArgb(ClampI((int)Math.Round(br * kb), 0, 255), ClampI((int)Math.Round(bg * kb), 0, 255), ClampI((int)Math.Round(bb2 * kb), 0, 255));
                    autoLight = MixColor(brightAvg, Color.White, 0.30);
                }
                else autoLight = MixColor(autoAccent, Color.White, 0.72);
                Color autoDark;
                if (darkN > 10)
                {
                    double dr2 = darkR / darkN, dg2 = darkG / darkN, db2 = darkB / darkN;
                    double mxd = Math.Max(dr2, Math.Max(dg2, db2)); if (mxd < 1) mxd = 1;
                    double kd = 22.0 / mxd;
                    Color darkAvg = Color.FromArgb(ClampI((int)Math.Round(dr2 * kd), 0, 255), ClampI((int)Math.Round(dg2 * kd), 0, 255), ClampI((int)Math.Round(db2 * kd), 0, 255));
                    autoDark = MixColor(darkAvg, autoAccent, 0.10);
                }
                else autoDark = MixColor(autoAccent, Color.Black, 0.86);
                State.PhotoAutoAccentArgb = autoAccent.ToArgb();
                photoAutoAccent = autoAccent;
                photoAutoLight = autoLight;
                photoAutoDark = autoDark;
                photoActive = true;
                photoCustomValid = false;
                EnsurePhotoCustomTheme();
                Theme th = Current;
                bool pixelColors = State.PhotoCustomColor && State.PhotoCustomArgb == 0;
                double bright = 0.70 + 0.30 * State.PhotoBrightness;
                int cellCount = cols * rows;
                int[] cellColor = pixelColors ? new int[cellCount] : null;
                byte[] cellIdx = new byte[cellCount];
                byte[] cellLvl = new byte[cellCount];
                int[] cellList = new int[cellCount];
                int activeCount = 0;
                for (int i = 0; i < cellCount; i++)
                {
                    double b;
                    int packedColor = 0;
                    if (pixelColors)
                    {
                        int sv = rgb[i];
                        int cr = (sv >> 16) & 255, cg = (sv >> 8) & 255, cb = sv & 255;
                        int mx = Math.Max(cr, Math.Max(cg, cb));
                        if (mx <= 5) continue;
                        double t = Clamp((mx / 255.0 - photoMxLo) / photoMxRange, 0, 1);
                        double tv = Math.Pow(t, 0.72);
                        b = (0.05 + 0.95 * tv) * bright;
                        if (b < 0.04) continue;
                        if (b > 1) b = 1;
                        Color cc = PhotoPixelColor(cr, cg, cb);
                        if (cc.R == 0 && cc.G == 0 && cc.B == 0) continue;
                        packedColor = (cc.R << 16) | (cc.G << 8) | cc.B;
                    }
                    else
                    {
                        double t = Clamp((lum[i] - lo) / range, 0, 1);
                        t = Math.Pow(t, 0.90);
                        double ink = th.LightBg ? 1.0 - t : t;
                        b = ink * bright;
                        if (b < 0.055) continue;
                        if (b > 1) b = 1;
                    }
                    int idx = 1 + (int)(b * (RAMP_LEN - 2));
                    if (idx < 1) idx = 1; else if (idx >= RAMP_LEN) idx = RAMP_LEN - 1;
                    int lvl = (int)(b * LEVELS);
                    if (lvl >= LEVELS) lvl = LEVELS - 1;
                    cellIdx[i] = (byte)idx;
                    cellLvl[i] = (byte)lvl;
                    if (pixelColors) cellColor[i] = packedColor;
                    cellList[activeCount++] = i;
                }
                byte[] animAmp = new byte[cellCount];
                float[] animPh1 = new float[cellCount], animSp1 = new float[cellCount], animPh2 = new float[cellCount], animSp2 = new float[cellCount];
                for (int c = 0; c < cols; c++)
                {
                    for (int r = 0; r < rows; r++)
                    {
                        int cell = r * cols + c;
                        double hsh = noise[cell];
                        int amp = hsh < 0.15 ? 0 : (hsh < 0.78 ? 1 : 2);
                        animAmp[cell] = (byte)amp;
                        if (amp > 0)
                        {
                            double ph = hsh * 41.0 + c * 0.13 + r * 0.17;
                            animPh1[cell] = (float)ph;
                            animSp1[cell] = (float)(1.6 + hsh * 1.5);
                            animPh2[cell] = (float)(ph * 1.7);
                            animSp2[cell] = (float)(3.0 + hsh * 1.1);
                        }
                    }
                }
                photoCellColor = cellColor;
                photoCellDst = cellDst;
                photoCellList = cellList;
                photoCellCount = activeCount;
                photoCellIdx = cellIdx;
                photoCellLvl = cellLvl;
                photoAnimAmp = animAmp;
                photoAnimPh1 = animPh1; photoAnimSp1 = animSp1; photoAnimPh2 = animPh2; photoAnimSp2 = animSp2;
                photoPixelColors = pixelColors;
                photoNeedsCompose = true;
                ComposePhotoFrame(0.0, false);
                photoNeedsCompose = false;
                needsRender = true;
            }
        }

        bool TryReadGifFrames(Image img, out int frameCount, out double[] delays)
        {
            frameCount = 1;
            delays = null;
            try
            {
                Guid timeGuid = FrameDimension.Time.Guid;
                bool hasTime = false;
                Guid[] dims = img.FrameDimensionsList;
                if (dims != null)
                {
                    for (int i = 0; i < dims.Length; i++) if (dims[i] == timeGuid) { hasTime = true; break; }
                }
                if (!hasTime) return false;
                int n = img.GetFrameCount(FrameDimension.Time);
                if (n <= 1) return false;
                double[] d = new double[n];
                for (int i = 0; i < n; i++) d[i] = 0.1;
                try
                {
                    PropertyItem pi = img.GetPropertyItem(0x5100);
                    if (pi != null && pi.Value != null)
                    {
                        int m = Math.Min(n, pi.Value.Length / 4);
                        for (int i = 0; i < m; i++)
                        {
                            int v = BitConverter.ToInt32(pi.Value, i * 4);
                            double sec = v <= 0 ? 0.1 : v / 100.0;
                            if (sec < 0.02) sec = 0.02; else if (sec > 8.0) sec = 8.0;
                            d[i] = sec;
                        }
                    }
                }
                catch { }
                frameCount = n;
                delays = d;
                return true;
            }
            catch { frameCount = 1; delays = null; return false; }
        }

        int[] SamplePhotoFrame(Image img, RectangleF srcRect)
        {
            int cellCount = cols * rows;
            int[] raw = new int[cellCount];
            using (Bitmap small = new Bitmap(cols, rows, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(small))
                {
                    g.Clear(Color.Black);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetWrapMode(WrapMode.TileFlipXY);
                        g.DrawImage(img, new Rectangle(0, 0, cols, rows), srcRect.X, srcRect.Y, srcRect.Width, srcRect.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                BitmapData sbd = small.LockBits(new Rectangle(0, 0, cols, rows), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                int[] rowPx = new int[cols];
                for (int r = 0; r < rows; r++)
                {
                    Marshal.Copy(IntPtr.Add(sbd.Scan0, r * sbd.Stride), rowPx, 0, cols);
                    for (int c = 0; c < cols; c++) raw[r * cols + c] = rowPx[c] & 0x00FFFFFF;
                }
                small.UnlockBits(sbd);
            }
            int[] detail = new int[cellCount];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int idx = r * cols + c;
                    int center = raw[idx];
                    int cr = (center >> 16) & 255, cg = (center >> 8) & 255, cb = center & 255;
                    double sr = 0, sg = 0, sb = 0, sw = 0;
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        int rn = r + dr; if (rn < 0) rn = 0; else if (rn >= rows) rn = rows - 1;
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            int cn = c + dc; if (cn < 0) cn = 0; else if (cn >= cols) cn = cols - 1;
                            int sv = raw[rn * cols + cn];
                            int nR = (sv >> 16) & 255, nG = (sv >> 8) & 255, nB = sv & 255;
                            double w;
                            if (dr == 0 && dc == 0) w = 8.0;
                            else
                            {
                                int diff = Math.Abs(nR - cr) + Math.Abs(nG - cg) + Math.Abs(nB - cb);
                                w = Math.Max(0.05, 1.0 - diff / 160.0);
                            }
                            sr += nR * w; sg += nG * w; sb += nB * w; sw += w;
                        }
                    }
                    int smR = (int)Math.Round(sr / sw), smG = (int)Math.Round(sg / sw), smB = (int)Math.Round(sb / sw);
                    int fr = ClampI((int)Math.Round(smR + (cr - smR) * 0.45), 0, 255);
                    int fg = ClampI((int)Math.Round(smG + (cg - smG) * 0.45), 0, 255);
                    int fb = ClampI((int)Math.Round(smB + (cb - smB) * 0.45), 0, 255);
                    detail[idx] = (fr << 16) | (fg << 8) | fb;
                }
            }
            return detail;
        }

        PhotoFrameData BuildAnimationFrameData(int[] rgb, bool pixelColors, Theme th, double lo, double range, double bright)
        {
            int cellCount = cols * rows;
            int[] cellColor = pixelColors ? new int[cellCount] : null;
            byte[] cellIdx = new byte[cellCount];
            byte[] cellLvl = new byte[cellCount];
            int[] cellList = new int[cellCount];
            int activeCount = 0;
            for (int i = 0; i < cellCount; i++)
            {
                double b;
                int packedColor = 0;
                int sv = rgb[i];
                int cr = (sv >> 16) & 255, cg = (sv >> 8) & 255, cb = sv & 255;
                if (pixelColors)
                {
                    int mx = Math.Max(cr, Math.Max(cg, cb));
                    if (mx <= 5) continue;
                    double t = Clamp((mx / 255.0 - photoMxLo) / photoMxRange, 0, 1);
                    double tv = Math.Pow(t, 0.72);
                    b = (0.05 + 0.95 * tv) * bright;
                    if (b < 0.04) continue;
                    if (b > 1) b = 1;
                    Color cc = PhotoPixelColor(cr, cg, cb);
                    if (cc.R == 0 && cc.G == 0 && cc.B == 0) continue;
                    packedColor = (cc.R << 16) | (cc.G << 8) | cc.B;
                }
                else
                {
                    double lv = (0.2126 * cr + 0.7152 * cg + 0.0722 * cb) / 255.0;
                    double t = Clamp((lv - lo) / range, 0, 1);
                    t = Math.Pow(t, 0.90);
                    double ink = th.LightBg ? 1.0 - t : t;
                    b = ink * bright;
                    if (b < 0.055) continue;
                    if (b > 1) b = 1;
                }
                int idx = 1 + (int)(b * (RAMP_LEN - 2));
                if (idx < 1) idx = 1; else if (idx >= RAMP_LEN) idx = RAMP_LEN - 1;
                int lvl = (int)(b * LEVELS);
                if (lvl >= LEVELS) lvl = LEVELS - 1;
                cellIdx[i] = (byte)idx;
                cellLvl[i] = (byte)lvl;
                if (pixelColors) cellColor[i] = packedColor;
                cellList[activeCount++] = i;
            }
            PhotoFrameData fd = new PhotoFrameData();
            fd.Idx = cellIdx;
            fd.Lvl = cellLvl;
            fd.Color = cellColor;
            fd.List = cellList;
            fd.Count = activeCount;
            fd.Delay = 0.1;
            return fd;
        }

        void BuildAnimatedPhotoCache(Image img, int frameCount, double[] frameDelays, RectangleF srcRect)
        {
            int totalCells = Math.Max(1, cols * rows);
            long perFrameBytes = Math.Max(64L, (long)totalCells * 10L);
            int memCap = (int)Math.Max(1L, GifFrameMemoryBudget / perFrameBytes);
            int workCap = (int)Math.Max(1L, GifWorkBudget / (long)totalCells);
            int take = Math.Min(MaxGifFrames, Math.Min(memCap, workCap));
            if (take < 1) take = 1;
            if (take > frameCount) take = frameCount;
            int[] srcIndex = new int[take];
            double[] outDelays = new double[take];
            for (int i = 0; i < take; i++)
            {
                int s = (int)((long)i * frameCount / take);
                int next = (i == take - 1) ? frameCount : (int)((long)(i + 1) * frameCount / take);
                if (next <= s) next = s + 1;
                srcIndex[i] = s;
                double d = 0;
                for (int k = s; k < next && k < frameCount; k++) d += frameDelays[k];
                outDelays[i] = d < 0.02 ? 0.02 : d;
            }
            if (take > 0) srcIndex[0] = 0;

            List<int[]> sampled = new List<int[]>(take);
            PhotoFrameStats stats = new PhotoFrameStats();
            for (int i = 0; i < take; i++)
            {
                img.SelectActiveFrame(FrameDimension.Time, srcIndex[i]);
                int[] frameRgb = SamplePhotoFrame(img, srcRect);
                sampled.Add(frameRgb);
                stats.Add(frameRgb);
            }

            int total = Math.Max(1, stats.SampleN);
            int loIdx = 0, hiIdx = 255, acc = 0;
            for (int i = 0; i < 256; i++) { acc += stats.LumHist[i]; if (acc >= total / 100) { loIdx = i; break; } }
            acc = 0;
            for (int i = 255; i >= 0; i--) { acc += stats.LumHist[i]; if (acc >= total / 100) { hiIdx = i; break; } }
            if (hiIdx - loIdx < 12) { loIdx = 0; hiIdx = 255; }
            double lo = Math.Max(0.0, loIdx / 255.0 - 0.02);
            double hi = Math.Min(1.0, hiIdx / 255.0 + 0.02);
            double range = Math.Max(0.05, hi - lo);
            int hiMx = 255, loMx = 0, mxAcc = 0;
            for (int i = 0; i < 256; i++) { mxAcc += stats.MxHist[i]; if (mxAcc >= total / 100) { loMx = i; break; } }
            mxAcc = 0;
            for (int i = 255; i >= 0; i--) { mxAcc += stats.MxHist[i]; if (mxAcc >= total / 100) { hiMx = i; break; } }
            if (hiMx - loMx < 16) { loMx = 0; hiMx = 255; }
            photoMxLo = Math.Max(0.0, loMx / 255.0 - 0.01);
            photoMxRange = Math.Max(0.08, (hiMx - loMx) / 255.0 + 0.02);

            int best = -1; double bestW = 0;
            for (int i = 0; i < 24; i++) if (stats.HueW[i] > bestW) { bestW = stats.HueW[i]; best = i; }
            int nSamples = Math.Max(1, stats.SampleN);
            double avgR = stats.SumR / nSamples, avgG = stats.SumG / nSamples, avgB = stats.SumB / nSamples;
            Color autoAccent;
            if (best >= 0 && bestW > nSamples * 0.0008)
                autoAccent = VividColor(stats.HueR[best] / bestW, stats.HueG[best] / bestW, stats.HueB[best] / bestW, 225.0, 1.55);
            else
            {
                double mxa = Math.Max(avgR, Math.Max(avgG, avgB)); if (mxa < 1) mxa = 1;
                double ka = 200.0 / mxa;
                autoAccent = Color.FromArgb(ClampI((int)Math.Round(avgR * ka), 0, 255), ClampI((int)Math.Round(avgG * ka), 0, 255), ClampI((int)Math.Round(avgB * ka), 0, 255));
            }
            Color autoLight;
            if (stats.BrightN > 10)
            {
                double br = stats.BrightR / stats.BrightN, bg = stats.BrightG / stats.BrightN, bb2 = stats.BrightB / stats.BrightN;
                double mxb = Math.Max(br, Math.Max(bg, bb2)); if (mxb < 1) mxb = 1;
                double kb = 235.0 / mxb;
                Color brightAvg = Color.FromArgb(ClampI((int)Math.Round(br * kb), 0, 255), ClampI((int)Math.Round(bg * kb), 0, 255), ClampI((int)Math.Round(bb2 * kb), 0, 255));
                autoLight = MixColor(brightAvg, Color.White, 0.30);
            }
            else autoLight = MixColor(autoAccent, Color.White, 0.72);
            Color autoDark;
            if (stats.DarkN > 10)
            {
                double dr2 = stats.DarkR / stats.DarkN, dg2 = stats.DarkG / stats.DarkN, db2 = stats.DarkB / stats.DarkN;
                double mxd = Math.Max(dr2, Math.Max(dg2, db2)); if (mxd < 1) mxd = 1;
                double kd = 22.0 / mxd;
                Color darkAvg = Color.FromArgb(ClampI((int)Math.Round(dr2 * kd), 0, 255), ClampI((int)Math.Round(dg2 * kd), 0, 255), ClampI((int)Math.Round(db2 * kd), 0, 255));
                autoDark = MixColor(darkAvg, autoAccent, 0.10);
            }
            else autoDark = MixColor(autoAccent, Color.Black, 0.86);
            State.PhotoAutoAccentArgb = autoAccent.ToArgb();
            photoAutoAccent = autoAccent;
            photoAutoLight = autoLight;
            photoAutoDark = autoDark;
            photoActive = true;
            photoCustomValid = false;
            EnsurePhotoCustomTheme();
            Theme th = Current;
            bool pixelColors = State.PhotoCustomColor && State.PhotoCustomArgb == 0;
            double bright = 0.70 + 0.30 * State.PhotoBrightness;
            PhotoFrameData[] frames = new PhotoFrameData[take];
            for (int i = 0; i < take; i++)
            {
                frames[i] = BuildAnimationFrameData(sampled[i], pixelColors, th, lo, range, bright);
                frames[i].Delay = outDelays[i] > 0 ? outDelays[i] : 0.1;
            }
            sampled.Clear();
            sampled = null;

            int cellCount = cols * rows;
            byte[] animAmp = new byte[cellCount];
            float[] animPh1 = new float[cellCount], animSp1 = new float[cellCount], animPh2 = new float[cellCount], animSp2 = new float[cellCount];
            for (int c = 0; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    int cell = r * cols + c;
                    double hsh = noise[cell];
                    int amp = hsh < 0.15 ? 0 : (hsh < 0.78 ? 1 : 2);
                    animAmp[cell] = (byte)amp;
                    if (amp > 0)
                    {
                        double ph = hsh * 41.0 + c * 0.13 + r * 0.17;
                        animPh1[cell] = (float)ph;
                        animSp1[cell] = (float)(1.6 + hsh * 1.5);
                        animPh2[cell] = (float)(ph * 1.7);
                        animSp2[cell] = (float)(3.0 + hsh * 1.1);
                    }
                }
            }
            photoFrames = frames;
            photoIsGif = frames.Length > 1;
            photoFrameIndex = 0;
            photoFrameElapsed = 0;
            photoCellDst = cellDst;
            photoAnimAmp = animAmp;
            photoAnimPh1 = animPh1; photoAnimSp1 = animSp1; photoAnimPh2 = animPh2; photoAnimSp2 = animSp2;
            photoPixelColors = pixelColors;
            ApplyPhotoFrame(0);
            photoNeedsCompose = true;
            ComposePhotoFrame(0.0, false);
            photoNeedsCompose = false;
            needsRender = true;
        }

        void ApplyPhotoFrame(int index)
        {
            if (photoFrames == null || index < 0 || index >= photoFrames.Length) return;
            PhotoFrameData f = photoFrames[index];
            photoCellIdx = f.Idx;
            photoCellLvl = f.Lvl;
            photoCellColor = f.Color;
            photoCellList = f.List;
            photoCellCount = f.Count;
            photoCellDst = cellDst;
        }

        void StepGifFrames(double dt)
        {
            if (!photoIsGif || photoFrames == null || photoFrames.Length < 2) return;
            photoFrameElapsed += dt;
            bool changed = false;
            int guard = 0;
            int n = photoFrames.Length;
            while (guard++ < n * 2 + 4)
            {
                double d = photoFrames[photoFrameIndex].Delay;
                if (d < 0.02) d = 0.02;
                if (photoFrameElapsed < d) break;
                photoFrameElapsed -= d;
                photoFrameIndex++;
                if (photoFrameIndex >= n) photoFrameIndex = 0;
                changed = true;
            }
            if (changed) ApplyPhotoFrame(photoFrameIndex);
        }

        void ComposePhotoFrame(double tAnim, bool animated)
        {
            if (photoCellIdx == null || photoCellList == null) return;
            if (photoCellIdx.Length != cols * rows || W < 32 || H < 32) return;
            if (photoBuf == null || photoBuf.Length != W * H) photoBuf = new int[W * H];
            if (bgBuf != null) Array.Copy(bgBuf, photoBuf, W * H);
            else for (int i = 0; i < photoBuf.Length; i++) photoBuf[i] = unchecked((int)0xFF000000);
            int maxIdx = RAMP_LEN - 1;
            bool pixelMode = photoPixelColors && photoCellColor != null && photoCellDst != null && photoCellList != null;
            bool anim = animated && photoAnimAmp != null && photoAnimPh1 != null;
            int[] fb = photoBuf;
            int[] dsts = photoCellDst;
            int[] list = photoCellList;
            byte[] idxs = photoCellIdx;
            byte[] lvls = photoCellLvl;
            int[] colors = photoCellColor;
            byte[] amps = photoAnimAmp;
            float[] ph1 = photoAnimPh1, sp1 = photoAnimSp1, ph2 = photoAnimPh2, sp2 = photoAnimSp2;
            int n = photoCellCount;
            for (int k = 0; k < n; k++)
            {
                int cell = list[k];
                int idx = idxs[cell];
                if (anim)
                {
                    int amp = amps[cell];
                    if (amp > 0)
                    {
                        double wave1 = FastSin(tAnim * sp1[cell] + ph1[cell]);
                        double wave2 = FastSin(tAnim * sp2[cell] + ph2[cell]);
                        int wob = (int)Math.Round((wave1 + 0.55 * wave2) * amp * 0.62);
                        idx += wob;
                        if (idx < 1) idx = 1; else if (idx > maxIdx) idx = maxIdx;
                    }
                }
                int lvl = lvls[cell];
                int dst = dsts[cell];
                if (pixelMode) CompositeGlyphColoredAt(fb, dst, idx, lvl, colors[cell]);
                else CompositeGlyphAt(fb, dst, idx, lvl);
            }
        }

        void RenderFrame()
        {
            if (bgBuf == null || atlasPix == null || W < 32 || H < 32) return;
            int[] src;
            if (photoActive && photoBuf != null && photoCellIdx != null)
            {
                bool animated = State.PhotoAnimate && !State.Paused;
                if (animated)
                {
                    ComposePhotoFrame(clock, !photoIsGif);
                    photoNeedsCompose = false;
                }
                else if (photoNeedsCompose)
                {
                    ComposePhotoFrame(0.0, false);
                    photoNeedsCompose = false;
                }
                src = photoBuf;
            }
            else
            {
                if (frameBuf == null || frameBuf.Length != W * H) frameBuf = new int[W * H];
                RenderEyeFrame();
                src = frameBuf;
            }
            currentFrame = src;
            if (wallpaperMode && !compatPresent && directPresent) EnsurePresentSource(src);
            else if (!wallpaperMode && frameBmp != null) BlitFrame(src);
        }

        void BlitFrame(int[] src)
        {
            if (frameBmp == null || src == null) return;
            BitmapData bd = frameBmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
            if (bd.Stride == W * 4) Marshal.Copy(src, 0, bd.Scan0, W * H);
            else for (int y = 0; y < H; y++) Marshal.Copy(src, y * W, IntPtr.Add(bd.Scan0, y * bd.Stride), W);
            frameBmp.UnlockBits(bd);
        }

        void EnsurePresentSource(int[] src)
        {
            if (presentBuf == src && presentPin.IsAllocated) return;
            if (presentPin.IsAllocated) presentPin.Free();
            presentBuf = src;
            if (src == null) { presentPtr = IntPtr.Zero; return; }
            presentPin = GCHandle.Alloc(src, GCHandleType.Pinned);
            presentPtr = presentPin.AddrOfPinnedObject();
        }

        void ReleaseWallDc()
        {
            if (wallGfx != null) { try { wallGfx.Dispose(); } catch { } wallGfx = null; }
            if (wallDc != IntPtr.Zero) { try { Native.ReleaseDC(wallHwnd, wallDc); } catch { } wallDc = IntPtr.Zero; }
            wallHwnd = IntPtr.Zero;
            if (presentPin.IsAllocated) presentPin.Free();
            presentBuf = null; presentPtr = IntPtr.Zero;
        }

        void EnsureWallDc()
        {
            if (!wallpaperMode || W < 32 || H < 32) return;
            if (wallDc != IntPtr.Zero && wallHwnd == Handle && wallGfx != null) return;
            ReleaseWallDc();
            if (!IsHandleCreated || Handle == IntPtr.Zero) return;
            wallHwnd = Handle;
            wallDc = Native.GetDC(wallHwnd);
            if (wallDc == IntPtr.Zero) return;
            wallGfx = Graphics.FromHdc(wallDc);
            wallGfx.TextRenderingHint = TextRenderingHint.AntiAlias;
            wallGfx.SmoothingMode = SmoothingMode.AntiAlias;
            presentBmi = new Native.BITMAPINFO();
            presentBmi.biSize = Marshal.SizeOf(typeof(Native.BITMAPINFO));
            presentBmi.biWidth = W;
            presentBmi.biHeight = -H;
            presentBmi.biPlanes = 1;
            presentBmi.biBitCount = 32;
            presentBmi.biCompression = 0;
        }

        void DrawOverlays(Graphics g)
        {
            if (g == null) return;
            Theme th = Current;
            if (!(photoActive && photoBuf != null))
            {
                if (th.Matrix) DrawMatrix(g);
                if (th.Hearts) DrawHearts(g);
                if (th.Embers) DrawEmbers(g);
                DrawBurst(g);
                EnsureHudCache();
                if (hudCache != null) g.DrawImageUnscaled(hudCache, 0, 0);
                DrawStatus(g);
            }
            if (panelOpen) DrawSetup(g);
        }

        void FallbackPresent()
        {
            if (currentFrame == null) return;
            if (frameBmp == null) frameBmp = new Bitmap(W, H, PixelFormat.Format32bppRgb);
            BlitFrame(currentFrame);
            Invalidate();
        }

        void PresentCurrent()
        {
            if (!wallpaperMode) { Invalidate(); return; }
            if (currentFrame == null || W < 32 || H < 32) return;
            if (compatPresent)
            {
                if (frameBmp == null) frameBmp = new Bitmap(W, H, PixelFormat.Format32bppRgb);
                BlitFrame(currentFrame);
                Invalidate();
                return;
            }
            if (!directPresent) { FallbackPresent(); return; }
            EnsureWallDc();
            if (wallDc == IntPtr.Zero || wallGfx == null) { FallbackPresent(); return; }
            EnsurePresentSource(currentFrame);
            if (presentPtr == IntPtr.Zero) { FallbackPresent(); return; }
            presentBmi.biWidth = W;
            presentBmi.biHeight = -H;
            int drawn = Native.SetDIBitsToDevice(wallDc, 0, 0, W, H, 0, 0, 0, H, presentPtr, ref presentBmi, 0);
            if (drawn <= 0)
            {
                directPresent = false;
                ReleaseWallDc();
                try { DoubleBuffered = true; SetStyle(ControlStyles.OptimizedDoubleBuffer, true); } catch { }
                FallbackPresent();
                return;
            }
            DrawOverlays(wallGfx);
        }

        void RestoreEyeRegion()
        {
            if (frameBuf == null || bgBuf == null || prevRowMinC == null) return;
            if (prevRowR1 < prevRowR0) return;
            for (int r = prevRowR0; r <= prevRowR1; r++)
            {
                int minC = prevRowMinC[r], maxC = prevRowMaxC[r];
                if (maxC < minC) continue;
                int x0 = offX + minC * cellW;
                int x1 = offX + (maxC + 1) * cellW;
                int y0 = offY + r * cellH;
                if (x0 < 0) x0 = 0; if (x1 > W) x1 = W;
                if (y0 < 0) y0 = 0;
                int y1 = Math.Min(H, y0 + cellH);
                int len = x1 - x0;
                if (len <= 0) continue;
                for (int y = y0; y < y1; y++)
                {
                    int p = y * W + x0;
                    Array.Copy(bgBuf, p, frameBuf, p, len);
                }
            }
        }

        void RestoreStarCells()
        {
            if (frameBuf == null || bgBuf == null || cellDst == null) return;
            int w = cellW, h = cellH;
            for (int i = 0; i < stars.Length; i++)
            {
                Star s = stars[i];
                if (s.Col < 0 || s.Col >= cols || s.Row < 0 || s.Row >= rows) continue;
                int dst = cellDst[s.Row * cols + s.Col];
                for (int yy = 0; yy < h; yy++)
                {
                    int p = dst + yy * W;
                    Array.Copy(bgBuf, p, frameBuf, p, w);
                }
            }
        }

        void RenderEyeFrame()
        {
            if (frameBuf == null || bgBuf == null) return;
            if (!fullFrameValid)
            {
                Array.Copy(bgBuf, frameBuf, W * H);
                fullFrameValid = true;
                prevRowR0 = 1; prevRowR1 = 0;
                prevStarsDrawn = false;
            }
            else
            {
                RestoreEyeRegion();
                if (prevStarsDrawn) RestoreStarCells();
            }
            if (State.Particles && stars.Length > 0) DrawStarsBuffer();
            DrawEyeBuffer();
            int[] tmin = prevRowMinC, tmax = prevRowMaxC;
            prevRowMinC = curRowMinC; prevRowMaxC = curRowMaxC;
            curRowMinC = tmin; curRowMaxC = tmax;
            prevRowR0 = eyeR0; prevRowR1 = eyeR1;
            prevStarsDrawn = State.Particles && stars.Length > 0;
        }

        void DrawStarsBuffer()
        {
            for (int i = 0; i < stars.Length; i++)
            {
                Star s = stars[i];
                double tw = 0.5 + 0.5 * FastSin(clock * s.Sp + s.Ph);
                double a = s.Base * (0.3 + 0.7 * tw);
                if (a < 0.1) continue;
                int lvl = (int)Math.Floor(Clamp(a, 0, 1) * (s.Bright ? 9.0 : 4.5));
                if (lvl < 1) continue;
                if (lvl >= LEVELS) lvl = LEVELS - 1;
                CompositeGlyphAt(frameBuf, cellDst[s.Row * cols + s.Col], s.CharIdx, lvl);
            }
        }

        static double Band(double v, double center, double width)
        {
            double d = 1 - Math.Abs(v - center) / width;
            return d > 0 ? d : 0;
        }

        double RingValue(double rad, double angBase, double qx, double qy, double rot, int style)
        {
            double ang = angBase + rot;
            double v = 0;
            if (style == 1)
            {
                v = Math.Max(v, Band(rad, 1.255, 0.007) * 0.85);
                v = Math.Max(v, Band(rad, 1.145, 0.006) * 0.6);
                if (rad > 1.15 && rad < 1.215)
                {
                    double seg = Math.PI / 36; double a = ang % seg; if (a < 0) a += seg;
                    if (a < 0.045) v = Math.Max(v, 0.55);
                    double seg2 = Math.PI / 6; double a2 = ang % seg2; if (a2 < 0) a2 += seg2;
                    if ((a2 < 0.05 || a2 > seg2 - 0.05) && rad > 1.15 && rad < 1.24) v = Math.Max(v, 0.75);
                }
            }
            else if (style == 3)
            {
                double dash = FastSin(ang * 8.0) > -0.15 ? 1.0 : 0.0;
                v = Math.Max(v, Band(rad, 1.24, 0.009) * 0.9 * dash);
                double dash2 = FastSin(ang * 8.0 + 2.4) > 0.1 ? 1.0 : 0.0;
                v = Math.Max(v, Band(rad, 1.155, 0.006) * 0.6 * dash2);
                double seg = Math.PI / 4; double a = ang % seg; if (a < 0) a += seg;
                double da = Math.Min(a, seg - a);
                double node = Band(rad, 1.197, 0.03) * Math.Max(0, 1 - da / 0.24);
                v = Math.Max(v, node * 0.85);
            }
            else if (style == 4)
            {
                double sq = Math.Max(Math.Abs(qx), Math.Abs(qy));
                double brk = FastSin(ang * 10.0 + 0.6) > -0.35 ? 1.0 : 0.0;
                v = Math.Max(v, Band(sq, 1.235, 0.009) * 0.9 * brk);
                v = Math.Max(v, Band(sq, 1.125, 0.006) * 0.55);
                if (sq > 1.135 && sq < 1.205)
                {
                    double seg = Math.PI / 16; double a = ang % seg; if (a < 0) a += seg;
                    if (a < 0.08) v = Math.Max(v, 0.6);
                }
            }
            else if (style == 5)
            {
                v = Math.Max(v, Band(rad, 1.23, 0.008) * 0.85);
                v = Math.Max(v, Band(rad, 1.14, 0.006) * 0.55);
                double per = Math.PI / 4;
                double a = ang % per; if (a < 0) a += per;
                double da = Math.Abs(a - per * 0.5);
                if (da < 0.35 && rad > 1.24 && rad < 1.325)
                {
                    double tt = (rad - 1.24) / 0.085;
                    double spike = (1 - da / 0.35) * (1 - tt);
                    if (spike > 0) v = Math.Max(v, spike * 0.95);
                }
            }
            else if (style == 6)
            {
                double dot1 = FastSin(ang * 30.0 + rot * 2) > -0.25 ? 1.0 : 0.0;
                v = Math.Max(v, Band(rad, 1.24, 0.008) * 0.9 * dot1);
                double c2 = 0.5, s2 = 0.866;
                double rx = qx * c2 - qy * s2, ry = qx * s2 + qy * c2;
                double d2 = Math.Sqrt(rx * rx + (ry * 2.4) * (ry * 2.4));
                double a2 = Math.Atan2(ry * 2.4, rx);
                double dot2 = FastSin(a2 * 26.0 - rot * 2) > -0.2 ? 1.0 : 0.0;
                v = Math.Max(v, Band(d2, 1.22, 0.008) * 0.75 * dot2);
            }
            else if (style == 7)
            {
                v = Math.Max(v, Band(rad, 1.24, 0.006) * 0.8);
                v = Math.Max(v, Band(rad, 1.10, 0.004) * 0.45);
                double k = Math.PI / 2; double a = ang % k; if (a < 0) a += k;
                if (a < 0.07 && rad > 1.10 && rad < 1.30) v = Math.Max(v, 0.75);
            }
            else
            {
                v = Math.Max(v, Band(rad, 1.245, 0.010) * 0.9);
                v = Math.Max(v, Band(rad, 1.135, 0.007) * 0.5);
                if (rad > 1.145 && rad < 1.235)
                {
                    double seg = Math.PI / 24; double a = ang % seg; if (a < 0) a += seg;
                    if (a < 0.05) v = Math.Max(v, 0.5);
                    double seg2 = Math.PI / 4; double a2 = ang % seg2; if (a2 < 0) a2 += seg2;
                    if ((a2 < 0.06 || a2 > seg2 - 0.06) && rad > 1.145 && rad < 1.24) v = Math.Max(v, 0.75);
                }
            }
            return v;
        }

        void EnsureEyeGeometryCache(Theme th)
        {
            double tilt = State.TiltDeg * Math.PI / 180.0;
            if (eyeGeomValid && eyeGeomTilt == tilt && eyeGeomRing == th.Ring) return;
            double cx = eye.Cx, cy = eye.Cy, R = eye.R;
            double cosT = Math.Cos(tilt), sinT = Math.Sin(tilt);
            double extX = th.Ring ? 1.34 : 1.10;
            double extY = th.Ring ? 0.99 : 0.68;
            int c0 = Math.Max(0, (int)Math.Floor((cx - extX * R - offX) / cellW));
            int c1 = Math.Min(cols - 1, (int)Math.Ceiling((cx + extX * R - offX) / cellW));
            int r0 = Math.Max(0, (int)Math.Floor((cy - extY * R - offY) / cellH));
            int r1 = Math.Min(rows - 1, (int)Math.Ceiling((cy + extY * R - offY) / cellH));
            eyeC0 = c0; eyeC1 = c1; eyeR0 = r0; eyeR1 = r1;
            int cellCount = cols * rows;
            if (eyeGX == null || eyeGX.Length != cellCount)
            {
                eyeGX = new float[cellCount]; eyeGY = new float[cellCount];
                eyeGUp = new float[cellCount]; eyeGLo = new float[cellCount];
                eyeGRingRad = new float[cellCount]; eyeGRingAng = new float[cellCount];
                eyeSclBase = new float[cellCount]; eyeGZ = new float[cellCount]; eyeGShadeX = new float[cellCount];
            }
            float[] gx = eyeGX, gy = eyeGY, gup = eyeGUp, glo = eyeGLo, rrad = eyeGRingRad, rang = eyeGRingAng, scl = eyeSclBase, gz = eyeGZ, gshx = eyeGShadeX;
            for (int c = c0; c <= c1; c++)
            {
                double u = (offX + (c + 0.5) * cellW - cx) / R;
                for (int r = r0; r <= r1; r++)
                {
                    double v = (offY + (r + 0.5) * cellH - cy) / R;
                    double x = u * cosT - v * sinT;
                    double y = u * sinT + v * cosT;
                    double ax = Math.Abs(x);
                    double upT = 0, loT = 0;
                    if (ax < 1)
                    {
                        double e = 1 - ax * ax; if (e < 0) e = 0;
                        double tri = 1 - ax;
                        upT = Math.Pow(e, 0.42) * 0.78 + tri * 0.22;
                        loT = Math.Pow(e, 0.46) * 0.80 + tri * 0.20;
                    }
                    int cell = r * cols + c;
                    gx[cell] = (float)x;
                    gy[cell] = (float)y;
                    gup[cell] = (float)upT;
                    glo[cell] = (float)loT;
                    double hash = noise[cell];
                    double rr = x * x + y * y;
                    double z = rr < 1 ? Math.Sqrt(1 - rr) : 0;
                    double sb = 0.82 + 0.16 * z + (hash - 0.5) * 0.05;
                    sb -= 0.28 * Smooth((Math.Sqrt(rr) - 0.42) / 0.58);
                    sb -= 0.32 * Smooth((ax - 0.45) / 0.55);
                    double corner = Smooth((ax - 0.58) / 0.42);
                    double vein = FastSin(y * 22.0 + FastSin(x * 9.0 + hash * 0.6) * 2.0 + ax * 10.0);
                    sb -= 0.07 * corner * Math.Max(0.0, vein);
                    sb += (hash - 0.5) * 0.025 * z;
                    scl[cell] = (float)sb;
                    gz[cell] = (float)z;
                    gshx[cell] = (float)(0.15 * Smooth((x + 0.2) / 1.2));
                    double qy = v * 1.38;
                    double rad = Math.Sqrt(u * u + qy * qy);
                    if (rad >= 1.07 && rad <= 1.33)
                    {
                        rrad[cell] = (float)rad;
                        rang[cell] = (float)Math.Atan2(qy, u);
                    }
                    else
                    {
                        rrad[cell] = 0f;
                        rang[cell] = 0f;
                    }
                }
            }
            eyeGeomTilt = tilt;
            eyeGeomRing = th.Ring;
            eyeGeomValid = true;
        }

        void DrawEyeBuffer()
        {
            Theme th = Current;
            double cx = eye.Cx, cy = eye.Cy, R = eye.R;
            double gx = Clamp(gazeX + FastSin(clock * 0.77) * 0.010 + FastSin(clock * 2.1) * 0.004, -1, 1);
            double gy = Clamp(gazeY + FastCos(clock * 0.63) * 0.008 + FastSin(clock * 1.9) * 0.003, -1, 1);
            double RI = 0.56 * State.IrisSize;
            double yaw = gx * 0.95 * State.GazeRange, pitch = gy * 0.55 * State.GazeRange;
            double maxAng = Math.Max(0.20, Math.PI * 0.5 - Math.Asin(Math.Min(0.97, RI)) - 0.05);
            double angNow = Math.Sqrt(yaw * yaw + pitch * pitch);
            if (angNow > maxAng) { double kk = maxAng / angNow; yaw *= kk; pitch *= kk; }
            double cyw = FastCos(yaw), syw = FastSin(yaw);
            double cpt = FastCos(pitch), spt = FastSin(pitch);
            double open = (1 - 0.965 * blinkAmount) * Smooth(wake);
            double wide = 1 + 0.15 * stare;
            double upAmp = 0.60 * wide * (1 + 0.12 * Math.Max(0, -gy)) * (1 - 0.08 * Math.Max(0, gy));
            double loAmp = 0.52 * wide * (1 + 0.10 * Math.Max(0, gy)) * (1 - 0.07 * Math.Max(0, -gy));
            double shift = 0.05 * gy;
            double RP = (0.15 * State.PupilSize + 0.018 * FastSin(clock * 1.6) + 0.05 * pulse) * (1 - 0.45 * stare);
            double ringAngle = clock * 0.05;
            double loScale = 0.45 + 0.55 * open;
            double invRI = 1.0 / RI;
            double rp2 = RP * RP, ri2 = RI * RI;
            double lim2 = (RI + 0.030) * (RI + 0.030);
            double rpSpec2 = rp2 * 0.49;
            double rpGlint2 = rp2 * 0.5625;

            EnsureEyeGeometryCache(th);
            int c0 = eyeC0, c1 = eyeC1, r0 = eyeR0, r1 = eyeR1;
            if (curRowMinC == null || curRowMinC.Length != rows) { curRowMinC = new int[rows]; curRowMaxC = new int[rows]; prevRowMinC = new int[rows]; prevRowMaxC = new int[rows]; prevRowR0 = 1; prevRowR1 = 0; }
            for (int rr = r0; rr <= r1; rr++) { curRowMinC[rr] = cols; curRowMaxC[rr] = -1; }
            float[] arrX = eyeGX, arrY = eyeGY, arrUp = eyeGUp, arrLo = eyeGLo, arrRad = eyeGRingRad, arrAng = eyeGRingAng, arrScl = eyeSclBase, arrZ = eyeGZ, arrShadeX = eyeGShadeX;

            for (int c = c0; c <= c1; c++)
            {
                double u = (offX + (c + 0.5) * cellW - cx) / R;
                for (int r = r0; r <= r1; r++)
                {
                    int cell = r * cols + c;
                    double hash = noise[cell];
                    double b = 0;
                    bool eyeInterior = false;
                    bool irisZone = false;

                    double x = arrX[cell];
                    double y = arrY[cell];
                    double ax = Math.Abs(x);

                    if (ax < 1.025 && Math.Abs(y) < 0.76)
                    {
                        double upT = arrUp[cell];
                        double loT = arrLo[cell];
                        double yLo = loAmp * loT * loScale + shift;
                        double yUp = loAmp * loT * loScale + (-upAmp * upT - loAmp * loT) * open + shift;
                        bool inside = y > yUp && y < yLo;
                        eyeInterior = inside;

                        if (inside)
                        {
                            double rr = x * x + y * y;
                            double z = arrZ[cell];
                            double x1 = x * cyw - z * syw;
                            double z1 = x * syw + z * cyw;
                            double iy = y * cpt - z1 * spt;
                            double ir2 = x1 * x1 + iy * iy;
                            irisZone = ir2 < ri2;
                            bool inIris = false;
                            double ir = 0, th2 = 0;
                            if (ir2 < rp2)
                            {
                                b = 0.028;
                            }
                            else if (ir2 < ri2)
                            {
                                inIris = true;
                                ir = Math.Sqrt(ir2);
                                double q = ir * invRI;
                                th2 = FastAtan2(iy, x1);
                                double f1 = FastSin(th2 * 26 + FastSin(th2 * 6 + q * 20) * 2.0 + q * 10);
                                double f2 = FastSin(th2 * 44 - q * 36);
                                double f3 = FastSin(th2 * 74 + q * 22 + FastSin(th2 * 9 + q * 12) * 1.6);
                                double f4 = FastSin(th2 * 112 - q * 48);
                                double comb = 0.42 * f1 + 0.30 * f2 + 0.18 * f3 + 0.10 * f4;
                                double dcol = q - 0.40;
                                double coll = dcol * dcol < 0.045 ? FastExpNeg(dcol * dcol / 0.006) * 0.24 : 0.0;
                                double cryptBand = Smooth((q - 0.24) / 0.10) * (1 - Smooth((q - 0.72) / 0.12));
                                double cryptBase = 0.5 + 0.5 * FastSin(th2 * 39 + FastSin(th2 * 7 + q * 30) * 2.2);
                                double crypts = cryptBase * cryptBase;
                                double limb = Smooth((q - 0.82) / 0.18);
                                double druff = q - 0.27;
                                double ruff = druff * druff < 0.0225 ? FastExpNeg(druff * druff / 0.003) : 0.0;
                                b = 0.54 + 0.22 * (1 - q) + 0.23 * (comb - 0.5) + coll - 0.38 * limb;
                                b -= 0.17 * cryptBand * crypts;
                                b -= 0.10 * Smooth((q - 0.50) / 0.50) * (0.5 + 0.5 * FastSin(th2 * 64 + 4 * FastSin(th2 * 3)));
                                b += 0.08 * ruff * (0.5 + 0.5 * FastSin(th2 * 30 + q * 40));
                                if (ir < RP + 0.018) b *= 0.40 + 0.60 * (ir - RP) / 0.018;
                                b += 0.04 * stare;
                            }
                            else
                            {
                                b = arrScl[cell];
                                if (ir2 < lim2)
                                {
                                    double irl = Math.Sqrt(ir2);
                                    b -= 0.36 * (1 - (irl - RI) / 0.030);
                                }
                            }
                            double hx = x1 + 0.12, hy = iy + 0.15;
                            double sp2 = hx * hx + hy * hy;
                            if (sp2 < 0.035)
                            {
                                double spec = FastExpNeg(sp2 / 0.0028) * 0.90;
                                b += spec * (ir2 > rpSpec2 ? 1 : 0.25);
                            }
                            double hx2 = x1 - 0.20, hy2 = iy - 0.24;
                            double gl2 = hx2 * hx2 + hy2 * hy2;
                            if (gl2 < 0.06)
                            {
                                double glint = FastExpNeg(gl2 / 0.006) * 0.34;
                                b += glint * (ir2 > rpGlint2 ? 0.85 : 0.12);
                            }
                            if (ir2 < ri2)
                            {
                                if (!inIris) ir = Math.Sqrt(ir2);
                                double dcr = ir - 0.70 * RI;
                                if (dcr * dcr < 0.03)
                                {
                                    double iang = inIris ? th2 : FastAtan2(iy, x1);
                                    double sa = FastSin(iang - 1.9);
                                    if (sa > 0) b += 0.10 * FastExpNeg(dcr * dcr / 0.004) * sa;
                                }
                            }
                            double du = y - yUp;
                            double dl = yLo - y;
                            double shade = 0;
                            if (du < 0.68) shade += 0.50 * FastExpNeg(du / 0.085);
                            if (dl < 0.40) shade += 0.20 * FastExpNeg(dl / 0.045);
                            if (shade > 0.74) shade = 0.74;
                            b *= 1 - shade;
                            if (du < 0.024 || dl < 0.024) b *= 0.55;
                            if (dl < 0.16) b += 0.11 * FastExpNeg(dl / 0.020) * (1 - 0.5 * stare);
                            b -= 0.12 * Smooth((du - 0.05) / 0.12) * (1 - Smooth((du - 0.15) / 0.18));
                            b -= arrShadeX[cell];
                            if (b > 1) b = 1;
                            if (b < 0.02) b = 0.02;
                        }
                        else if (ax < 1.006)
                        {
                            double dUp = yUp - y;
                            double dLo = y - yLo;
                            double d = Math.Min(dUp, dLo);
                            if (d >= 0 && d < 0.11)
                            {
                                double rim = 0.30 * Math.Pow(1 - Math.Min(1.0, d / 0.042), 1.7);
                                double soft = 0.16 * Math.Pow(1 - Math.Min(1.0, d / 0.11), 1.2);
                                b = Math.Max(rim, soft);
                            }
                            if (dUp > 0.095 && dUp < 0.185 && ax < 0.95)
                            {
                                double p1 = 1 - Math.Abs(dUp - 0.138) / 0.038;
                                if (p1 > 0) b = Math.Max(b, 0.07 + 0.09 * p1);
                                double p2 = 1 - Math.Abs(dUp - 0.112) / 0.012;
                                if (p2 > 0) b = Math.Max(b, 0.10 + 0.06 * p2);
                            }
                        }
                    }

                    if (th.Ring && b < 0.085)
                    {
                        float rrad = arrRad[cell];
                        if (rrad > 0f)
                        {
                            double v = (offY + (r + 0.5) * cellH - cy) / R;
                            double rv = RingValue(rrad, arrAng[cell], u, v * 1.38, ringAngle, th.RingStyle);
                            if (rv > 0.02) b = Math.Max(b, 0.085 + rv * 0.22);
                        }
                    }

                    if (th.LightBg && b > 0) b = 1.0 - b;
                    b *= State.Brightness;
                    if (b >= 0.045)
                    {
                        if (c < curRowMinC[r]) curRowMinC[r] = c;
                        if (c > curRowMaxC[r]) curRowMaxC[r] = c;
                        if (eyeInterior && !irisZone) EmitCellAnimated(cell, c, r, b, hash); else EmitCell(cell, b, hash);
                    }
                }
            }
        }

        RectangleF CenterRect(float px, float py, float size)
        {
            return new RectangleF(px - size * 0.5f, py - size * 0.5f, size, size);
        }

        void DrawHearts(Graphics g)
        {
            if (!State.Particles || hearts.Count == 0) return;
            Font f = GetFont("Segoe UI Symbol", (float)(cellH * 1.2), false);
            for (int i = 0; i < hearts.Count; i++)
            {
                Heart h = hearts[i];
                double a = h.Alpha * (0.5 + 0.35 * Math.Sin(clock * 1.1 + h.Ph2));
                if (a < 0.04) continue;
                int alpha = (int)Math.Max(0, Math.Min(216, a * 255));
                reuseBrush.Color = Color.FromArgb(alpha, h.Color);
                float px = (float)((h.U + Math.Sin(clock * 0.5 + h.Ph) * 0.018) * W);
                float py = (float)(h.V * H);
                g.DrawString("♥", f, reuseBrush, CenterRect(px, py, 90f), centerFmt);
            }
        }

        void DrawEmbers(Graphics g)
        {
            if (!State.Particles || embers.Count == 0) return;
            for (int i = 0; i < embers.Count; i++)
            {
                Ember e = embers[i];
                double tw = 0.5 + 0.5 * Math.Sin(clock * e.Fl + e.Ph);
                double a = e.Alpha * (0.2 + 0.8 * tw);
                if (a < 0.06) continue;
                int alpha = (int)Math.Max(0, Math.Min(255, a * 255));
                reuseBrush.Color = Color.FromArgb(alpha, e.Color);
                Font f = GetFont(MONO, (float)(cellH * e.Size), true);
                float px = (float)((e.U + Math.Sin(clock * 0.6 + e.Ph) * 0.012) * W);
                float py = (float)(e.V * H);
                g.DrawString(CHARS[e.CharIdx].ToString(), f, reuseBrush, CenterRect(px, py, 60f), centerFmt);
            }
        }

        void DrawMatrix(Graphics g)
        {
            if (mtx.Length == 0) return;
            Font f = GetFont(MONO, (float)(cellH * 0.95) + 1f, true);
            string digs = "0123456789";
            Theme th = Current;
            for (int i = 0; i < mtx.Length; i++)
            {
                MatrixDrop d = mtx[i];
                for (int k = 0; k < (int)d.Len; k++)
                {
                    float py = (float)(d.Y - k * cellH);
                    if (py < -cellH || py > H + cellH) continue;
                    int ci = (d.Col * 7 + k * 3 + (int)(clock * 7)) % 10;
                    int alpha = (int)(170 * (1 - k / d.Len) + 20);
                    reuseBrush.Color = Color.FromArgb(alpha, k == 0 ? th.Accent2 : th.Accent);
                    float px = offX + d.Col * cellW + cellW * 0.5f;
                    g.DrawString(digs[ci].ToString(), f, reuseBrush, CenterRect(px, py, 40f), centerFmt);
                }
            }
        }

        void DrawBurst(Graphics g)
        {
            if (burst.Count == 0) return;
            for (int i = 0; i < burst.Count; i++)
            {
                BurstP p = burst[i];
                double k = 1 - p.Life / p.Max;
                int alpha = (int)Math.Max(0, Math.Min(255, k * 1.2 * 255));
                reuseBrush.Color = Color.FromArgb(alpha, p.Color);
                Font f = GetFont(MONO, (float)(cellH * p.Size), true);
                g.DrawString(CHARS[p.CharIdx].ToString(), f, reuseBrush, CenterRect((float)p.X, (float)p.Y, 60f), centerFmt);
            }
        }

        float MeasureTracked(Graphics g, string s, Font f, float trackEm)
        {
            float tr = f.Size * trackEm;
            float w = 0;
            for (int i = 0; i < s.Length; i++)
                w += g.MeasureString(s[i].ToString(), f, new PointF(0, 0), typoFmt).Width + tr;
            return w;
        }

        void DrawTracked(Graphics g, string s, Font f, Brush br, float x, float y, float trackEm)
        {
            float tr = f.Size * trackEm;
            float cx = x;
            for (int i = 0; i < s.Length; i++)
            {
                string cs = s[i].ToString();
                g.DrawString(cs, f, br, cx, y, typoFmt);
                cx += g.MeasureString(cs, f, new PointF(0, 0), typoFmt).Width + tr;
            }
        }

        void EnsureHudCache()
        {
            string key = W + "x" + H + "|" + Current.Id + "|" + (State.ShowHud ? "1" : "0") + "|" + (State.English ? "en" : "ru");
            if (!hudDirty && key == hudKey) return;
            hudKey = key; hudDirty = false;
            if (hudCache != null) { hudCache.Dispose(); hudCache = null; }
            if (!State.ShowHud || W < 32 || H < 32) return;
            hudCache = new Bitmap(W, H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(hudCache))
            {
                g.Clear(Color.Transparent);
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Theme th = Current;
                Color accent = th.Accent;
                int softA = (int)(th.AccentSoftAlpha * 255);
                using (SolidBrush accentBr = new SolidBrush(accent))
                using (SolidBrush softBr = new SolidBrush(Color.FromArgb(softA, accent)))
                {
                    Font fCredit = GetFont(MONO, 13f, true);
                    float cw = MeasureTracked(g, th.LCredit, fCredit, 0.18f);
                    DrawTracked(g, th.LCredit, fCredit, softBr, W - 30f - cw, 22f, 0.18f);

                    float emCx = 30f + 14f, emCy = H - hudBottom - 14f;
                    if (th.HeartEmblem)
                    {
                        Font fh = GetFont("Segoe UI Symbol", 27f, false);
                        g.DrawString("♥", fh, accentBr, CenterRect(emCx, emCy, 60f), centerFmt);
                    }
                    else
                    {
                        GraphicsState gs = g.Save();
                        g.TranslateTransform(emCx, emCy);
                        g.RotateTransform(45f);
                        using (Pen p1 = new Pen(accent, 1.6f))
                        using (Pen p2 = new Pen(Color.FromArgb(softA, accent), 1.2f))
                        {
                            g.DrawRectangle(p1, -9.5f, -9.5f, 19f, 19f);
                            g.DrawEllipse(p2, -4.5f, -4.5f, 9f, 9f);
                        }
                        g.Restore(gs);
                    }

                    Font fBrand = GetFont(MONO, 15.5f, true);
                    Font fSub = GetFont(MONO, 10.5f, true);
                    float bx = 30f + 28f + 12f;
                    float y1 = H - hudBottom - 56f, y2 = y1 + 19f, y3 = y2 + 21f;
                    DrawTracked(g, th.LBrand1, fBrand, accentBr, bx, y1, 0.24f);
                    DrawTracked(g, th.LBrand2, fBrand, accentBr, bx, y2, 0.24f);
                    DrawTracked(g, th.LBrand3, fSub, softBr, bx, y3, 0.2f);

                    if (W >= 1120)
                    {
                        Font fHint = GetFont(MONO, 11.5f, true);
                        string[,] hints = new string[,] {
                            { "[ESC]", " SETUP" }, { "[ENTER]", " HUD" }, { "[SPACE]", " PAUSE" },
                            { "[T]", " THEME" }, { "[F]", " FULLSCREEN" }, { "[CLICK]", " BLINK" }, { "[W]", " WALLPAPER" } };
                        int hn = hints.GetLength(0);
                        float gap = 20f, track = 0.14f;
                        float[] wK = new float[hn]; float[] wL = new float[hn];
                        float total = 0;
                        for (int i = 0; i < hn; i++)
                        {
                            wK[i] = MeasureTracked(g, hints[i, 0], fHint, track);
                            wL[i] = MeasureTracked(g, hints[i, 1], fHint, track - 0.1f);
                            total += wK[i] + wL[i] + (i < hn - 1 ? gap : 0);
                        }
                        float hx = (W - total) * 0.5f;
                        float hy = H - hudBottom - 15f;
                        for (int i = 0; i < hn; i++)
                        {
                            DrawTracked(g, hints[i, 0], fHint, accentBr, hx, hy, track);
                            hx += wK[i];
                            DrawTracked(g, hints[i, 1], fHint, softBr, hx, hy, track - 0.1f);
                            hx += wL[i] + gap;
                        }
                    }
                }
            }
            hudDirty = false;
        }

        void DrawStatus(Graphics g)
        {
            if (!State.ShowHud || W < 32) return;
            Theme th = Current;
            string s;
            if (State.Paused) s = th.Paused;
            else if (th.Stare && stare > 0.5) s = th.StareLabel;
            else if (!ptrHas || clock - lastPointerTime > 2.6) s = th.Drift;
            else s = th.Track;
            if (s != statusText) statusText = s;
            bool hot = !State.Paused && th.Stare && stare > 0.5;
            Font f = GetFont(MONO, 11.5f, true);
            float track = 0.18f;
            float tw = MeasureTracked(g, s, f, track);
            float tx = W - 30f - tw;
            float ty = H - hudBottom - 15f;
            using (SolidBrush softBr = new SolidBrush(Color.FromArgb((int)(th.AccentSoftAlpha * 255), th.Accent)))
                DrawTracked(g, s, f, softBr, tx, ty, track);
            Color dotCol = hot ? th.Accent2 : th.Accent;
            double pulseA = 0.35 + 0.65 * (0.5 + 0.5 * Math.Cos(clock * TAU / 2.2));
            using (SolidBrush dotBr = new SolidBrush(Color.FromArgb((int)(pulseA * 255), dotCol)))
            {
                float r = 3f;
                g.FillEllipse(dotBr, tx - 9f - 2 * r, ty + 7f, 2 * r, 2 * r);
            }
        }

        void DrawSetup(Graphics g)
        {
            Theme th = Current;
            Color accent = th.Accent;
            int softA = (int)(th.AccentSoftAlpha * 255);
            int dimA = (int)(0.4 * 255);
            float px = W - 30f - 320f, py = 58f, pw = 320f, pad = 18f;
            float innerW = pw - pad * 2;

            Font fHead = GetFont(MONO, 13f, true);
            Font fRow = GetFont(MONO, 12.5f, true);
            Font fSmall = GetFont(MONO, 10f, true);
            Font fBtn = GetFont(MONO, 12.5f, true);

            float rowH = 29f, btnH = 34f, btnGap = 8f;
            float h = pad + 26f + 12f + 1f + 8f + rowH * 6f + 8f + (btnH + btnGap) * 4f - btnGap + 12f + 1f + 10f + 16f + pad - 4f;
            panelRect = new RectangleF(px, py, pw, h);

            using (SolidBrush panelBr = new SolidBrush(Color.FromArgb(214, th.Panel)))
                g.FillRectangle(panelBr, panelRect);
            using (Pen borderPen = new Pen(Color.FromArgb(90, accent), 1f))
                g.DrawRectangle(borderPen, px + 0.5f, py + 0.5f, pw - 1f, h - 1f);

            float x = px + pad, y = py + pad;
            using (SolidBrush accentBr = new SolidBrush(accent))
            using (SolidBrush softBr = new SolidBrush(Color.FromArgb(softA, accent)))
            using (SolidBrush dimBr = new SolidBrush(Color.FromArgb((int)(0.28 * 255), accent)))
            using (Pen dimPen = new Pen(Color.FromArgb((int)(0.28 * 255), accent), 1f))
            using (Pen accentPen = new Pen(accent, 1.5f))
            using (Pen border2Pen = new Pen(Color.FromArgb(dimA, accent), 1f))
            {
                DrawTracked(g, "// SETUP", fHead, accentBr, x, y, 0.12f);
                float cw = MeasureTracked(g, "[ESC] CLOSE", fSmall, 0.12f);
                DrawTracked(g, "[ESC] CLOSE", fSmall, softBr, px + pw - pad - cw, y + 2f, 0.12f);
                y += 26f;
                g.DrawLine(dimPen, x, y, px + pw - pad, y);
                y += 12f;

                string[] labels = new string[] { "PARTICLES", "SCANLINES", "HUD", "AUTO SACCADES", "ALWAYS ON TOP" };
                bool[] states = new bool[] { State.Particles, State.Scanlines, State.ShowHud, State.AutoSaccade, State.TopMost };
                for (int i = 0; i < 5; i++)
                {
                    RectangleF row = new RectangleF(x - 4f, y - 4f, innerW + 8f, rowH - 2f);
                    optRects[i] = row;
                    DrawTracked(g, labels[i], fRow, softBr, x, y + 4f, 0.13f);
                    float cbx = px + pw - pad - 30f, cby = y + 4f;
                    g.DrawRectangle(dimPen, cbx, cby, 30f, 14f);
                    float knobX = cbx + (states[i] ? 16f : 2f);
                    using (SolidBrush kb = states[i] ? accentBr : dimBr)
                        g.FillRectangle(kb, knobX, cby + 2f, 8f, 8f);
                    y += rowH;
                }

                DrawTracked(g, "DENSITY", fRow, softBr, x, y + 4f, 0.13f);
                float valW = 38f;
                float valX = px + pw - pad - valW;
                float trW = 126f;
                float trX = valX - 8f - trW;
                float trY = y + 11f;
                sliderTrack = new RectangleF(trX, trY - 1f, trW, 2f);
                sliderHit = new RectangleF(trX - 6f, trY - 10f, trW + 12f, 20f);
                g.DrawLine(dimPen, trX, trY, trX + trW, trY);
                float kn = (float)((Clamp(State.Density, State.DensityMin, State.DensityMax) - State.DensityMin) / (State.DensityMax - State.DensityMin));
                float kx = trX + kn * trW;
                g.FillRectangle(accentBr, kx - 5f, trY - 7f, 10f, 14f);
                string val = ((int)Math.Round(State.Density * 100)) + "%";
                float vw = MeasureTracked(g, val, fRow, 0.06f);
                DrawTracked(g, val, fRow, accentBr, valX + valW - vw, y + 4f, 0.06f);
                y += rowH + 8f;

                btnFs = new RectangleF(x, y, innerW, btnH);
                DrawPanelButton(g, btnFs, fullscreen ? "[F] WINDOWED" : "[F] FULLSCREEN", fBtn, hoverBtn == 0, accentBr, softBr, dimPen, accentPen);
                y += btnH + btnGap;
                btnTheme = new RectangleF(x, y, innerW, btnH);
                DrawPanelButton(g, btnTheme, "[T] THEME: " + th.LBrand1, fBtn, hoverBtn == 1, accentBr, softBr, dimPen, accentPen);
                y += btnH + btnGap;
                btnWall = new RectangleF(x, y, innerW, btnH);
                DrawPanelButton(g, btnWall, "[W] TO WALLPAPER", fBtn, hoverBtn == 2, accentBr, softBr, dimPen, accentPen);
                y += btnH + btnGap;
                btnExit = new RectangleF(x, y, innerW, btnH);
                DrawPanelButton(g, btnExit, "EXIT APP", fBtn, hoverBtn == 3, accentBr, softBr, dimPen, accentPen);
                y += btnH + 12f;

                g.DrawLine(dimPen, x, y, px + pw - pad, y);
                y += 10f;
                DrawTracked(g, th.LFoot, fSmall, softBr, x, y, 0.12f);
                string ver = "V1.3";
                float fw = MeasureTracked(g, ver, fSmall, 0.12f);
                DrawTracked(g, ver, fSmall, softBr, px + pw - pad - fw, y, 0.12f);
            }
        }

        void DrawPanelButton(Graphics g, RectangleF r, string label, Font f, bool hover, Brush accentBr, Brush softBr, Pen dimPen, Pen accentPen)
        {
            if (hover)
            {
                using (SolidBrush hb = new SolidBrush(Color.FromArgb(50, Current.Accent)))
                    g.FillRectangle(hb, r);
                g.DrawRectangle(accentPen, r.X, r.Y, r.Width, r.Height);
            }
            else
            {
                g.DrawRectangle(dimPen, r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f);
            }
            float track = 0.16f;
            float tw = MeasureTracked(g, label, f, track);
            DrawTracked(g, label, f, accentBr, r.X + (r.Width - tw) * 0.5f, r.Y + (r.Height - f.GetHeight(g)) * 0.5f - 1f, track);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (wallpaperMode && directPresent && !compatPresent)
            {
                PresentCurrent();
                return;
            }
            Graphics g = e.Graphics;
            if (frameBmp != null)
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawImageUnscaled(frameBmp, 0, 0);
                g.CompositingMode = CompositingMode.SourceOver;
            }
            else g.Clear(BackColor);
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DrawOverlays(g);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            ReleaseWallDc();
            base.OnHandleDestroyed(e);
        }

        public void ForceApply()
        {
            if (W < 32) return;
            SyncState();
            if (!State.Paused && !(photoActive && photoBuf != null)) Update(0.0);
            RenderFrame();
            needsRender = false;
            PresentCurrent();
            Update();
            SyncTimerInterval();
        }

        bool AnyDesktopPointVisible()
        {
            int[] xs = new int[] { (int)(W * 0.50), (int)(W * 0.35), (int)(W * 0.65), (int)(W * 0.20), (int)(W * 0.80) };
            int[] ys = new int[] { (int)(H * 0.42), (int)(H * 0.42), (int)(H * 0.42), (int)(H * 0.30), (int)(H * 0.70) };
            System.Text.StringBuilder sb = new System.Text.StringBuilder(64);
            for (int i = 0; i < xs.Length; i++)
            {
                Native.POINT pt = new Native.POINT();
                pt.X = xs[i]; pt.Y = ys[i];
                IntPtr h = Native.WindowFromPoint(pt);
                if (h == IntPtr.Zero) continue;
                if (h == Handle) return true;
                sb.Length = 0;
                Native.GetClassName(h, sb, 64);
                string cls = sb.ToString();
                if (cls == "SysListView32" || cls == "SHELLDLL_DefView" || cls == "Progman" || cls == "WorkerW") return true;
                IntPtr root = Native.GetAncestor(h, 2);
                if (root == Handle) return true;
                if (root != IntPtr.Zero)
                {
                    sb.Length = 0;
                    Native.GetClassName(root, sb, 64);
                    string rcls = sb.ToString();
                    if (rcls == "Progman" || rcls == "WorkerW") return true;
                }
            }
            return false;
        }

        bool DesktopVisible()
        {
            try
            {
                IntPtr fg = Native.GetForegroundWindow();
                if (fg == IntPtr.Zero) return true;
                if (fg == Handle) return true;
                if (fg == Native.GetShellWindow()) return AnyDesktopPointVisible();
                if (!Native.IsWindowVisible(fg)) return true;
                if (Native.IsIconic(fg)) return true;
                Native.RECT r;
                if (!Native.GetWindowRect(fg, out r)) return true;
                int fw = r.Right - r.Left, fh = r.Bottom - r.Top;
                if (fw <= 0 || fh <= 0) return true;
                long screenArea = (long)W * H;
                long covered = (long)Math.Max(0, Math.Min(r.Right, W) - Math.Max(r.Left, 0)) * (long)Math.Max(0, Math.Min(r.Bottom, H) - Math.Max(r.Top, 0));
                if (covered >= screenArea * 92 / 100) return false;
                return true;
            }
            catch { return true; }
        }

        void OnTick(object sender, EventArgs e)
        {
            if (forceWindowFallback)
            {
                forceWindowFallback = false;
                if (ctx != null) { ctx.SwitchMode(false); return; }
            }
            double now = sw.Elapsed.TotalSeconds;
            if (wallpaperMode && wallpaperAttachPending)
            {
                lastT = now;
                if (now >= wallpaperRetryAt)
                {
                    if (TryAttachWallpaper())
                    {
                        RebuildLayout();
                        SyncState();
                        RenderFrame();
                        needsRender = false;
                        PresentCurrent();
                        SyncTimerInterval();
                    }
                    else if (now - wallpaperAttachStart > 12.0)
                    {
                        wallpaperAttachPending = false;
                        forceWindowFallback = true;
                    }
                    else wallpaperRetryAt = now + 0.3;
                }
                return;
            }
            if (wallpaperMode && wallpaperAttached && now >= nextParentCheckAt)
            {
                nextParentCheckAt = now + 2.0;
                IntPtr par = Native.GetParent(Handle);
                if (par == IntPtr.Zero || !Native.IsWindow(par) || (wallHost != IntPtr.Zero && par != wallHost))
                {
                    ReleaseWallDc();
                    if (TryAttachWallpaper())
                    {
                        RebuildLayout();
                        SyncState();
                        RenderFrame();
                        needsRender = false;
                        PresentCurrent();
                    }
                    else
                    {
                        wallpaperAttached = false;
                        wallpaperAttachPending = true;
                        wallpaperAttachStart = now;
                        wallpaperRetryAt = now + 0.4;
                        Native.ShowWindow(Handle, 0);
                    }
                    return;
                }
            }
            double raw = now - lastT; lastT = now;
            double dt = Math.Min(0.1, raw > 0 ? raw : 0.016);
            SyncState();
            SyncTimerInterval();
            bool dirty = needsRender;
            needsRender = false;
            if (photoActive && photoBuf != null && photoCellIdx != null)
            {
                bool animated = State.PhotoAnimate && !State.Paused;
                if (!State.Paused)
                {
                    clock += dt;
                    if (animated && photoIsGif) StepGifFrames(dt);
                }
                if (animated || dirty || photoNeedsCompose)
                {
                    RenderFrame();
                    PresentCurrent();
                }
                return;
            }
            if (State.Paused)
            {
                if (dirty)
                {
                    RenderFrame();
                    PresentCurrent();
                }
                return;
            }
            Update(dt);
            RenderFrame();
            PresentCurrent();
        }

        void OnLayoutTimer(object sender, EventArgs e)
        {
            layoutTimer.Stop();
            RebuildLayout();
            SyncState();
            RenderFrame();
            needsRender = false;
            PresentCurrent();
            SyncTimerInterval();
        }

        void RequestLayout()
        {
            layoutTimer.Stop();
            layoutTimer.Start();
        }

        void SetFullscreen(bool on)
        {
            if (wallpaperMode) return;
            if (on == fullscreen) return;
            if (on)
            {
                normalBounds = (WindowState == FormWindowState.Normal) ? Bounds : RestoreBounds;
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                fullscreen = true;
            }
            else
            {
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.Sizable;
                Bounds = normalBounds;
                fullscreen = false;
            }
            RebuildLayout();
        }

        void ToggleOption(int i)
        {
            if (i == 0) State.Particles = !State.Particles;
            else if (i == 1) State.Scanlines = !State.Scanlines;
            else if (i == 2) State.ShowHud = !State.ShowHud;
            else if (i == 3) State.AutoSaccade = !State.AutoSaccade;
            else if (i == 4) { State.TopMost = !State.TopMost; }
            State.Save();
        }

        void UpdateSliderFromX(float mx)
        {
            float v = (mx - sliderTrack.X) / Math.Max(1f, sliderTrack.Width);
            double nd = Math.Round((State.DensityMin + Clamp(v, 0, 1) * (State.DensityMax - State.DensityMin)) / 0.05) * 0.05;
            if (Math.Abs(nd - State.Density) > 1e-6)
            {
                State.Density = Clamp(nd, State.DensityMin, State.DensityMax);
                State.Save();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            PointF pt = new PointF(e.X, e.Y);
            if (panelOpen)
            {
                if (btnFs.Contains(pt)) { SetFullscreen(!fullscreen); return; }
                if (btnTheme.Contains(pt)) { State.ThemeIdx = (State.ThemeIdx + 1) % themes.Length; State.Save(); return; }
                if (btnWall.Contains(pt)) { State.Save(); if (ctx != null) ctx.SwitchMode(true); return; }
                if (btnExit.Contains(pt)) { State.Save(); Close(); return; }
                for (int i = 0; i < 5; i++) { if (optRects[i].Contains(pt)) { ToggleOption(i); return; } }
                if (sliderHit.Contains(pt)) { draggingSlider = true; UpdateSliderFromX(e.X); return; }
                if (panelRect.Contains(pt)) return;
            }
            pulse = 1;
            TriggerBlink(0.2);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (draggingSlider) { UpdateSliderFromX(e.X); return; }
            if (panelOpen)
            {
                PointF pt = new PointF(e.X, e.Y);
                int hb = -1;
                if (btnFs.Contains(pt)) hb = 0;
                else if (btnTheme.Contains(pt)) hb = 1;
                else if (btnWall.Contains(pt)) hb = 2;
                else if (btnExit.Contains(pt)) hb = 3;
                hoverBtn = hb;
            }
            else hoverBtn = -1;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            draggingSlider = false;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (!draggingSlider) hoverBtn = -1;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            bool handled = true;
            if (e.KeyCode == Keys.Escape) { panelOpen = !panelOpen; draggingSlider = false; }
            else if (e.KeyCode == Keys.Space) { State.Paused = !State.Paused; State.Save(); }
            else if (e.KeyCode == Keys.Enter) { State.ShowHud = !State.ShowHud; State.Save(); }
            else if (e.KeyCode == Keys.F) SetFullscreen(!fullscreen);
            else if (e.KeyCode == Keys.T) { State.ThemeIdx = (State.ThemeIdx + 1) % themes.Length; State.Save(); }
            else if (e.KeyCode == Keys.B) TriggerBlink(0.2);
            else if (e.KeyCode == Keys.W) { if (ctx != null) { State.Save(); ctx.SwitchMode(true); } }
            else if (e.KeyCode == Keys.OemOpenBrackets) { State.Density = Clamp(Math.Round((State.Density - 0.05) * 100) / 100, State.DensityMin, State.DensityMax); State.Save(); }
            else if (e.KeyCode == Keys.OemCloseBrackets) { State.Density = Clamp(Math.Round((State.Density + 0.05) * 100) / 100, State.DensityMin, State.DensityMax); State.Save(); }
            else handled = false;
            if (handled) e.Handled = true;
            else base.OnKeyDown(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (IsHandleCreated && Visible)
            {
                if (WindowState != FormWindowState.Normal) RebuildLayout();
                else RequestLayout();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (wallpaperMode && layeredHost && (m.Msg == 0x0021 || m.Msg == 0x0084))
            {
                m.Result = new IntPtr(m.Msg == 0x0021 ? 4 : -1);
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == 0x007E && wallpaperMode && wallpaperAttached)
            {
                try
                {
                    ReleaseWallDc();
                    Rectangle sb = Screen.PrimaryScreen.Bounds;
                    int scrW = Math.Max(1, Native.GetSystemMetrics(0));
                    int scrH = Math.Max(1, Native.GetSystemMetrics(1));
                    int w = Math.Max(scrW, sb.Width), h = Math.Max(scrH, sb.Height);
                    Native.ShowWindow(Handle, 0);
                    IntPtr insertAfter = IntPtr.Zero;
                    if (wallHostIsProgman)
                    {
                        IntPtr defView = Native.FindWindowEx(wallHost, IntPtr.Zero, "SHELLDLL_DefView", null);
                        insertAfter = defView != IntPtr.Zero ? defView : new IntPtr(1);
                    }
                    Native.SetWindowPos(Handle, insertAfter, 0, 0, w, h, 0x0020 | 0x0010 | 0x0040);
                    Native.ShowWindow(Handle, 4);
                    RebuildLayout();
                    SyncState();
                    RenderFrame();
                    needsRender = false;
                    PresentCurrent();
                    SyncTimerInterval();
                }
                catch { }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();
            layoutTimer.Stop();
            ReleaseWallDc();
            if (wallpaperMode) { try { WallpaperGuard.Restore(); } catch { } }
            try { Native.timeEndPeriod(1); } catch { }
            foreach (Font f in fontCache.Values) { try { f.Dispose(); } catch { } }
            fontCache.Clear();
            if (frameBmp != null) frameBmp.Dispose();
            if (hudCache != null) hudCache.Dispose();
            base.OnFormClosed(e);
        }
    }
}

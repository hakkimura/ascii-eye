using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AsciiEyeApp
{
    sealed class SettingsForm : Form
    {
        static readonly string[] ThemeNames = { "ЛЕДЯНОЙ", "ОРАНЖЕВЫЙ", "РОЗОВЫЙ", "ХАКЕР", "АЛЫЙ", "АМЕТИСТ", "ЧЁРНЫЙ", "БЕЛЫЙ" };
        static readonly string[] ThemeNamesEn = { "ICE", "ORANGE", "PINK", "HACKER", "SCARLET", "AMETHYST", "BLACK", "WHITE" };
        static readonly string[] CapRu = { "Размер глаза", "Размер радужки", "Размер зрачка", "Наклон глаза", "Ход радужки в стороны", "Плотность символов", "Яркость", "Частота кадров (FPS)", "Плавность движений", "Интенсивность моргания", "Плотность (фото)", "Яркость (фото)" };
        static readonly string[] CapEn = { "Eye size", "Iris size", "Pupil size", "Eye tilt", "Iris travel sideways", "Character density", "Brightness", "Frame rate (FPS)", "Motion smoothness", "Blink rate", "Photo density", "Photo brightness" };
        static readonly Color[] ThemeCols = {
            Color.FromArgb(84, 190, 245), Color.FromArgb(232, 164, 68), Color.FromArgb(232, 80, 148),
            Color.FromArgb(70, 255, 140), Color.FromArgb(255, 70, 55), Color.FromArgb(175, 110, 255), Color.FromArgb(210, 210, 220), Color.FromArgb(245, 245, 245) };
        readonly Color accent = Color.FromArgb(232, 232, 236);
        readonly Color bg = Color.FromArgb(2, 2, 3);
        readonly Color card = Color.FromArgb(12, 12, 14);
        readonly Color cardBorder = Color.FromArgb(60, 60, 66);
        readonly Color textC = Color.FromArgb(226, 226, 230);
        readonly Color dimC = Color.FromArgb(136, 136, 143);
        bool loading;
        Timer refresh;
        TrackBar tbEye, tbIris, tbPupil, tbTilt, tbGaze, tbDens, tbBright, tbFps, tbSmooth, tbBlink, tbPhotoDens, tbPhotoBright;
        Label lEye, lIris, lPupil, lTilt, lGaze, lDens, lBright, lFps, lSmooth, lBlink, lPhotoDens, lPhotoBright;
        CheckBox cbFollow, cbAuto, cbPart, cbScan, cbHud, cbPause, cbTop, cbStart, cbTint, cbPhotoAnim;
        ComboBox cbPreset;
        TextBox txtPreset;
        Label lPresetStatus;
        Button[] tBtns = new Button[8];
        Bitmap iconBmp;

        BufferedPanel page;
        Label lblHead, lblSub;
        Panel pTheme, pSize, pLook, pSmooth, pBeh, pPre, pPhotoMain, pPhotoLook, pPhotoSaved, pPhotoThemes;
        Button bWall, bExit, bApplyP, bUpdateP, bReset, bSaveP, bDeleteP, bLangRu, bLangEn, bPhotoLoad, bPhotoClear, bTabEye, bTabPhoto, bOpenGallery;
        Button bPhotoOwnColor, bPhotoFromPhoto;
        Button[] pThemes = new Button[8];
        Label lPhotoInfo, lPhotoHint, lPhotoLookHint, lSavedInfo;
        PhotoThumbWheel savedWheel;
        string savedSelectedPath = "", savedWheelKey = "";
        bool photoTab;
        Label lAuthor;
        readonly Dictionary<Panel, Label> secTitles = new Dictionary<Panel, Label>();
        sealed class SliderRow { public int Py; public int Idx; public Label Cap, Val; public TrackBar Tb; public Button Rst; }
        readonly List<SliderRow> sliderRows = new List<SliderRow>();
        readonly Dictionary<Control, Rectangle> designBounds = new Dictionary<Control, Rectangle>();
        readonly Dictionary<Control, Font> baseFonts = new Dictionary<Control, Font>();
        readonly Dictionary<Control, bool> autoSizeMap = new Dictionary<Control, bool>();
        readonly Dictionary<string, Font> fontCache = new Dictionary<string, Font>();
        bool layingOut;
        const int DESIGN_W = 1000, DESIGN_H = 580;

        sealed class BufferedPanel : Panel
        {
            public BufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
        }

        sealed class MiniResetButton : Button
        {
            bool hover;
            public MiniResetButton()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                FlatStyle = FlatStyle.Flat;
                TabStop = false;
                Cursor = Cursors.Hand;
            }
            protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Color back = hover ? Color.FromArgb(44, 44, 50) : Color.FromArgb(20, 20, 23);
                Color border = hover ? Color.FromArgb(86, 86, 94) : Color.FromArgb(60, 60, 66);
                g.Clear(back);
                using (Pen p = new Pen(border)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, Color.FromArgb(190, 190, 198), back,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
        }

        public SettingsForm()
        {
            Text = "ASCII EYE — НАСТРОЙКИ";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = bg;
            ForeColor = textC;
            Font = new Font("Segoe UI", 9.5f);
            AutoScroll = false;
            ClientSize = new Size(880, 510);

            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { iconBmp = IconFactory.DrawEye(32); this.Icon = Icon.FromHandle(iconBmp.GetHicon()); }

            page = new BufferedPanel();
            page.Dock = DockStyle.Fill;
            page.BackColor = bg;
            Controls.Add(page);
            page.Resize += delegate { DoLayout(); };

            lblHead = new Label();
            lblHead.Text = "НАСТРОЙКИ ГЛАЗА";
            lblHead.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblHead.ForeColor = accent;
            lblHead.AutoSize = true;
            lblHead.Location = new Point(20, 10);
            page.Controls.Add(lblHead);

            lblSub = new Label();
            lblSub.Text = "Меняй любой параметр — изменения сразу применяются на обоях";
            lblSub.ForeColor = dimC;
            lblSub.AutoSize = true;
            lblSub.Location = new Point(22, 38);
            page.Controls.Add(lblSub);

            bLangRu = MakeBtn(null, "РУС", 0, 0, 76, 28);
            bLangEn = MakeBtn(null, "ENG", 0, 0, 78, 28);
            bLangRu.Click += delegate { SetLanguage(false); };
            bLangEn.Click += delegate { SetLanguage(true); };
            lAuthor = new Label();
            lAuthor.AutoSize = false;
            lAuthor.TextAlign = ContentAlignment.MiddleRight;
            lAuthor.ForeColor = dimC;
            lAuthor.Font = new Font("Segoe UI", 8.5f);
            lAuthor.Text = "";
            lAuthor.Visible = false;
            page.Controls.Add(lAuthor);

            bTabEye = MakeBtn(null, "ГЛАЗ", 0, 0, 180, 34);
            bTabPhoto = MakeBtn(null, "МОИ ОБОИ", 0, 0, 230, 34);
            bTabEye.Click += delegate { SetTab(false); };
            bTabPhoto.Click += delegate { SetTab(true); };

            pTheme = Section("ТЕМА", 102);
            for (int i = 0; i < 8; i++)
            {
                int k = i;
                Button b = new Button();
                b.Text = ThemeName(i);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = cardBorder;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 38, 44);
                b.BackColor = card;
                b.ForeColor = ThemeCols[i];
                b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                b.TabStop = false;
                b.Click += delegate { SetTheme(k); };
                tBtns[i] = b;
                pTheme.Controls.Add(b);
            }

            pSize = Section("РАЗМЕРЫ И ФОРМА", 200);
            tbEye = AddSlider(pSize, "Размер глаза", 30, 75, 135, 0, out lEye);
            tbIris = AddSlider(pSize, "Размер радужки", 64, 70, 150, 1, out lIris);
            tbPupil = AddSlider(pSize, "Размер зрачка", 98, 50, 160, 2, out lPupil);
            tbTilt = AddSlider(pSize, "Наклон глаза", 132, 0, 200, 3, out lTilt);
            tbGaze = AddSlider(pSize, "Ход радужки в стороны", 166, 50, 160, 4, out lGaze);

            pLook = Section("КАРТИНКА", 98);
            tbDens = AddSlider(pLook, "Плотность символов", 30, (int)Math.Round(State.DensityMin * 100), (int)Math.Round(State.DensityMax * 100), 5, out lDens);
            tbBright = AddSlider(pLook, "Яркость", 64, 60, 150, 6, out lBright);

            pSmooth = Section("ДВИЖЕНИЕ И ПЛАВНОСТЬ", 132);
            tbFps = AddSlider(pSmooth, "Частота кадров (FPS)", 30, 15, 120, 7, out lFps);
            tbSmooth = AddSlider(pSmooth, "Плавность движений", 64, 40, 250, 8, out lSmooth);
            tbBlink = AddSlider(pSmooth, "Интенсивность моргания", 98, 0, 200, 9, out lBlink);

            pBeh = Section("ПОВЕДЕНИЕ", 168);
            cbFollow = AddCheck(pBeh, "Следить за мышкой", 18, 30);
            cbAuto = AddCheck(pBeh, "Авто-движение взгляда", 296, 30);
            cbPart = AddCheck(pBeh, "Частицы", 18, 57);
            cbScan = AddCheck(pBeh, "Скан-линии", 296, 57);
            cbHud = AddCheck(pBeh, "Подписи HUD", 18, 84);
            cbPause = AddCheck(pBeh, "Пауза", 296, 84);
            cbTop = AddCheck(pBeh, "Поверх всех окон", 18, 111);
            cbStart = AddCheck(pBeh, "Запуск с Windows", 296, 111);
            cbTint = AddCheck(pBeh, "Панель под цвет глаза", 18, 138);

            pPhotoMain = Section("ПОЛЬЗОВАТЕЛЬСКИЕ ОБОИ — ASCII", 124);
            bPhotoLoad = MakeBtn(pPhotoMain, "ЗАГРУЗИТЬ ФОТО", 0, 0, 190, 30);
            bPhotoClear = MakeBtn(pPhotoMain, "УБРАТЬ С ОБОЕВ", 0, 0, 176, 30);
            cbPhotoAnim = AddCheck(pPhotoMain, "Анимация фото-обоев", 18, 64);
            lPhotoInfo = new Label();
            lPhotoInfo.AutoSize = false;
            lPhotoInfo.AutoEllipsis = true;
            lPhotoInfo.ForeColor = dimC;
            lPhotoInfo.Font = new Font("Segoe UI", 9f);
            lPhotoInfo.TextAlign = ContentAlignment.MiddleLeft;
            lPhotoInfo.Text = "";
            pPhotoMain.Controls.Add(lPhotoInfo);
            lPhotoHint = new Label();
            lPhotoHint.AutoSize = false;
            lPhotoHint.ForeColor = dimC;
            lPhotoHint.Font = new Font("Segoe UI", 8.5f);
            lPhotoHint.TextAlign = ContentAlignment.MiddleLeft;
            pPhotoMain.Controls.Add(lPhotoHint);
            bPhotoLoad.Click += delegate { PickPhoto(); };
            bPhotoClear.Click += delegate { ClearPhoto(); };
            cbPhotoAnim.CheckedChanged += delegate { if (loading) return; State.PhotoAnimate = cbPhotoAnim.Checked; State.Save(); };

            pPhotoLook = Section("НАСТРОЙКИ ФОТО-ОБОЕВ", 150);
            tbPhotoDens = AddSlider(pPhotoLook, "Плотность (фото)", 30, (int)Math.Round(State.DensityMin * 100), (int)Math.Round(State.DensityMax * 100), 10, out lPhotoDens);
            tbPhotoBright = AddSlider(pPhotoLook, "Яркость (фото)", 70, 60, 150, 11, out lPhotoBright);
            lPhotoLookHint = new Label();
            lPhotoLookHint.AutoSize = false;
            lPhotoLookHint.ForeColor = dimC;
            lPhotoLookHint.Font = new Font("Segoe UI", 8.5f);
            lPhotoLookHint.TextAlign = ContentAlignment.TopLeft;
            pPhotoLook.Controls.Add(lPhotoLookHint);

            pPhotoThemes = Section("ТЕМА ДЛЯ ФОТО-ОБОЕВ", 122);
            for (int i = 0; i < 8; i++)
            {
                int k = i;
                Button b = new Button();
                b.Text = ThemeName(i);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = cardBorder;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 38, 44);
                b.BackColor = card;
                b.ForeColor = ThemeCols[i];
                b.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                b.TabStop = false;
                b.Click += delegate { SetPhotoTheme(k); };
                pThemes[i] = b;
                pPhotoThemes.Controls.Add(b);
            }
            bPhotoOwnColor = MakeBtn(pPhotoThemes, "СВОЙ ЦВЕТ", 0, 0, 180, 26);
            bPhotoOwnColor.Click += delegate { PickCustomPhotoColor(); };
            bPhotoFromPhoto = MakeBtn(pPhotoThemes, "ОТ ФОТО", 0, 0, 180, 26);
            bPhotoFromPhoto.Click += delegate { State.PhotoCustomColor = true; State.PhotoCustomArgb = 0; State.Save(); RefreshUi(); };

            pPhotoSaved = Section("СОХРАНЁННЫЕ ОБОИ", 280);
            savedWheel = new PhotoThumbWheel();
            savedWheel.SelectionChanged += delegate
            {
                int idx = savedWheel.SelectedIndex;
                if (idx >= 0 && idx < savedWheel.Paths.Count)
                {
                    savedSelectedPath = savedWheel.Paths[idx];
                    UpdateSavedInfo();
                }
            };
            pPhotoSaved.Controls.Add(savedWheel);
            lSavedInfo = new Label();
            lSavedInfo.AutoSize = false;
            lSavedInfo.AutoEllipsis = true;
            lSavedInfo.ForeColor = textC;
            lSavedInfo.Font = new Font("Segoe UI", 8.5f);
            lSavedInfo.TextAlign = ContentAlignment.MiddleLeft;
            pPhotoSaved.Controls.Add(lSavedInfo);
            bOpenGallery = MakeBtn(pPhotoSaved, "ГАЛЕРЕЯ…", 0, 0, 222, 34);
            bOpenGallery.Click += delegate { OpenGallery(); };

            pPre = Section("ПРЕСЕТЫ И СБРОС", 100);
            cbPreset = new ComboBox();
            cbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPreset.BackColor = card;
            cbPreset.ForeColor = accent;
            cbPreset.FlatStyle = FlatStyle.Flat;
            cbPreset.TabStop = false;
            pPre.Controls.Add(cbPreset);
            bApplyP = MakeBtn(pPre, "Применить", 0, 0, 96, 28);
            bUpdateP = MakeBtn(pPre, "Обновить", 0, 0, 96, 28);
            bReset = MakeBtn(pPre, "СБРОС ВСЁ", 0, 0, 122, 28);
            bReset.ForeColor = Color.FromArgb(205, 205, 212);
            txtPreset = new TextBox();
            txtPreset.BackColor = card;
            txtPreset.ForeColor = textC;
            txtPreset.BorderStyle = BorderStyle.FixedSingle;
            txtPreset.TabStop = false;
            pPre.Controls.Add(txtPreset);
            bSaveP = MakeBtn(pPre, "Сохранить", 0, 0, 96, 28);
            bDeleteP = MakeBtn(pPre, "Удалить", 0, 0, 100, 28);
            bDeleteP.ForeColor = Color.FromArgb(230, 150, 150);
            lPresetStatus = new Label();
            lPresetStatus.ForeColor = dimC;
            lPresetStatus.Font = new Font("Segoe UI", 8.5f);
            lPresetStatus.TextAlign = ContentAlignment.MiddleLeft;
            lPresetStatus.AutoEllipsis = true;
            pPre.Controls.Add(lPresetStatus);

            bWall = MakeBtn(null, "СДЕЛАТЬ ОБОЯМИ", 0, 0, 286, 40);
            bExit = MakeBtn(null, "ВЫХОД", 0, 0, 286, 40);
            bWall.BackColor = Color.FromArgb(28, 28, 31);
            bWall.ForeColor = Color.FromArgb(242, 242, 244);
            bExit.ForeColor = Color.FromArgb(205, 205, 212);

            bWall.Click += delegate
            {
                if (photoTab) ApplyPhotoWallpaper();
                else SetEyeWallpaper();
            };
            bExit.Click += delegate { State.Save(); if (State.Ctx != null) State.Ctx.Quit(); };
            bApplyP.Click += delegate { ApplyPreset(); };
            bUpdateP.Click += delegate { UpdatePreset(); };
            bSaveP.Click += delegate { SavePreset(txtPreset.Text); };
            bDeleteP.Click += delegate { DeletePreset(); };
            bReset.Click += delegate { ResetDefaults(); };
            cbPreset.SelectedIndexChanged += delegate { if (loading) return; string s = cbPreset.SelectedItem as string; if (s != null && txtPreset != null) txtPreset.Text = s; };

            tbEye.ValueChanged += delegate { if (loading) return; State.EyeSize = tbEye.Value / 100.0; lEye.Text = tbEye.Value + "%"; State.Save(); };
            tbIris.ValueChanged += delegate { if (loading) return; State.IrisSize = tbIris.Value / 100.0; lIris.Text = tbIris.Value + "%"; State.Save(); };
            tbPupil.ValueChanged += delegate { if (loading) return; State.PupilSize = tbPupil.Value / 100.0; lPupil.Text = tbPupil.Value + "%"; State.Save(); };
            tbTilt.ValueChanged += delegate { if (loading) return; State.TiltDeg = tbTilt.Value / 10.0; lTilt.Text = State.TiltDeg.ToString("0.0") + "°"; State.Save(); };
            tbGaze.ValueChanged += delegate { if (loading) return; State.GazeRange = tbGaze.Value / 100.0; lGaze.Text = tbGaze.Value + "%"; State.Save(); };
            tbDens.ValueChanged += delegate { if (loading) return; State.Density = tbDens.Value / 100.0; lDens.Text = tbDens.Value + "%"; State.Save(); };
            tbBright.ValueChanged += delegate { if (loading) return; State.Brightness = tbBright.Value / 100.0; lBright.Text = tbBright.Value + "%"; State.Save(); };
            tbFps.ValueChanged += delegate { if (loading) return; State.Fps = tbFps.Value; lFps.Text = tbFps.Value + " FPS"; State.Save(); };
            tbSmooth.ValueChanged += delegate { if (loading) return; State.Smooth = tbSmooth.Value / 100.0; lSmooth.Text = tbSmooth.Value + "%"; State.Save(); };
            tbBlink.ValueChanged += delegate { if (loading) return; State.BlinkIntensity = tbBlink.Value / 100.0; lBlink.Text = tbBlink.Value + "%"; State.Save(); };
            tbPhotoDens.ValueChanged += delegate { if (loading) return; State.PhotoDensity = tbPhotoDens.Value / 100.0; lPhotoDens.Text = tbPhotoDens.Value + "%"; State.Save(); };
            tbPhotoBright.ValueChanged += delegate { if (loading) return; State.PhotoBrightness = tbPhotoBright.Value / 100.0; lPhotoBright.Text = tbPhotoBright.Value + "%"; State.Save(); };

            cbFollow.CheckedChanged += delegate { if (loading) return; State.FollowMouse = cbFollow.Checked; State.Save(); };
            cbAuto.CheckedChanged += delegate { if (loading) return; State.AutoSaccade = cbAuto.Checked; State.Save(); };
            cbPart.CheckedChanged += delegate { if (loading) return; State.Particles = cbPart.Checked; State.Save(); };
            cbScan.CheckedChanged += delegate { if (loading) return; State.Scanlines = cbScan.Checked; State.Save(); };
            cbHud.CheckedChanged += delegate { if (loading) return; State.ShowHud = cbHud.Checked; State.Save(); };
            cbPause.CheckedChanged += delegate { if (loading) return; State.Paused = cbPause.Checked; State.Save(); };
            cbTop.CheckedChanged += delegate { if (loading) return; State.TopMost = cbTop.Checked; State.Save(); };
            cbStart.CheckedChanged += delegate { if (loading || State.Ctx == null) return; State.Ctx.SetAutoStart(cbStart.Checked); };
            cbTint.CheckedChanged += delegate { if (loading) return; State.TaskbarTint = cbTint.Checked; State.Save(); };

            LoadPresetNames();
            photoTab = !string.IsNullOrEmpty(State.PhotoPath) && System.IO.File.Exists(State.PhotoPath);
            ApplyLanguage();
            RefreshUi();
            CaptureDesign();
            DoLayout();
            ApplyTabVisibility();
            refresh = new Timer();
            refresh.Interval = 400;
            refresh.Tick += delegate { RefreshUi(); };
            refresh.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            DoLayout();
        }

        void CaptureDesign()
        {
            LayoutDesign();
            designBounds.Clear();
            baseFonts.Clear();
            autoSizeMap.Clear();
            CollectDesign(page);
        }

        void CollectDesign(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                designBounds[c] = c.Bounds;
                baseFonts[c] = c.Font;
                autoSizeMap[c] = c.AutoSize;
                if (c.Controls.Count > 0) CollectDesign(c);
            }
        }

        void LayoutDesign()
        {
            int totalW = DESIGN_W - 32;
            int gapX = 12;
            int colW = (totalW - gapX) / 2;
            int leftX = 16, rightX = 16 + colW + gapX;
            lblHead.Location = new Point(20, 10);
            lblSub.Location = new Point(22, 38);
            bLangRu.SetBounds(824, 12, 76, 28);
            bLangEn.SetBounds(906, 12, 78, 28);
            lAuthor.SetBounds(640, 42, 344, 18);

            int tabY = 62;
            bTabEye.SetBounds(leftX, tabY, 180, 34);
            bTabPhoto.SetBounds(leftX + 188, tabY, 230, 34);
            int y0 = tabY + 42;

            pTheme.SetBounds(leftX, y0, colW, 102);
            pSize.SetBounds(leftX, y0 + 110, colW, 200);
            pLook.SetBounds(leftX, y0 + 318, colW, 98);

            pSmooth.SetBounds(rightX, y0, colW, 132);
            pBeh.SetBounds(rightX, y0 + 140, colW, 168);
            pPre.SetBounds(rightX, y0 + 316, colW, 100);

            pPhotoMain.SetBounds(leftX, y0, totalW, 124);
            bPhotoLoad.SetBounds(16, 26, 190, 30);
            bPhotoClear.SetBounds(totalW - 16 - 176, 26, 176, 30);
            lPhotoInfo.SetBounds(218, 27, totalW - 218 - 16 - 176 - 10, 28);
            cbPhotoAnim.Location = new Point(18, 64);
            lPhotoHint.SetBounds(18, 90, totalW - 36, 28);

            int yPhoto2 = y0 + 132;
            pPhotoLook.SetBounds(leftX, yPhoto2, colW, 150);
            lPhotoLookHint.SetBounds(16, 104, colW - 32, 40);
            pPhotoThemes.SetBounds(leftX, yPhoto2 + 158, colW, 122);
            int ptW = (colW - 24 - 18) / 4;
            for (int i = 0; i < 8; i++)
                pThemes[i].SetBounds(12 + (i % 4) * (ptW + 6), 26 + (i / 4) * 30, ptW, 26);
            int pbW = (colW - 32 - 10) / 2;
            bPhotoOwnColor.SetBounds(16, 88, pbW, 26);
            bPhotoFromPhoto.SetBounds(16 + pbW + 10, 88, pbW, 26);
            pPhotoSaved.SetBounds(rightX, yPhoto2, colW, 280);
            savedWheel.SetBounds(16, 32, colW - 32, 156);
            lSavedInfo.SetBounds(16, 192, colW - 32, 20);
            bOpenGallery.SetBounds(16, 220, colW - 32, 34);

            int tColW = (colW - 24 - 18) / 4;
            for (int i = 0; i < 8; i++)
                tBtns[i].SetBounds(12 + (i % 4) * (tColW + 6), 30 + (i / 4) * 34, tColW, 30);

            int col2 = 18 + (colW - 36) / 2;
            cbFollow.Location = new Point(18, 30); cbAuto.Location = new Point(col2, 30);
            cbPart.Location = new Point(18, 57); cbScan.Location = new Point(col2, 57);
            cbHud.Location = new Point(18, 84); cbPause.Location = new Point(col2, 84);
            cbTop.Location = new Point(18, 111); cbStart.Location = new Point(col2, 111);
            cbTint.Location = new Point(18, 138);

            cbPreset.SetBounds(16, 26, 168, 24);
            bApplyP.SetBounds(188, 25, 84, 24);
            bUpdateP.SetBounds(276, 25, 80, 24);
            bReset.SetBounds(360, 25, 108, 24);
            txtPreset.SetBounds(16, 52, 240, 24);
            bSaveP.SetBounds(260, 51, 88, 24);
            bDeleteP.SetBounds(352, 51, 116, 24);
            lPresetStatus.SetBounds(16, 78, 452, 18);

            foreach (SliderRow r in sliderRows)
            {
                int capW = 168;
                r.Cap.SetBounds(16, r.Py - 2, capW, 24);
                int rstX = colW - 10 - 88;
                r.Rst.SetBounds(rstX, r.Py - 2, 88, 26);
                int valW = 54;
                int valX = rstX - 6 - valW;
                r.Val.SetBounds(valX, r.Py - 2, valW, 24);
                int tbX = 16 + capW + 8;
                int tbW = Math.Max(60, valX - 8 - tbX);
                r.Tb.SetBounds(tbX, r.Py - 4, tbW, 30);
            }

            int fy = y0 + 416 + 4;
            int btnW = (totalW - 8) / 2;
            int rightBtnX = 16 + btnW + 8;
            bWall.SetBounds(16, fy, btnW, 40); bExit.SetBounds(rightBtnX, fy, btnW, 40);
        }

        Font GetScaledFont(Font f, double s)
        {
            float sz = (float)Math.Round(f.SizeInPoints * s, 2);
            if (sz < 3f) sz = 3f;
            string key = f.Name + "|" + f.Style + "|" + sz.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            Font res;
            if (!fontCache.TryGetValue(key, out res))
            {
                res = new Font(f.Name, sz, f.Style, GraphicsUnit.Point);
                fontCache[key] = res;
            }
            return res;
        }

        void DoLayout()
        {
            if (layingOut || page == null || designBounds.Count == 0) return;
            int W = page.ClientSize.Width, H = page.ClientSize.Height;
            if (W < 100 || H < 100) return;
            layingOut = true;
            page.SuspendLayout();
            try
            {
                double s = Math.Min(W / (double)DESIGN_W, H / (double)DESIGN_H);
                if (s <= 0) s = 0.1;
                s = Math.Round(s, 3);
                int offX = Math.Max(0, (int)Math.Round((W - DESIGN_W * s) / 2.0));
                int offY = Math.Max(0, (int)Math.Round((H - DESIGN_H * s) / 2.0));
                foreach (KeyValuePair<Control, Rectangle> kv in designBounds)
                {
                    Control c = kv.Key;
                    Rectangle r = kv.Value;
                    bool top = (c.Parent == page);
                    int x = (top ? offX : 0) + (int)Math.Round(r.X * s);
                    int y = (top ? offY : 0) + (int)Math.Round(r.Y * s);
                    c.Font = GetScaledFont(baseFonts[c], s);
                    if (autoSizeMap[c])
                    {
                        c.Location = new Point(x, y);
                        if (c is ComboBox || c is TextBox) c.Width = Math.Max(20, (int)Math.Round(r.Width * s));
                    }
                    else c.SetBounds(x, y, Math.Max(1, (int)Math.Round(r.Width * s)), Math.Max(1, (int)Math.Round(r.Height * s)));
                }
            }
            catch { }
            finally { page.ResumeLayout(); layingOut = false; }
        }

        Panel Section(string title, int height)
        {
            Panel p = new Panel();
            p.Size = new Size(588, height);
            p.BackColor = card;
            p.BorderStyle = BorderStyle.FixedSingle;
            Label l = new Label();
            l.Text = title;
            l.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            l.ForeColor = accent;
            l.AutoSize = true;
            l.Location = new Point(14, 8);
            p.Controls.Add(l);
            secTitles[p] = l;
            page.Controls.Add(p);
            return p;
        }

        Button MakeBtn(Panel parent, string text, int x, int py, int w, int h)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, py);
            b.Size = new Size(w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = cardBorder;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 38, 44);
            b.BackColor = card;
            b.ForeColor = accent;
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            b.TabStop = false;
            if (parent != null) parent.Controls.Add(b); else page.Controls.Add(b);
            return b;
        }

        CheckBox AddCheck(Panel p, string text, int x, int py)
        {
            CheckBox c = new CheckBox();
            c.Text = text;
            c.Location = new Point(x, py);
            c.AutoSize = true;
            c.ForeColor = textC;
            c.TabStop = false;
            p.Controls.Add(c);
            return c;
        }

        TrackBar AddSlider(Panel p, string caption, int py, int min, int max, int paramIdx, out Label valLabel)
        {
            Label cap = new Label();
            cap.Text = caption;
            cap.Location = new Point(16, py - 2);
            cap.Size = new Size(185, 24);
            cap.ForeColor = textC;
            cap.TextAlign = ContentAlignment.MiddleLeft;
            p.Controls.Add(cap);

            Label val = new Label();
            val.Text = "100%";
            val.Location = new Point(420, py - 2);
            val.Size = new Size(62, 24);
            val.ForeColor = accent;
            val.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            val.TextAlign = ContentAlignment.MiddleRight;
            p.Controls.Add(val);

            TrackBar tb = new TrackBar();
            tb.Minimum = min;
            tb.Maximum = max;
            tb.TickStyle = TickStyle.None;
            tb.AutoSize = false;
            tb.Location = new Point(202, py - 4);
            tb.Size = new Size(214, 30);
            tb.BackColor = card;
            tb.SmallChange = 1;
            tb.LargeChange = 5;
            tb.TabStop = false;
            p.Controls.Add(tb);

            int idx = paramIdx;
            Button rst = new MiniResetButton();
            rst.Text = "сброс";
            rst.Location = new Point(484, py - 1);
            rst.Size = new Size(88, 26);
            rst.Font = new Font("Segoe UI", 9f);
            rst.Click += delegate { ResetParam(idx); };
            p.Controls.Add(rst);

            SliderRow row = new SliderRow();
            row.Py = py; row.Idx = paramIdx; row.Cap = cap; row.Val = val; row.Tb = tb; row.Rst = rst;
            sliderRows.Add(row);

            valLabel = val;
            return tb;
        }

        string ThemeName(int i) { return State.English ? ThemeNamesEn[i] : ThemeNames[i]; }

        void SetLanguage(bool en)
        {
            if (State.English != en) { State.English = en; State.Save(); }
            ApplyLanguage();
            RefreshUi();
        }

        void ApplyLanguage()
        {
            Text = State.T("ASCII EYE — НАСТРОЙКИ", "ASCII EYE — SETTINGS");
            lAuthor.Text = "";
            if (secTitles.ContainsKey(pTheme)) secTitles[pTheme].Text = State.T("ТЕМА", "THEME");
            if (secTitles.ContainsKey(pSize)) secTitles[pSize].Text = State.T("РАЗМЕРЫ И ФОРМА", "SIZE & SHAPE");
            if (secTitles.ContainsKey(pLook)) secTitles[pLook].Text = State.T("КАРТИНКА", "IMAGE");
            if (secTitles.ContainsKey(pSmooth)) secTitles[pSmooth].Text = State.T("ДВИЖЕНИЕ И ПЛАВНОСТЬ", "MOTION & SMOOTHNESS");
            if (secTitles.ContainsKey(pBeh)) secTitles[pBeh].Text = State.T("ПОВЕДЕНИЕ", "BEHAVIOR");
            if (secTitles.ContainsKey(pPre)) secTitles[pPre].Text = State.T("ПРЕСЕТЫ И СБРОС", "PRESETS & RESET");
            if (secTitles.ContainsKey(pPhotoMain)) secTitles[pPhotoMain].Text = State.T("ПОЛЬЗОВАТЕЛЬСКИЕ ОБОИ — ASCII", "CUSTOM PHOTO WALLPAPERS — ASCII");
            if (secTitles.ContainsKey(pPhotoLook)) secTitles[pPhotoLook].Text = State.T("НАСТРОЙКИ ФОТО-ОБОЕВ", "PHOTO WALLPAPER SETTINGS");
            if (secTitles.ContainsKey(pPhotoThemes)) secTitles[pPhotoThemes].Text = State.T("ТЕМА ДЛЯ ФОТО-ОБОЕВ", "PHOTO WALLPAPER THEME");
            if (secTitles.ContainsKey(pPhotoSaved)) secTitles[pPhotoSaved].Text = State.T("СОХРАНЁННЫЕ ОБОИ", "SAVED WALLPAPERS");
            bPhotoOwnColor.Text = State.T("СВОЙ ЦВЕТ", "CUSTOM COLOR");
            bPhotoFromPhoto.Text = State.T("ОТ ФОТО", "FROM PHOTO");
            bTabEye.Text = State.T("ГЛАЗ", "EYE");
            bTabPhoto.Text = State.T("МОИ ОБОИ", "MY WALLPAPERS");
            bPhotoLoad.Text = State.T("ЗАГРУЗИТЬ ФОТО / GIF", "UPLOAD PHOTO / GIF");
            bPhotoClear.Text = State.T("УБРАТЬ С ОБОЕВ", "REMOVE FROM WALLPAPER");
            cbPhotoAnim.Text = State.T("Анимация фото / GIF", "Animate photo / GIF");
            bOpenGallery.Text = State.T("ГАЛЕРЕЯ…", "GALLERY…");
            lPhotoHint.Text = State.T("Фото и GIF сохраняются в галерее и проигрываются в ASCII. Выберите и нажмите «СДЕЛАТЬ ОБОЯМИ».", "Photos and GIFs are saved to the gallery and played in ASCII. Select one and press SET AS WALLPAPER.");
            lPhotoLookHint.Text = State.T("Настройки действуют только на пользовательские обои. Для фото анимация меняет символы, для GIF — проигрывает кадры (снимите галочку, чтобы заморозить).", "These settings affect custom wallpaper only. For photos animation changes characters; for GIFs it plays frames (uncheck to freeze).");
            foreach (SliderRow r in sliderRows)
            {
                if (r.Idx >= 0 && r.Idx < CapRu.Length) r.Cap.Text = State.English ? CapEn[r.Idx] : CapRu[r.Idx];
                r.Rst.Text = State.T("сброс", "reset");
            }
            cbFollow.Text = State.T("Следить за мышкой", "Follow mouse");
            cbAuto.Text = State.T("Авто-движение взгляда", "Auto gaze movement");
            cbPart.Text = State.T("Частицы", "Particles");
            cbScan.Text = State.T("Скан-линии", "Scanlines");
            cbHud.Text = State.T("Подписи HUD", "HUD labels");
            cbPause.Text = State.T("Пауза", "Paused");
            cbTop.Text = State.T("Поверх всех окон", "Always on top");
            cbStart.Text = State.T("Запуск с Windows", "Start with Windows");
            cbTint.Text = State.T("Панель задач под цвет глаза", "Match taskbar to eye color");
            bApplyP.Text = State.T("Применить", "Apply");
            bUpdateP.Text = State.T("Обновить", "Update");
            bReset.Text = State.T("СБРОС ВСЁ", "RESET ALL");
            bSaveP.Text = State.T("Сохранить", "Save");
            bDeleteP.Text = State.T("Удалить", "Delete");
            bExit.Text = State.T("ВЫХОД", "EXIT");
            for (int i = 0; i < 8; i++) { tBtns[i].Text = ThemeName(i); pThemes[i].Text = ThemeName(i); }
            bool en = State.English;
            bLangEn.BackColor = en ? Color.FromArgb(42, 42, 48) : card;
            bLangEn.FlatAppearance.BorderColor = en ? accent : cardBorder;
            bLangEn.FlatAppearance.BorderSize = en ? 2 : 1;
            bLangRu.BackColor = !en ? Color.FromArgb(42, 42, 48) : card;
            bLangRu.FlatAppearance.BorderColor = !en ? accent : cardBorder;
            bLangRu.FlatAppearance.BorderSize = !en ? 2 : 1;
            RefreshTabButtons();
            ApplyHeaderTexts();
        }

        void ApplyHeaderTexts()
        {
            if (photoTab)
            {
                lblHead.Text = State.T("МОИ ОБОИ — ASCII", "MY WALLPAPERS — ASCII");
                lblSub.Text = State.T("Загружайте фото и GIF-анимации, выбирайте из сохранённых и настраивайте обои", "Upload photos and animated GIFs, pick saved ones and tune wallpaper");
                bWall.Text = State.T("СДЕЛАТЬ ОБОЯМИ", "SET AS WALLPAPER");
            }
            else
            {
                lblHead.Text = State.T("НАСТРОЙКИ ГЛАЗА", "EYE SETTINGS");
                lblSub.Text = State.T("Меняй любой параметр — изменения сразу применяются на обоях", "Change any parameter — changes apply to the wallpaper immediately");
                bWall.Text = State.T("ПОСТАВИТЬ ГЛАЗ НА ОБОИ", "PUT EYE ON WALLPAPER");
            }
        }

        void RefreshTabButtons()
        {
            if (bTabEye == null || bTabPhoto == null) return;
            bTabEye.BackColor = !photoTab ? Color.FromArgb(42, 42, 48) : card;
            bTabEye.FlatAppearance.BorderColor = !photoTab ? accent : cardBorder;
            bTabEye.FlatAppearance.BorderSize = !photoTab ? 2 : 1;
            bTabPhoto.BackColor = photoTab ? Color.FromArgb(42, 42, 48) : card;
            bTabPhoto.FlatAppearance.BorderColor = photoTab ? accent : cardBorder;
            bTabPhoto.FlatAppearance.BorderSize = photoTab ? 2 : 1;
        }

        void ApplyTabVisibility()
        {
            bool p = photoTab;
            pTheme.Visible = !p; pSize.Visible = !p; pLook.Visible = !p;
            pSmooth.Visible = !p; pBeh.Visible = !p; pPre.Visible = !p;
            pPhotoMain.Visible = p; pPhotoLook.Visible = p; pPhotoThemes.Visible = p; pPhotoSaved.Visible = p;
        }

        void SetTab(bool p)
        {
            photoTab = p;
            ApplyTabVisibility();
            ApplyHeaderTexts();
            RefreshTabButtons();
            if (p) RefreshUi();
        }

        void ResetParam(int idx)
        {
            if (idx == 0) State.EyeSize = 1.0;
            else if (idx == 1) State.IrisSize = 1.0;
            else if (idx == 2) State.PupilSize = 1.0;
            else if (idx == 3) State.TiltDeg = 9.2;
            else if (idx == 4) State.GazeRange = 1.0;
            else if (idx == 5) State.Density = 1.0;
            else if (idx == 6) State.Brightness = 1.0;
            else if (idx == 7) State.Fps = 30;
            else if (idx == 8) State.Smooth = 1.0;
            else if (idx == 9) State.BlinkIntensity = 1.0;
            else if (idx == 10) State.PhotoDensity = 1.0;
            else if (idx == 11) State.PhotoBrightness = 1.0;
            State.Save();
            RefreshUi();
        }

        void SetTheme(int k) { State.ThemeIdx = k; State.Save(); RefreshUi(); }

        void SetPhotoTheme(int k)
        {
            State.PhotoThemeIdx = k;
            State.PhotoCustomColor = false;
            State.Save();
            RefreshUi();
        }

        void PickCustomPhotoColor()
        {
            Color initial = Color.FromArgb(150, 180, 210);
            try
            {
                if (State.PhotoCustomArgb != 0)
                {
                    int c = State.PhotoCustomArgb;
                    initial = Color.FromArgb(255, (c >> 16) & 255, (c >> 8) & 255, c & 255);
                }
                else if (State.PhotoAutoAccentArgb != 0) initial = Color.FromArgb(State.PhotoAutoAccentArgb);
            }
            catch { }
            int originalColor = State.PhotoCustomArgb;
            bool originalCustom = State.PhotoCustomColor;
            Color pendingColor = Color.Empty;
            using (ColorPickerForm dlg = new ColorPickerForm(initial))
            {
                Timer previewTimer = new Timer();
                previewTimer.Interval = 35;
                previewTimer.Tick += delegate
                {
                    previewTimer.Stop();
                    if (pendingColor.IsEmpty) return;
                    State.PhotoCustomColor = true;
                    State.PhotoCustomArgb = pendingColor.ToArgb();
                    State.Save();
                    pendingColor = Color.Empty;
                };
                dlg.ColorChanged += delegate(Color c)
                {
                    pendingColor = c;
                    if (!previewTimer.Enabled) previewTimer.Start();
                };
                DialogResult dr = dlg.ShowDialog(this);
                previewTimer.Stop();
                previewTimer.Dispose();
                if (dr == DialogResult.OK)
                {
                    State.PhotoCustomColor = true;
                    State.PhotoCustomArgb = dlg.SelectedColor.ToArgb();
                    State.Save();
                    RefreshUi();
                }
                else
                {
                    if (State.PhotoCustomColor != originalCustom || State.PhotoCustomArgb != originalColor)
                    {
                        State.PhotoCustomColor = originalCustom;
                        State.PhotoCustomArgb = originalColor;
                        State.Save();
                    }
                    RefreshUi();
                }
            }
        }

        void PickPhoto()
        {
            try
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Title = State.T("Выберите фото или GIF для ASCII-обоев", "Choose a photo or GIF for ASCII wallpaper");
                    dlg.Filter = State.T("Изображения и GIF", "Images and GIF") + "|*.gif;*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff|" + State.T("Все файлы", "All files") + "|*.*";
                    dlg.Multiselect = false;
                    dlg.CheckFileExists = true;
                    dlg.RestoreDirectory = true;
                    if (!string.IsNullOrEmpty(State.PhotoPath) && System.IO.File.Exists(State.PhotoPath))
                    {
                        string dir = System.IO.Path.GetDirectoryName(State.PhotoPath);
                        if (!string.IsNullOrEmpty(dir) && System.IO.Directory.Exists(dir)) dlg.InitialDirectory = dir;
                    }
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        string saved = State.ImportPhotoToLibrary(dlg.FileName);
                        if (!string.IsNullOrEmpty(saved))
                        {
                            savedSelectedPath = saved;
                            savedWheelKey = "";
                            State.Save();
                            RefreshUi();
                        }
                    }
                }
            }
            catch { }
        }

        void ClearPhoto()
        {
            if (!string.IsNullOrEmpty(State.PhotoPath))
            {
                State.PhotoPath = "";
                State.Save();
                RefreshUi();
            }
        }

        void SetEyeWallpaper()
        {
            State.PhotoPath = "";
            State.Save();
            RefreshUi();
            if (State.Ctx != null && !State.WallpaperMode) State.Ctx.SwitchMode(true);
        }

        void OpenGallery()
        {
            using (PhotoGalleryForm gf = new PhotoGalleryForm())
            {
                gf.ShowDialog(this);
            }
            savedWheelKey = "";
            if (!string.IsNullOrEmpty(State.PhotoPath) && System.IO.File.Exists(State.PhotoPath)) savedSelectedPath = State.PhotoPath;
            RefreshUi();
        }

        static bool SamePath(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            try { return string.Equals(System.IO.Path.GetFullPath(a), System.IO.Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase); }
            catch { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        }

        static bool ContainsPath(List<string> list, string p)
        {
            for (int i = 0; i < list.Count; i++) if (SamePath(list[i], p)) return true;
            return false;
        }

        void RefreshSavedWheel()
        {
            List<string> valid = new List<string>();
            foreach (string p in State.PhotoLibrary)
                if (System.IO.File.Exists(p)) valid.Add(p);
            string key = string.Join("|", valid.ToArray());
            if (key != savedWheelKey)
            {
                savedWheelKey = key;
                if (string.IsNullOrEmpty(savedSelectedPath) || !System.IO.File.Exists(savedSelectedPath) || !ContainsPath(valid, savedSelectedPath))
                {
                    string pick = "";
                    if (!string.IsNullOrEmpty(State.PhotoPath) && System.IO.File.Exists(State.PhotoPath) && ContainsPath(valid, State.PhotoPath)) pick = State.PhotoPath;
                    else if (valid.Count > 0) pick = valid[valid.Count - 1];
                    savedSelectedPath = pick;
                }
                savedWheel.SetPaths(valid, savedSelectedPath);
            }
            int sel = -1;
            for (int i = 0; i < savedWheel.Paths.Count; i++)
                if (SamePath(savedWheel.Paths[i], savedSelectedPath)) { sel = i; break; }
            if (sel < 0 && savedWheel.Paths.Count == 0) savedSelectedPath = "";
            savedWheel.SelectedIndex = sel;
        }

        void UpdateSavedInfo()
        {
            int count = 0;
            for (int i = 0; i < State.PhotoLibrary.Count; i++)
                if (System.IO.File.Exists(State.PhotoLibrary[i])) count++;
            if (count == 0)
            {
                lSavedInfo.Text = State.T("Нет сохранённых фото — загрузите фото", "No saved photos — upload a photo");
                lSavedInfo.ForeColor = dimC;
            }
            else
            {
                lSavedInfo.Text = string.Format(State.T("Сохранено: {0} · выберите фото и нажмите «СДЕЛАТЬ ОБОЯМИ»", "Saved: {0} · select a photo and press SET AS WALLPAPER"), count);
                lSavedInfo.ForeColor = textC;
            }
        }

        void ApplyPhotoWallpaper()
        {
            string p = savedSelectedPath;
            if (!string.IsNullOrEmpty(p) && System.IO.File.Exists(p))
            {
                State.PhotoPath = p;
            }
            else if (string.IsNullOrEmpty(State.PhotoPath) || !System.IO.File.Exists(State.PhotoPath))
            {
                MessageBox.Show(State.T("Выберите сохранённое фото в колесе", "Choose a saved photo in the wheel first"), "ASCII EYE");
                return;
            }
            State.Save();
            RefreshUi();
            if (State.Ctx != null && !State.WallpaperMode) State.Ctx.SwitchMode(true);
        }

        static Color BlendColor(Color a, Color b, double t)
        {
            t = t < 0 ? 0 : (t > 1 ? 1 : t);
            return Color.FromArgb((int)Math.Round(a.R + (b.R - a.R) * t), (int)Math.Round(a.G + (b.G - a.G) * t), (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        void RefreshUi()
        {
            loading = true;
            tbEye.Value = ClampI((int)Math.Round(State.EyeSize * 100), tbEye.Minimum, tbEye.Maximum);
            tbIris.Value = ClampI((int)Math.Round(State.IrisSize * 100), tbIris.Minimum, tbIris.Maximum);
            tbPupil.Value = ClampI((int)Math.Round(State.PupilSize * 100), tbPupil.Minimum, tbPupil.Maximum);
            tbTilt.Value = ClampI((int)Math.Round(State.TiltDeg * 10), tbTilt.Minimum, tbTilt.Maximum);
            tbGaze.Value = ClampI((int)Math.Round(State.GazeRange * 100), tbGaze.Minimum, tbGaze.Maximum);
            tbDens.Value = ClampI((int)Math.Round(State.Density * 100), tbDens.Minimum, tbDens.Maximum);
            tbBright.Value = ClampI((int)Math.Round(State.Brightness * 100), tbBright.Minimum, tbBright.Maximum);
            tbFps.Value = ClampI(State.Fps, tbFps.Minimum, tbFps.Maximum);
            tbSmooth.Value = ClampI((int)Math.Round(State.Smooth * 100), tbSmooth.Minimum, tbSmooth.Maximum);
            tbBlink.Value = ClampI((int)Math.Round(State.BlinkIntensity * 100), tbBlink.Minimum, tbBlink.Maximum);
            tbPhotoDens.Value = ClampI((int)Math.Round(State.PhotoDensity * 100), tbPhotoDens.Minimum, tbPhotoDens.Maximum);
            tbPhotoBright.Value = ClampI((int)Math.Round(State.PhotoBrightness * 100), tbPhotoBright.Minimum, tbPhotoBright.Maximum);
            lEye.Text = tbEye.Value + "%"; lIris.Text = tbIris.Value + "%"; lPupil.Text = tbPupil.Value + "%";
            lTilt.Text = State.TiltDeg.ToString("0.0") + "°"; lGaze.Text = tbGaze.Value + "%";
            lDens.Text = tbDens.Value + "%"; lBright.Text = tbBright.Value + "%";
            lFps.Text = tbFps.Value + " FPS"; lSmooth.Text = tbSmooth.Value + "%"; lBlink.Text = tbBlink.Value + "%";
            lPhotoDens.Text = tbPhotoDens.Value + "%"; lPhotoBright.Text = tbPhotoBright.Value + "%";
            cbFollow.Checked = State.FollowMouse; cbAuto.Checked = State.AutoSaccade; cbPart.Checked = State.Particles;
            cbScan.Checked = State.Scanlines; cbHud.Checked = State.ShowHud; cbPause.Checked = State.Paused; cbTop.Checked = State.TopMost; cbTint.Checked = State.TaskbarTint;
            cbStart.Checked = State.Ctx != null && State.Ctx.IsAutoStart();
            cbPhotoAnim.Checked = State.PhotoAnimate;
            string photoPath = State.PhotoPath ?? "";
            bool hasPhoto = photoPath.Length > 0;
            bool photoExists = hasPhoto && System.IO.File.Exists(photoPath);
            bPhotoClear.Enabled = hasPhoto;
            if (!hasPhoto)
            {
                lPhotoInfo.Text = State.T("Фото не выбрано — на обоях классический глаз", "No photo selected — classic eye wallpaper");
                lPhotoInfo.ForeColor = dimC;
            }
            else if (!photoExists)
            {
                lPhotoInfo.Text = State.T("Файл не найден: ", "File not found: ") + System.IO.Path.GetFileName(photoPath);
                lPhotoInfo.ForeColor = Color.FromArgb(230, 150, 150);
            }
            else
            {
                string activeName = System.IO.Path.GetFileName(photoPath);
                if (activeName.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)) activeName += " (GIF)";
                lPhotoInfo.Text = State.T("На обоях: ", "Wallpaper: ") + activeName;
                lPhotoInfo.ForeColor = accent;
            }
            RefreshSavedWheel();
            UpdateSavedInfo();
            RefreshTabButtons();
            for (int i = 0; i < 8; i++)
            {
                bool on = State.ThemeIdx == i;
                tBtns[i].Text = ThemeName(i);
                tBtns[i].BackColor = on ? Color.FromArgb(42, 42, 48) : card;
                tBtns[i].FlatAppearance.BorderColor = on ? ThemeCols[i] : cardBorder;
                tBtns[i].FlatAppearance.BorderSize = on ? 2 : 1;
                bool onPhoto = !State.PhotoCustomColor && State.PhotoThemeIdx == i;
                pThemes[i].Text = ThemeName(i);
                pThemes[i].BackColor = onPhoto ? Color.FromArgb(42, 42, 48) : card;
                pThemes[i].FlatAppearance.BorderColor = onPhoto ? ThemeCols[i] : cardBorder;
                pThemes[i].FlatAppearance.BorderSize = onPhoto ? 2 : 1;
            }
            bool ownColor = State.PhotoCustomColor && State.PhotoCustomArgb != 0;
            if (ownColor)
            {
                int ca = State.PhotoCustomArgb;
                Color chosen = Color.FromArgb(255, (ca >> 16) & 255, (ca >> 8) & 255, ca & 255);
                bPhotoOwnColor.BackColor = chosen;
                double lum = 0.2126 * chosen.R + 0.7152 * chosen.G + 0.0722 * chosen.B;
                bPhotoOwnColor.ForeColor = lum > 145 ? Color.Black : Color.White;
                bPhotoOwnColor.FlatAppearance.BorderColor = accent;
                bPhotoOwnColor.FlatAppearance.BorderSize = 2;
            }
            else
            {
                bPhotoOwnColor.BackColor = card;
                bPhotoOwnColor.ForeColor = accent;
                bPhotoOwnColor.FlatAppearance.BorderColor = cardBorder;
                bPhotoOwnColor.FlatAppearance.BorderSize = 1;
            }
            bool fromPhotoMode = State.PhotoCustomColor && State.PhotoCustomArgb == 0;
            bPhotoFromPhoto.BackColor = fromPhotoMode ? Color.FromArgb(42, 42, 48) : card;
            bPhotoFromPhoto.ForeColor = accent;
            bPhotoFromPhoto.FlatAppearance.BorderColor = fromPhotoMode ? accent : cardBorder;
            bPhotoFromPhoto.FlatAppearance.BorderSize = fromPhotoMode ? 2 : 1;
            loading = false;
        }

        static int ClampI(int v, int a, int b) { return v < a ? a : (v > b ? b : v); }

        void ResetDefaults()
        {
            State.ThemeIdx = 0; State.Particles = true; State.Scanlines = true; State.ShowHud = true; State.AutoSaccade = true; State.Paused = false; State.TopMost = false;
            State.Density = 1.0; State.EyeSize = 1.0; State.PupilSize = 1.0; State.IrisSize = 1.0; State.Brightness = 1.0; State.TiltDeg = 9.2; State.FollowMouse = true; State.GazeRange = 1.0; State.TaskbarTint = true;
            State.Fps = 30; State.Smooth = 1.0; State.BlinkIntensity = 1.0;
            State.PhotoAnimate = true; State.PhotoDensity = 1.0; State.PhotoBrightness = 1.0;
            State.PhotoThemeIdx = 0; State.PhotoCustomColor = false; State.PhotoCustomArgb = 0;
            State.Save(); RefreshUi();
        }

        static string PresetPath { get { return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsciiEye", "presets.txt"); } }
        static string Inv(double v) { return v.ToString(System.Globalization.CultureInfo.InvariantCulture); }

        static string PresetLine(string name)
        {
            return name + "|" + State.ThemeIdx + "|" + Inv(State.EyeSize) + "|" + Inv(State.IrisSize) + "|" + Inv(State.PupilSize) + "|" + Inv(State.Density) + "|" + Inv(State.Brightness) + "|" + Inv(State.TiltDeg) + "|" + (State.Particles ? 1 : 0) + "|" + (State.Scanlines ? 1 : 0) + "|" + (State.ShowHud ? 1 : 0) + "|" + (State.AutoSaccade ? 1 : 0) + "|" + (State.FollowMouse ? 1 : 0) + "|" + State.Fps + "|" + Inv(State.Smooth) + "|" + Inv(State.BlinkIntensity);
        }

        void LoadPresetNames()
        {
            cbPreset.Items.Clear();
            try { if (System.IO.File.Exists(PresetPath)) foreach (string line in System.IO.File.ReadAllLines(PresetPath)) { int i = line.IndexOf('|'); if (i > 0) cbPreset.Items.Add(line.Substring(0, i)); } } catch { }
            if (cbPreset.Items.Count > 0) cbPreset.SelectedIndex = 0;
        }

        void SetPresetStatus(string text)
        {
            if (lPresetStatus == null) return;
            lPresetStatus.ForeColor = accent;
            lPresetStatus.Text = text;
        }

        bool WritePreset(string name)
        {
            try
            {
                List<string> lines = new List<string>();
                string nl = PresetLine(name); bool replaced = false;
                if (System.IO.File.Exists(PresetPath)) foreach (string line in System.IO.File.ReadAllLines(PresetPath)) { int i = line.IndexOf('|'); if (i <= 0) continue; if (line.Substring(0, i) == name) { lines.Add(nl); replaced = true; } else lines.Add(line); }
                if (!replaced) lines.Add(nl);
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PresetPath));
                System.IO.File.WriteAllLines(PresetPath, lines.ToArray());
                LoadPresetNames();
                int idx = cbPreset.Items.IndexOf(name); if (idx >= 0) cbPreset.SelectedIndex = idx;
                return true;
            }
            catch { return false; }
        }

        void SavePreset(string raw)
        {
            string name = (raw ?? "").Trim().Replace("|", " ");
            if (name.Length == 0)
            {
                string sel = cbPreset.SelectedItem as string;
                if (sel != null) name = sel.Trim().Replace("|", " ");
            }
            if (name.Length == 0) { MessageBox.Show(State.T("Введите название пресета", "Enter preset name"), "ASCII EYE"); return; }
            if (!WritePreset(name)) { MessageBox.Show(State.T("Не удалось сохранить пресет", "Failed to save preset"), "ASCII EYE"); return; }
            txtPreset.Text = name;
            SetPresetStatus(State.T("Сохранено: ", "Saved: ") + name);
        }

        void UpdatePreset()
        {
            string name = cbPreset.SelectedItem as string;
            if (name == null) { MessageBox.Show(State.T("Сначала выберите пресет в списке", "Select a preset from the list first"), "ASCII EYE"); return; }
            if (!WritePreset(name)) { MessageBox.Show(State.T("Не удалось обновить пресет", "Failed to update preset"), "ASCII EYE"); return; }
            txtPreset.Text = name;
            SetPresetStatus(State.T("Обновлено: ", "Updated: ") + name);
        }

        void DeletePreset()
        {
            string name = cbPreset.SelectedItem as string;
            if (name == null) { MessageBox.Show(State.T("Сначала выберите пресет в списке", "Select a preset from the list first"), "ASCII EYE"); return; }
            string q = State.English ? ("Delete preset \"" + name + "\"?") : ("Удалить пресет «" + name + "»?");
            if (MessageBox.Show(q, "ASCII EYE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                List<string> lines = new List<string>();
                if (System.IO.File.Exists(PresetPath))
                    foreach (string line in System.IO.File.ReadAllLines(PresetPath))
                    {
                        int i = line.IndexOf('|');
                        if (i <= 0) continue;
                        if (line.Substring(0, i) != name) lines.Add(line);
                    }
                System.IO.File.WriteAllLines(PresetPath, lines.ToArray());
            }
            catch { MessageBox.Show(State.T("Не удалось удалить пресет", "Failed to delete preset"), "ASCII EYE"); return; }
            LoadPresetNames();
            if (cbPreset.Items.Count == 0) txtPreset.Text = "";
            SetPresetStatus(State.T("Удалено: ", "Deleted: ") + name);
        }

        void ApplyPreset()
        {
            string name = cbPreset.SelectedItem as string; if (name == null) return;
            try
            {
                if (!System.IO.File.Exists(PresetPath)) return;
                foreach (string line in System.IO.File.ReadAllLines(PresetPath))
                {
                    string[] f = line.Split('|');
                    if (f.Length < 13 || f[0] != name) continue;
                    int ti; if (int.TryParse(f[1], out ti)) State.ThemeIdx = Math.Max(0, Math.Min(7, ti));
                    double dd; var inv = System.Globalization.CultureInfo.InvariantCulture;
                    if (double.TryParse(f[2], System.Globalization.NumberStyles.Float, inv, out dd)) State.EyeSize = dd;
                    if (double.TryParse(f[3], System.Globalization.NumberStyles.Float, inv, out dd)) State.IrisSize = dd;
                    if (double.TryParse(f[4], System.Globalization.NumberStyles.Float, inv, out dd)) State.PupilSize = dd;
                    if (double.TryParse(f[5], System.Globalization.NumberStyles.Float, inv, out dd)) State.Density = Math.Max(State.DensityMin, Math.Min(State.DensityMax, dd));
                    if (double.TryParse(f[6], System.Globalization.NumberStyles.Float, inv, out dd)) State.Brightness = dd;
                    if (double.TryParse(f[7], System.Globalization.NumberStyles.Float, inv, out dd)) State.TiltDeg = dd;
                    State.Particles = f[8] == "1"; State.Scanlines = f[9] == "1"; State.ShowHud = f[10] == "1"; State.AutoSaccade = f[11] == "1"; State.FollowMouse = f[12] == "1";
                    if (f.Length >= 15)
                    {
                        int fi; if (int.TryParse(f[13], out fi)) State.Fps = Math.Max(15, Math.Min(120, fi));
                        if (double.TryParse(f[14], System.Globalization.NumberStyles.Float, inv, out dd)) State.Smooth = Math.Max(0.4, Math.Min(2.5, dd));
                    }
                    if (f.Length >= 16)
                    {
                        if (double.TryParse(f[15], System.Globalization.NumberStyles.Float, inv, out dd)) State.BlinkIntensity = Math.Max(0, Math.Min(2.0, dd));
                    }
                    State.Save(); RefreshUi(); txtPreset.Text = name; SetPresetStatus(State.T("Применено: ", "Applied: ") + name); break;
                }
            }
            catch { }
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { int v = 1; DwmSetWindowAttribute(Handle, 20, ref v, 4); } catch { }
            try { int v2 = 1; DwmSetWindowAttribute(Handle, 19, ref v2, 4); } catch { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (refresh != null) { refresh.Stop(); refresh.Dispose(); }
            foreach (Font f in fontCache.Values) { try { f.Dispose(); } catch { } }
            fontCache.Clear();
            base.OnFormClosed(e);
        }
    }

    sealed class PhotoThumbWheel : Control
    {
        public readonly List<string> Paths = new List<string>();
        readonly Dictionary<string, Bitmap> thumbs = new Dictionary<string, Bitmap>();
        int scrollY;
        int selectedIndex = -1;
        const int Pad = 6, Gap = 6, Cols = 3, ImgH = 68, LabelH = 16;
        public event EventHandler SelectionChanged;
        public event EventHandler ItemActivated;

        public PhotoThumbWheel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(5, 5, 7);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public int SelectedIndex
        {
            get { return selectedIndex; }
            set { if (selectedIndex != value) { selectedIndex = value; Invalidate(); } }
        }

        static bool Same(string a, string b)
        {
            try { return string.Equals(System.IO.Path.GetFullPath(a), System.IO.Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase); }
            catch { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        }

        public void SetPaths(List<string> paths, string selectedPath)
        {
            List<string> remove = new List<string>();
            foreach (string k in thumbs.Keys)
            {
                bool found = false;
                for (int i = 0; i < paths.Count; i++) if (Same(paths[i], k)) { found = true; break; }
                if (!found) remove.Add(k);
            }
            for (int i = 0; i < remove.Count; i++) { try { thumbs[remove[i]].Dispose(); } catch { } thumbs.Remove(remove[i]); }
            Paths.Clear();
            Paths.AddRange(paths);
            selectedIndex = -1;
            if (!string.IsNullOrEmpty(selectedPath))
                for (int i = 0; i < Paths.Count; i++) if (Same(Paths[i], selectedPath)) { selectedIndex = i; break; }
            scrollY = 0;
            Invalidate();
        }

        int CellH { get { return ImgH + LabelH + 6; } }
        int CellW { get { return Math.Max(24, (ClientSize.Width - Pad * 2 - Gap * (Cols - 1)) / Cols); } }
        int ContentHeight { get { int rows = (Paths.Count + Cols - 1) / Cols; return Pad * 2 + rows * CellH; } }

        Bitmap GetThumb(string path)
        {
            Bitmap b;
            if (thumbs.TryGetValue(path, out b)) return b;
            b = State.LoadPhotoThumbnail(path, 280, 150);
            if (b != null) thumbs[path] = b;
            return b;
        }

        int HitTest(Point pt)
        {
            int cw = CellW, ch = CellH;
            for (int i = 0; i < Paths.Count; i++)
            {
                int row = i / Cols, col = i % Cols;
                int x = Pad + col * (cw + Gap);
                int y = Pad + row * ch - scrollY;
                if (pt.X >= x && pt.X < x + cw && pt.Y >= y && pt.Y < y + ch - 2) return i;
            }
            return -1;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            try { Focus(); } catch { }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (Paths.Count == 0) return;
            int max = Math.Max(0, ContentHeight - ClientSize.Height);
            if (max > 0)
            {
                scrollY -= Math.Sign(e.Delta) * 48;
                if (scrollY < 0) scrollY = 0;
                if (scrollY > max) scrollY = max;
                Invalidate();
            }
            base.OnMouseWheel(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            try { Focus(); } catch { }
            int idx = HitTest(e.Location);
            if (idx >= 0 && idx != selectedIndex)
            {
                selectedIndex = idx;
                Invalidate();
                if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            int idx = HitTest(e.Location);
            if (idx >= 0)
            {
                selectedIndex = idx;
                Invalidate();
                if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
                if (ItemActivated != null) ItemActivated(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(5, 5, 7));
            if (Paths.Count == 0)
            {
                TextRenderer.DrawText(g, State.T("Нет сохранённых фото", "No saved photos"), Font, ClientRectangle,
                    Color.FromArgb(120, 120, 128), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                return;
            }
            int cw = CellW, ch = CellH;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            for (int i = 0; i < Paths.Count; i++)
            {
                int row = i / Cols, col = i % Cols;
                int x = Pad + col * (cw + Gap);
                int y = Pad + row * ch - scrollY;
                if (y + ch < 0 || y > ClientSize.Height) continue;
                bool sel = i == selectedIndex;
                Rectangle imgR = new Rectangle(x, y, cw, ImgH);
                using (SolidBrush b = new SolidBrush(sel ? Color.FromArgb(24, 24, 30) : Color.FromArgb(11, 11, 14)))
                    g.FillRectangle(b, imgR);
                Bitmap th = GetThumb(Paths[i]);
                if (th != null)
                {
                    double s = Math.Min((imgR.Width - 4) / (double)th.Width, (imgR.Height - 4) / (double)th.Height);
                    int dw = Math.Max(1, (int)Math.Round(th.Width * s));
                    int dh = Math.Max(1, (int)Math.Round(th.Height * s));
                    g.DrawImage(th, new Rectangle(imgR.X + (imgR.Width - dw) / 2, imgR.Y + (imgR.Height - dh) / 2, dw, dh));
                }
                using (Pen p = new Pen(sel ? Color.FromArgb(232, 232, 236) : Color.FromArgb(52, 52, 58), sel ? 2f : 1f))
                    g.DrawRectangle(p, imgR.X, imgR.Y, imgR.Width - 1, imgR.Height - 1);
                Rectangle labR = new Rectangle(x, y + ImgH + 1, cw, LabelH);
                TextRenderer.DrawText(g, System.IO.Path.GetFileName(Paths[i]), Font, labR,
                    sel ? Color.White : Color.FromArgb(196, 196, 204), Color.FromArgb(5, 5, 7),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            int max = Math.Max(0, ContentHeight - ClientSize.Height);
            if (max > 0)
            {
                int trackH = Math.Max(10, ClientSize.Height - 4);
                int thumbH = Math.Max(22, (int)(trackH * (ClientSize.Height / (double)ContentHeight)));
                int ty = 2 + (int)((trackH - thumbH) * (scrollY / (double)max));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(86, 86, 96)))
                    g.FillRectangle(sb, ClientSize.Width - 5, ty, 3, thumbH);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Bitmap b in thumbs.Values) { try { b.Dispose(); } catch { } }
                thumbs.Clear();
            }
            base.Dispose(disposing);
        }
    }

    sealed class PhotoGalleryForm : Form
    {
        readonly Color bg = Color.FromArgb(2, 2, 3);
        readonly Color card = Color.FromArgb(12, 12, 14);
        readonly Color border = Color.FromArgb(60, 60, 66);
        readonly Color textC = Color.FromArgb(226, 226, 230);
        readonly Color dimC = Color.FromArgb(136, 136, 143);
        readonly Color accent = Color.FromArgb(232, 232, 236);
        FlowLayoutPanel flow;
        PictureBox preview;
        Label lName, lStatus;
        Button bApply, bDelete, bClose;
        readonly List<string> paths = new List<string>();
        readonly Dictionary<string, Bitmap> thumbs = new Dictionary<string, Bitmap>();
        readonly Dictionary<string, Panel> cards = new Dictionary<string, Panel>();
        readonly Dictionary<string, Label> cardLabels = new Dictionary<string, Label>();
        string selected;
        Bitmap previewBmp;

        public PhotoGalleryForm()
        {
            Text = State.T("СОХРАНЁННЫЕ ОБОИ — ПРЕДПРОСМОТР", "SAVED WALLPAPERS — PREVIEW");
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(880, 552);
            BackColor = bg;
            ForeColor = textC;
            Font = new Font("Segoe UI", 9.5f);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Label lTitle = new Label();
            lTitle.AutoSize = true;
            lTitle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lTitle.ForeColor = accent;
            lTitle.Location = new Point(16, 12);
            lTitle.Text = State.T("СОХРАНЁННЫЕ ОБОИ — ВЫБЕРИТЕ ФОТО", "SAVED WALLPAPERS — CHOOSE A PHOTO");
            Controls.Add(lTitle);

            flow = new FlowLayoutPanel();
            flow.Location = new Point(14, 46);
            flow.Size = new Size(336, 486);
            flow.AutoScroll = true;
            flow.BackColor = bg;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            Controls.Add(flow);

            preview = new PictureBox();
            preview.Location = new Point(366, 46);
            preview.Size = new Size(498, 340);
            preview.SizeMode = PictureBoxSizeMode.Zoom;
            preview.BackColor = Color.FromArgb(5, 5, 7);
            preview.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(preview);

            lName = new Label();
            lName.AutoSize = false;
            lName.AutoEllipsis = true;
            lName.Location = new Point(366, 394);
            lName.Size = new Size(498, 26);
            lName.ForeColor = accent;
            lName.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            Controls.Add(lName);

            lStatus = new Label();
            lStatus.AutoSize = false;
            lStatus.AutoEllipsis = true;
            lStatus.Location = new Point(366, 424);
            lStatus.Size = new Size(498, 44);
            lStatus.ForeColor = dimC;
            Controls.Add(lStatus);

            bApply = MakeBtn(State.T("ПОСТАВИТЬ", "APPLY"), 366, 484, 180, 36);
            bDelete = MakeBtn("УДАЛИТЬ", 556, 484, 144, 36);
            bDelete.ForeColor = Color.FromArgb(230, 150, 150);
            bClose = MakeBtn("ЗАКРЫТЬ", 710, 484, 154, 36);
            bApply.Click += delegate { ApplySelected(); };
            bDelete.Click += delegate { DeleteSelected(); };
            bClose.Click += delegate { Close(); };
            BuildItems();
        }

        Button MakeBtn(string text, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 38, 44);
            b.BackColor = card;
            b.ForeColor = accent;
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            b.TabStop = false;
            Controls.Add(b);
            return b;
        }

        void BuildItems()
        {
            string keep = selected;
            while (flow.Controls.Count > 0)
            {
                Control c = flow.Controls[0];
                flow.Controls.RemoveAt(0);
                c.Dispose();
            }
            foreach (Bitmap b in thumbs.Values) { try { b.Dispose(); } catch { } }
            thumbs.Clear(); cards.Clear(); cardLabels.Clear(); paths.Clear();
            foreach (string p in State.PhotoLibrary)
                if (System.IO.File.Exists(p)) paths.Add(p);
            foreach (string p in paths) AddCard(p);
            if (paths.Count == 0)
            {
                selected = null;
                SetPreview(null);
                lName.Text = State.T("Нет сохранённых фото", "No saved photos");
                lStatus.Text = State.T("Нажмите «ЗАГРУЗИТЬ ФОТО» в настройках, чтобы добавить обои.", "Click UPLOAD PHOTO in settings to add wallpapers.");
                bApply.Enabled = false;
                bDelete.Enabled = false;
                return;
            }
            string pick = keep;
            if (string.IsNullOrEmpty(pick) || !paths.Contains(pick))
                pick = (!string.IsNullOrEmpty(State.PhotoPath) && paths.Contains(State.PhotoPath)) ? State.PhotoPath : paths[0];
            Select(pick);
        }

        void AddCard(string p)
        {
            Panel panel = new Panel();
            panel.Size = new Size(304, 178);
            panel.BackColor = card;
            panel.Cursor = Cursors.Hand;
            panel.Margin = new Padding(4, 4, 4, 6);
            PictureBox pic = new PictureBox();
            pic.SetBounds(8, 8, 288, 132);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.FromArgb(5, 5, 7);
            pic.Cursor = Cursors.Hand;
            Bitmap th = State.LoadPhotoThumbnail(p, 288, 132);
            if (th != null) { thumbs[p] = th; pic.Image = th; }
            Label lab = new Label();
            lab.SetBounds(8, 144, 288, 26);
            lab.AutoEllipsis = true;
            lab.ForeColor = textC;
            lab.Font = new Font("Segoe UI", 8.5f);
            lab.Text = System.IO.Path.GetFileName(p);
            lab.Cursor = Cursors.Hand;
            pic.Click += delegate { Select(p); };
            panel.Click += delegate { Select(p); };
            lab.Click += delegate { Select(p); };
            pic.DoubleClick += delegate { Select(p); ApplySelected(); };
            panel.Controls.Add(pic);
            panel.Controls.Add(lab);
            flow.Controls.Add(panel);
            cards[p] = panel;
            cardLabels[p] = lab;
        }

        bool SamePath(string a, string b)
        {
            try { return string.Equals(System.IO.Path.GetFullPath(a), System.IO.Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase); }
            catch { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        }

        void Select(string p)
        {
            selected = p;
            bool active = !string.IsNullOrEmpty(State.PhotoPath) && SamePath(p, State.PhotoPath);
            foreach (KeyValuePair<string, Panel> kv in cards)
            {
                bool sel = SamePath(kv.Key, p);
                bool act = !string.IsNullOrEmpty(State.PhotoPath) && SamePath(kv.Key, State.PhotoPath);
                kv.Value.BackColor = sel ? Color.FromArgb(30, 30, 36) : (act ? Color.FromArgb(22, 22, 27) : card);
                Label lab;
                if (cardLabels.TryGetValue(kv.Key, out lab))
                {
                    lab.Text = (act ? "● " : "") + System.IO.Path.GetFileName(kv.Key);
                    lab.ForeColor = sel ? Color.White : (act ? accent : textC);
                }
            }
            SetPreview(p);
            lName.Text = System.IO.Path.GetFileName(p);
            lStatus.ForeColor = dimC;
            lStatus.Text = State.T("Сохранённый файл: ", "Saved file: ") + p + (active ? State.T("  ·  установлено на обои", "  ·  set as wallpaper") : "");
            bApply.Enabled = true;
            bDelete.Enabled = true;
        }

        void SetPreview(string p)
        {
            if (previewBmp != null)
            {
                preview.Image = null;
                try { previewBmp.Dispose(); } catch { }
                previewBmp = null;
            }
            if (string.IsNullOrEmpty(p)) { preview.Image = null; return; }
            previewBmp = State.LoadPhotoThumbnail(p, preview.Width, preview.Height);
            preview.Image = previewBmp;
        }

        void ApplySelected()
        {
            if (string.IsNullOrEmpty(selected)) return;
            string p = selected;
            State.PhotoPath = p;
            State.Save();
            Select(p);
            lStatus.ForeColor = accent;
            lStatus.Text = State.T("Установлено на обои: ", "Set as wallpaper: ") + System.IO.Path.GetFileName(p);
        }

        void DeleteSelected()
        {
            if (string.IsNullOrEmpty(selected)) return;
            string p = selected;
            string q = State.T("Удалить это фото из сохранённых? Если оно стоит на обоях, обои вернутся к глазу.", "Delete this saved photo? If it is active, the wallpaper returns to the eye.");
            if (MessageBox.Show(q, "ASCII EYE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            State.RemovePhotoFromLibrary(p);
            State.Save();
            selected = null;
            BuildItems();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (previewBmp != null) { try { preview.Image = null; previewBmp.Dispose(); } catch { } previewBmp = null; }
            foreach (Bitmap b in thumbs.Values) { try { b.Dispose(); } catch { } }
            thumbs.Clear();
            base.OnFormClosed(e);
        }
    }

    sealed class GradientSlider : Control
    {
        public double MaxValue = 100.0;
        double val;
        public bool Rainbow;
        Color colA = Color.Black, colB = Color.White;
        bool dragging;
        public event EventHandler ValueChanged;

        public GradientSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(12, 12, 14);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public double Value
        {
            get { return val; }
            set
            {
                double vv = Math.Max(0.0, Math.Min(MaxValue, value));
                if (Math.Abs(vv - val) > 1e-9)
                {
                    val = vv;
                    Invalidate();
                    if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
                }
            }
        }

        public void SetGradient(bool rainbow, Color a, Color b)
        {
            Rainbow = rainbow; colA = a; colB = b;
            Invalidate();
        }

        Rectangle TrackRect { get { return new Rectangle(8, Height / 2 - 6, Math.Max(1, Width - 16), 12); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush bg = new SolidBrush(BackColor)) g.FillRectangle(bg, ClientRectangle);
            Rectangle tr = TrackRect;
            using (Pen bp = new Pen(Color.FromArgb(74, 74, 82))) g.DrawRectangle(bp, tr.X - 1, tr.Y - 1, tr.Width + 1, tr.Height + 1);
            if (Rainbow)
            {
                for (int i = 0; i < tr.Width; i++)
                {
                    using (SolidBrush sb = new SolidBrush(ColorPickerForm.ColorFromHsv(360.0 * i / Math.Max(1, tr.Width), 1.0, 1.0)))
                        g.FillRectangle(sb, tr.X + i, tr.Y, 1, tr.Height);
                }
            }
            else
            {
                using (LinearGradientBrush lb = new LinearGradientBrush(new Rectangle(tr.X, tr.Y, Math.Max(2, tr.Width), tr.Height), colA, colB, LinearGradientMode.Horizontal))
                    g.FillRectangle(lb, tr.X, tr.Y, tr.Width, tr.Height);
            }
            double frac = MaxValue > 0 ? val / MaxValue : 0;
            int hx = tr.X + (int)Math.Round(frac * Math.Max(1, tr.Width - 1));
            Rectangle hr = new Rectangle(hx - 3, tr.Y - 4, 6, tr.Height + 8);
            using (SolidBrush hb = new SolidBrush(Color.FromArgb(246, 246, 250))) g.FillRectangle(hb, hr);
            using (Pen hp = new Pen(Color.FromArgb(20, 20, 24))) g.DrawRectangle(hp, hr.X, hr.Y, hr.Width - 1, hr.Height - 1);
        }

        void SetFromX(int x)
        {
            Rectangle tr = TrackRect;
            double frac = (x - tr.X) / (double)Math.Max(1, tr.Width);
            frac = Math.Max(0.0, Math.Min(1.0, frac));
            Value = Math.Round(frac * MaxValue);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) { dragging = true; Capture = true; SetFromX(e.X); }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging) SetFromX(e.X);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (dragging) { dragging = false; Capture = false; }
        }
    }

    sealed class ColorPickerForm : Form
    {
        readonly Color bg = Color.FromArgb(2, 2, 3);
        readonly Color card = Color.FromArgb(12, 12, 14);
        readonly Color border = Color.FromArgb(60, 60, 66);
        readonly Color textC = Color.FromArgb(226, 226, 230);
        readonly Color dimC = Color.FromArgb(136, 136, 143);
        readonly Color accent = Color.FromArgb(232, 232, 236);
        GradientSlider sHue, sSat, sVal;
        Panel preview;
        TextBox txtHex;
        Label lHueV, lSatV, lValV, lRgb;
        double h, s, v;
        bool sync;
        public Color SelectedColor { get; private set; }
        public event Action<Color> ColorChanged;

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

        public ColorPickerForm(Color initial)
        {
            RgbToHsv(initial, out h, out s, out v);
            SelectedColor = initial;
            Text = State.T("СВОЙ ЦВЕТ — ASCII EYE", "CUSTOM COLOR — ASCII EYE");
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 444);
            BackColor = bg;
            ForeColor = textC;
            Font = new Font("Segoe UI", 9.5f);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Label lTitle = new Label();
            lTitle.AutoSize = true;
            lTitle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lTitle.ForeColor = accent;
            lTitle.Location = new Point(20, 12);
            lTitle.Text = State.T("ВЫБЕРИТЕ ЦВЕТ", "CHOOSE A COLOR");
            Controls.Add(lTitle);

            Label lSub = new Label();
            lSub.AutoSize = true;
            lSub.ForeColor = dimC;
            lSub.Font = new Font("Segoe UI", 8.5f);
            lSub.Location = new Point(22, 38);
            lSub.Text = State.T("Настройте оттенок, насыщенность и яркость", "Adjust hue, saturation and brightness");
            Controls.Add(lSub);

            preview = new Panel();
            preview.SetBounds(20, 64, 400, 62);
            preview.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(preview);

            sHue = new GradientSlider(); sHue.MaxValue = 360; sHue.Rainbow = true;
            sSat = new GradientSlider(); sSat.MaxValue = 100;
            sVal = new GradientSlider(); sVal.MaxValue = 100;
            lHueV = AddRow(State.T("ОТТЕНОК", "HUE"), 142, sHue);
            lSatV = AddRow(State.T("НАСЫЩЕННОСТЬ", "SATURATION"), 204, sSat);
            lValV = AddRow(State.T("ЯРКОСТЬ", "BRIGHTNESS"), 266, sVal);

            Label lHex = new Label();
            lHex.AutoSize = false;
            lHex.SetBounds(20, 344, 46, 24);
            lHex.TextAlign = ContentAlignment.MiddleLeft;
            lHex.ForeColor = dimC;
            lHex.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lHex.Text = "HEX";
            Controls.Add(lHex);

            txtHex = new TextBox();
            txtHex.SetBounds(68, 342, 118, 26);
            txtHex.BackColor = card;
            txtHex.ForeColor = textC;
            txtHex.BorderStyle = BorderStyle.FixedSingle;
            txtHex.Font = new Font("Consolas", 11f);
            txtHex.MaxLength = 7;
            Controls.Add(txtHex);

            lRgb = new Label();
            lRgb.AutoSize = false;
            lRgb.SetBounds(200, 342, 220, 26);
            lRgb.TextAlign = ContentAlignment.MiddleRight;
            lRgb.ForeColor = textC;
            lRgb.Font = new Font("Segoe UI", 9.5f);
            Controls.Add(lRgb);

            Button bCancel = MakeBtn(State.T("ОТМЕНА", "CANCEL"), 20, 388, 188, 38);
            Button bOk = MakeBtn(State.T("ГОТОВО", "DONE"), 232, 388, 188, 38);
            bCancel.DialogResult = DialogResult.Cancel;
            bOk.Click += delegate { SelectedColor = ColorFromHsv(h, s, v); DialogResult = DialogResult.OK; Close(); };
            AcceptButton = bOk;
            CancelButton = bCancel;

            sync = true;
            sHue.Value = Math.Round(h);
            sSat.Value = Math.Round(s * 100.0);
            sVal.Value = Math.Round(v * 100.0);
            sync = false;
            sHue.ValueChanged += delegate { if (sync) return; h = sHue.Value; ApplyColor(true); NotifyColorChanged(); };
            sSat.ValueChanged += delegate { if (sync) return; s = sSat.Value / 100.0; ApplyColor(true); NotifyColorChanged(); };
            sVal.ValueChanged += delegate { if (sync) return; v = sVal.Value / 100.0; ApplyColor(true); NotifyColorChanged(); };
            txtHex.TextChanged += delegate
            {
                if (sync) return;
                string t = (txtHex.Text ?? "").Trim();
                if (t.StartsWith("#")) t = t.Substring(1);
                if (t.Length != 6) return;
                int r, g, b;
                if (!int.TryParse(t.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out r)) return;
                if (!int.TryParse(t.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out g)) return;
                if (!int.TryParse(t.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out b)) return;
                Color parsed = Color.FromArgb(r, g, b);
                RgbToHsv(parsed, out h, out s, out v);
                sync = true;
                sHue.Value = Math.Round(h);
                sSat.Value = Math.Round(s * 100.0);
                sVal.Value = Math.Round(v * 100.0);
                sync = false;
                ApplyColor(false);
                NotifyColorChanged();
            };
            ApplyColor(true);
        }

        void NotifyColorChanged()
        {
            if (ColorChanged != null) ColorChanged(ColorFromHsv(h, s, v));
        }

        Label AddRow(string caption, int y, GradientSlider slider)
        {
            Label cap = new Label();
            cap.AutoSize = false;
            cap.SetBounds(20, y, 250, 22);
            cap.TextAlign = ContentAlignment.MiddleLeft;
            cap.ForeColor = textC;
            cap.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            cap.Text = caption;
            Controls.Add(cap);

            Label val = new Label();
            val.AutoSize = false;
            val.SetBounds(300, y, 120, 22);
            val.TextAlign = ContentAlignment.MiddleRight;
            val.ForeColor = accent;
            val.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Controls.Add(val);

            slider.SetBounds(20, y + 24, 400, 28);
            Controls.Add(slider);
            return val;
        }

        Button MakeBtn(string text, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 38, 44);
            b.BackColor = Color.FromArgb(28, 28, 31);
            b.ForeColor = accent;
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            b.TabStop = false;
            Controls.Add(b);
            return b;
        }

        void ApplyColor(bool updateHex)
        {
            Color c = ColorFromHsv(h, s, v);
            preview.BackColor = c;
            if (updateHex && !sync)
            {
                sync = true;
                txtHex.Text = "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
                sync = false;
            }
            lRgb.Text = "RGB " + c.R + ", " + c.G + ", " + c.B;
            lHueV.Text = ((int)Math.Round(h) % 360) + "°";
            lSatV.Text = ((int)Math.Round(s * 100.0)) + "%";
            lValV.Text = ((int)Math.Round(v * 100.0)) + "%";
            sHue.SetGradient(true, Color.Black, Color.White);
            sSat.SetGradient(false, ColorFromHsv(h, 0.0, v), ColorFromHsv(h, 1.0, v));
            sVal.SetGradient(false, ColorFromHsv(h, s, 0.0), ColorFromHsv(h, s, 1.0));
        }

        static int C255(double x) { return (int)Math.Max(0, Math.Min(255, Math.Round(x))); }

        public static Color ColorFromHsv(double hh, double ss, double vv)
        {
            hh = ((hh % 360.0) + 360.0) % 360.0;
            ss = Math.Max(0.0, Math.Min(1.0, ss));
            vv = Math.Max(0.0, Math.Min(1.0, vv));
            double cc = vv * ss;
            double xx = cc * (1.0 - Math.Abs((hh / 60.0) % 2.0 - 1.0));
            double mm = vv - cc;
            double r = 0, g = 0, b = 0;
            if (hh < 60) { r = cc; g = xx; }
            else if (hh < 120) { r = xx; g = cc; }
            else if (hh < 180) { g = cc; b = xx; }
            else if (hh < 240) { g = xx; b = cc; }
            else if (hh < 300) { r = xx; b = cc; }
            else { r = cc; b = xx; }
            return Color.FromArgb(C255((r + mm) * 255.0), C255((g + mm) * 255.0), C255((b + mm) * 255.0));
        }

        static void RgbToHsv(Color c, out double hh, out double ss, out double vv)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double mx = Math.Max(r, Math.Max(g, b));
            double mn = Math.Min(r, Math.Min(g, b));
            double d = mx - mn;
            hh = 0.0;
            if (d > 1e-9)
            {
                if (mx == r) hh = 60.0 * (((g - b) / d) % 6.0);
                else if (mx == g) hh = 60.0 * (((b - r) / d) + 2.0);
                else hh = 60.0 * (((r - g) / d) + 4.0);
                if (hh < 0) hh += 360.0;
            }
            ss = mx <= 0 ? 0 : d / mx;
            vv = mx;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { int vv = 1; DwmSetWindowAttribute(Handle, 20, ref vv, 4); } catch { }
        }
    }
}

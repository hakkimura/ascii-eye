using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AsciiEyeApp
{
    sealed class SettingsForm : Form
    {
        static readonly string[] ThemeNames = { "ЛЕДЯНОЙ", "ОРАНЖЕВЫЙ", "РОЗОВЫЙ", "ХАКЕР", "АЛЫЙ", "АМЕТИСТ", "ЧЁРНЫЙ", "БЕЛЫЙ" };
        static readonly string[] ThemeNamesEn = { "ICE", "ORANGE", "PINK", "HACKER", "SCARLET", "AMETHYST", "BLACK", "WHITE" };
        static readonly string[] CapRu = { "Размер глаза", "Размер радужки", "Размер зрачка", "Наклон глаза", "Ход радужки в стороны", "Плотность символов", "Яркость", "Частота кадров (FPS)", "Плавность движений", "Интенсивность моргания" };
        static readonly string[] CapEn = { "Eye size", "Iris size", "Pupil size", "Eye tilt", "Iris travel sideways", "Character density", "Brightness", "Frame rate (FPS)", "Motion smoothness", "Blink rate" };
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
        TrackBar tbEye, tbIris, tbPupil, tbTilt, tbGaze, tbDens, tbBright, tbFps, tbSmooth, tbBlink;
        Label lEye, lIris, lPupil, lTilt, lGaze, lDens, lBright, lFps, lSmooth, lBlink;
        CheckBox cbFollow, cbAuto, cbPart, cbScan, cbHud, cbPause, cbTop, cbStart, cbTint, cbPhotoAnim;
        ComboBox cbPreset;
        TextBox txtPreset;
        Label lPresetStatus;
        Button[] tBtns = new Button[8];
        Bitmap iconBmp;

        BufferedPanel page;
        Label lblHead, lblSub;
        Panel pTheme, pSize, pLook, pSmooth, pBeh, pPre, pPhoto;
        Button bWall, bExit, bApply, bClose, bApplyP, bUpdateP, bReset, bSaveP, bDeleteP, bLangRu, bLangEn, bPhotoLoad, bPhotoClear;
        Label lPhotoInfo;
        Label lAuthor;
        readonly Dictionary<Panel, Label> secTitles = new Dictionary<Panel, Label>();
        sealed class SliderRow { public int Py; public int Idx; public Label Cap, Val; public TrackBar Tb; public Button Rst; }
        readonly List<SliderRow> sliderRows = new List<SliderRow>();
        readonly Dictionary<Control, Rectangle> designBounds = new Dictionary<Control, Rectangle>();
        readonly Dictionary<Control, Font> baseFonts = new Dictionary<Control, Font>();
        readonly Dictionary<Control, bool> autoSizeMap = new Dictionary<Control, bool>();
        readonly Dictionary<string, Font> fontCache = new Dictionary<string, Font>();
        bool layingOut;
        const int DESIGN_W = 1000, DESIGN_H = 682;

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
            ClientSize = new Size(880, 604);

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
            lAuthor.Text = State.T("АВТОР · ", "AUTHOR · ") + State.Author;
            page.Controls.Add(lAuthor);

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
            tbDens = AddSlider(pLook, "Плотность символов", 30, 80, 135, 5, out lDens);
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
            cbTint = AddCheck(pBeh, "Панель задач под тему", 18, 138);

            pPhoto = Section("СВОИ ФОТО — ASCII-ОБОИ", 94);
            bPhotoLoad = MakeBtn(pPhoto, "ЗАГРУЗИТЬ ФОТО", 0, 0, 190, 28);
            bPhotoClear = MakeBtn(pPhoto, "УБРАТЬ ФОТО", 0, 0, 150, 28);
            cbPhotoAnim = AddCheck(pPhoto, "Анимация фото-обоев", 16, 61);
            lPhotoInfo = new Label();
            lPhotoInfo.AutoSize = false;
            lPhotoInfo.AutoEllipsis = true;
            lPhotoInfo.ForeColor = dimC;
            lPhotoInfo.Font = new Font("Segoe UI", 9f);
            lPhotoInfo.TextAlign = ContentAlignment.MiddleLeft;
            lPhotoInfo.Text = "";
            pPhoto.Controls.Add(lPhotoInfo);
            bPhotoLoad.Click += delegate { PickPhoto(); };
            bPhotoClear.Click += delegate { ClearPhoto(); };
            cbPhotoAnim.CheckedChanged += delegate { if (loading) return; State.PhotoAnimate = cbPhotoAnim.Checked; State.Save(); };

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
            bApply = MakeBtn(null, "ПРИМЕНИТЬ", 0, 0, 286, 40);
            bClose = MakeBtn(null, "СКРЫТЬ В ТРЕЙ", 0, 0, 286, 40);
            bApply.BackColor = Color.FromArgb(32, 32, 36);
            bApply.ForeColor = Color.FromArgb(242, 242, 244);

            bWall.Click += delegate { State.Save(); if (State.Ctx != null) State.Ctx.SwitchMode(true); };
            bExit.Click += delegate { State.Save(); if (State.Ctx != null) State.Ctx.Quit(); };
            bApply.Click += delegate { State.Save(); if (State.Ctx != null) State.Ctx.ApplyNow(); RefreshUi(); };
            bClose.Click += delegate { Close(); };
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
            ApplyLanguage();
            RefreshUi();
            CaptureDesign();
            DoLayout();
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
            int y0 = 62;

            pTheme.SetBounds(leftX, y0, colW, 102);
            pSize.SetBounds(leftX, y0 + 110, colW, 200);
            pLook.SetBounds(leftX, y0 + 318, colW, 98);

            pSmooth.SetBounds(rightX, y0, colW, 132);
            pBeh.SetBounds(rightX, y0 + 140, colW, 168);
            pPre.SetBounds(rightX, y0 + 316, colW, 100);

            pPhoto.SetBounds(leftX, y0 + 424, totalW, 94);
            bPhotoLoad.SetBounds(16, 26, 190, 28);
            bPhotoClear.SetBounds(totalW - 16 - 150, 26, 150, 28);
            lPhotoInfo.SetBounds(218, 27, totalW - 218 - 16 - 150 - 10, 26);
            cbPhotoAnim.Location = new Point(16, 62);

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

            int fy = y0 + 424 + 94 + 8;
            int btnW = (totalW - 8) / 2;
            int rightBtnX = 16 + btnW + 8;
            bWall.SetBounds(16, fy, btnW, 40); bExit.SetBounds(rightBtnX, fy, btnW, 40); fy += 44;
            bApply.SetBounds(16, fy, btnW, 40); bClose.SetBounds(rightBtnX, fy, btnW, 40);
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
            Text = State.T("ASCII EYE — НАСТРОЙКИ", "ASCII EYE — SETTINGS") + " · " + State.Author;
            lblHead.Text = State.T("НАСТРОЙКИ ГЛАЗА", "EYE SETTINGS");
            lblSub.Text = State.T("Меняй любой параметр — изменения сразу применяются на обоях", "Change any parameter — changes apply to the wallpaper immediately");
            lAuthor.Text = State.T("АВТОР · ", "AUTHOR · ") + State.Author;
            if (secTitles.ContainsKey(pTheme)) secTitles[pTheme].Text = State.T("ТЕМА", "THEME");
            if (secTitles.ContainsKey(pSize)) secTitles[pSize].Text = State.T("РАЗМЕРЫ И ФОРМА", "SIZE & SHAPE");
            if (secTitles.ContainsKey(pLook)) secTitles[pLook].Text = State.T("КАРТИНКА", "IMAGE");
            if (secTitles.ContainsKey(pSmooth)) secTitles[pSmooth].Text = State.T("ДВИЖЕНИЕ И ПЛАВНОСТЬ", "MOTION & SMOOTHNESS");
            if (secTitles.ContainsKey(pBeh)) secTitles[pBeh].Text = State.T("ПОВЕДЕНИЕ", "BEHAVIOR");
            if (secTitles.ContainsKey(pPre)) secTitles[pPre].Text = State.T("ПРЕСЕТЫ И СБРОС", "PRESETS & RESET");
            if (secTitles.ContainsKey(pPhoto)) secTitles[pPhoto].Text = State.T("СВОИ ФОТО — ASCII-ОБОИ", "MY PHOTO — ASCII WALLPAPER");
            bPhotoLoad.Text = State.T("ЗАГРУЗИТЬ ФОТО", "UPLOAD PHOTO");
            bPhotoClear.Text = State.T("УБРАТЬ ФОТО", "REMOVE PHOTO");
            cbPhotoAnim.Text = State.T("Анимация фото-обоев", "Animate photo wallpaper");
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
            cbTint.Text = State.T("Панель задач под тему", "Match taskbar to theme");
            bApplyP.Text = State.T("Применить", "Apply");
            bUpdateP.Text = State.T("Обновить", "Update");
            bReset.Text = State.T("СБРОС ВСЁ", "RESET ALL");
            bSaveP.Text = State.T("Сохранить", "Save");
            bDeleteP.Text = State.T("Удалить", "Delete");
            bWall.Text = State.T("СДЕЛАТЬ ОБОЯМИ", "SET AS WALLPAPER");
            bExit.Text = State.T("ВЫХОД", "EXIT");
            bApply.Text = State.T("ПРИМЕНИТЬ", "APPLY");
            bClose.Text = State.T("СКРЫТЬ В ТРЕЙ", "HIDE TO TRAY");
            for (int i = 0; i < 8; i++) tBtns[i].Text = ThemeName(i);
            bool en = State.English;
            bLangEn.BackColor = en ? Color.FromArgb(42, 42, 48) : card;
            bLangEn.FlatAppearance.BorderColor = en ? accent : cardBorder;
            bLangEn.FlatAppearance.BorderSize = en ? 2 : 1;
            bLangRu.BackColor = !en ? Color.FromArgb(42, 42, 48) : card;
            bLangRu.FlatAppearance.BorderColor = !en ? accent : cardBorder;
            bLangRu.FlatAppearance.BorderSize = !en ? 2 : 1;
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
            State.Save();
            RefreshUi();
        }

        void SetTheme(int k) { State.ThemeIdx = k; State.Save(); RefreshUi(); }

        void PickPhoto()
        {
            try
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Title = State.T("Выберите фотографию для ASCII-обоев", "Choose a photo for ASCII wallpaper");
                    dlg.Filter = State.T("Изображения", "Images") + "|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff|" + State.T("Все файлы", "All files") + "|*.*";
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
                        State.PhotoPath = dlg.FileName;
                        State.Save();
                        RefreshUi();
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
            lEye.Text = tbEye.Value + "%"; lIris.Text = tbIris.Value + "%"; lPupil.Text = tbPupil.Value + "%";
            lTilt.Text = State.TiltDeg.ToString("0.0") + "°"; lGaze.Text = tbGaze.Value + "%";
            lDens.Text = tbDens.Value + "%"; lBright.Text = tbBright.Value + "%";
            lFps.Text = tbFps.Value + " FPS"; lSmooth.Text = tbSmooth.Value + "%"; lBlink.Text = tbBlink.Value + "%";
            cbFollow.Checked = State.FollowMouse; cbAuto.Checked = State.AutoSaccade; cbPart.Checked = State.Particles;
            cbScan.Checked = State.Scanlines; cbHud.Checked = State.ShowHud; cbPause.Checked = State.Paused; cbTop.Checked = State.TopMost; cbTint.Checked = State.TaskbarTint;
            cbStart.Checked = State.Ctx != null && State.Ctx.IsAutoStart();
            cbPhotoAnim.Checked = State.PhotoAnimate;
            string photoPath = State.PhotoPath ?? "";
            bool hasPhoto = photoPath.Length > 0;
            bool photoExists = hasPhoto && System.IO.File.Exists(photoPath);
            cbTint.Text = photoExists
                ? State.T("Панель задач под цвет фото", "Match taskbar to photo")
                : State.T("Панель задач под тему", "Match taskbar to theme");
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
                lPhotoInfo.Text = State.T("На обоях: ", "Wallpaper: ") + System.IO.Path.GetFileName(photoPath);
                lPhotoInfo.ForeColor = accent;
            }
            for (int i = 0; i < 8; i++)
            {
                bool on = State.ThemeIdx == i;
                tBtns[i].Text = ThemeName(i);
                tBtns[i].BackColor = on ? Color.FromArgb(42, 42, 48) : card;
                tBtns[i].FlatAppearance.BorderColor = on ? ThemeCols[i] : cardBorder;
                tBtns[i].FlatAppearance.BorderSize = on ? 2 : 1;
            }
            loading = false;
        }

        static int ClampI(int v, int a, int b) { return v < a ? a : (v > b ? b : v); }

        void ResetDefaults()
        {
            State.ThemeIdx = 0; State.Particles = true; State.Scanlines = true; State.ShowHud = true; State.AutoSaccade = true; State.Paused = false; State.TopMost = false;
            State.Density = 1.0; State.EyeSize = 1.0; State.PupilSize = 1.0; State.IrisSize = 1.0; State.Brightness = 1.0; State.TiltDeg = 9.2; State.FollowMouse = true; State.GazeRange = 1.0; State.TaskbarTint = true;
            State.Fps = 30; State.Smooth = 1.0; State.BlinkIntensity = 1.0; State.PhotoAnimate = true;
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
                    if (double.TryParse(f[5], System.Globalization.NumberStyles.Float, inv, out dd)) State.Density = dd;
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
}

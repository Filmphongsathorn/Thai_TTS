namespace ThaiTTS
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ── Shared ─────────────────────────────────────────────────────────────
        private System.Windows.Forms.Panel      pnlHeader;
        private System.Windows.Forms.Label      lblTitle;
        private System.Windows.Forms.Label      lblSubtitle;
        private System.Windows.Forms.Label      lblStateBadge;
        private System.Windows.Forms.Button     btnTheme;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.Button     btnMiniMode;
        private System.Windows.Forms.TabPage    tabTTS;
        private System.Windows.Forms.TabPage    tabTranslate;

        // ── TTS Tab ────────────────────────────────────────────────────────────
        private System.Windows.Forms.Panel      pnlSidebar;
        private System.Windows.Forms.Panel      cardVoice;
        private System.Windows.Forms.Label      lblVoiceLbl;
        private System.Windows.Forms.ComboBox   cmbVoice;
        private System.Windows.Forms.Button     btnAutoDetect;
        private System.Windows.Forms.Panel      cardVolume;
        private System.Windows.Forms.Label      lblVolLbl;
        private System.Windows.Forms.Label      lblVolVal;
        private System.Windows.Forms.TrackBar   trkVolume;
        private System.Windows.Forms.Panel      cardSpeed;
        private System.Windows.Forms.Label      lblSpdLbl;
        private System.Windows.Forms.Label      lblSpdVal;
        private System.Windows.Forms.TrackBar   trkSpeed;
        private System.Windows.Forms.Panel      cardPitch;
        private System.Windows.Forms.Label      lblPitchLbl;
        private System.Windows.Forms.Label      lblPitchVal;
        private System.Windows.Forms.TrackBar   trkPitch;
        private System.Windows.Forms.Panel      pnlBtns;
        private System.Windows.Forms.Button     btnPlay;
        private System.Windows.Forms.Button     btnStop;
        private System.Windows.Forms.Button     btnClearTTS;
        private System.Windows.Forms.Button     btnExport;
        private System.Windows.Forms.Button     btnOpen;
        private System.Windows.Forms.Button     btnSaveTxt;
        private System.Windows.Forms.Panel      cardStatus;
        private System.Windows.Forms.Label      lblStatus;
        private System.Windows.Forms.RichTextBox rtbText;
        private System.Windows.Forms.Label      lblHint;

        // ── Translate Tab ──────────────────────────────────────────────────────
        private System.Windows.Forms.Panel      pnlTrans;
        private System.Windows.Forms.Panel      pnlTransTop;
        private System.Windows.Forms.Label      lblTransTitle;
        private System.Windows.Forms.Panel      pnlTransBody;
        private System.Windows.Forms.Panel      pnlTransLeft;
        private System.Windows.Forms.Panel      pnlTransDivider;
        private System.Windows.Forms.Panel      pnlTransRight;
        private System.Windows.Forms.Label      lblSrcLangLbl;
        private System.Windows.Forms.Label      lblDstLangLbl;
        private System.Windows.Forms.ComboBox   cmbSrcLang;
        private System.Windows.Forms.ComboBox   cmbDstLang;
        private System.Windows.Forms.Button     btnSwap;
        private System.Windows.Forms.RichTextBox rtbSrc;
        private System.Windows.Forms.RichTextBox rtbDst;
        private System.Windows.Forms.Button     btnSpeakSrc;
        private System.Windows.Forms.Button     btnSpeakDst;
        private System.Windows.Forms.Button     btnCopyDst;
        private System.Windows.Forms.Button     btnSendToTTS;
        private System.Windows.Forms.Button     btnTranslate;
        private System.Windows.Forms.Panel      pnlPhonetic;
        private System.Windows.Forms.Label      lblPhoneticLbl;
        private System.Windows.Forms.Label      lblPhonetic;
        private System.Windows.Forms.Label      lblTransStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // ── fonts ──────────────────────────────────────────────────────────
            var fTitle  = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
            var fSub    = new System.Drawing.Font("Segoe UI", 8.5f);
            var fLabel  = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
            var fBody   = new System.Drawing.Font("Segoe UI", 10f);
            var fBtn    = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            var fSmall  = new System.Drawing.Font("Segoe UI", 9f);
            var fMono   = new System.Drawing.Font("Segoe UI", 16f);
            var fBadge  = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
            var fSect   = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);

            // ── instantiate all controls ───────────────────────────────────────
            pnlHeader       = new System.Windows.Forms.Panel();
            lblTitle        = new System.Windows.Forms.Label();
            lblSubtitle     = new System.Windows.Forms.Label();
            lblStateBadge   = new System.Windows.Forms.Label();
            btnTheme        = new System.Windows.Forms.Button();
            btnMiniMode     = new System.Windows.Forms.Button();
            tabMain         = new System.Windows.Forms.TabControl();
            tabTTS          = new System.Windows.Forms.TabPage();
            tabTranslate    = new System.Windows.Forms.TabPage();

            pnlSidebar      = new System.Windows.Forms.Panel();
            cardVoice       = new System.Windows.Forms.Panel();
            lblVoiceLbl     = new System.Windows.Forms.Label();
            cmbVoice        = new System.Windows.Forms.ComboBox();
            btnAutoDetect   = new System.Windows.Forms.Button();
            cardVolume      = new System.Windows.Forms.Panel();
            lblVolLbl       = new System.Windows.Forms.Label();
            lblVolVal       = new System.Windows.Forms.Label();
            trkVolume       = new System.Windows.Forms.TrackBar();
            cardSpeed       = new System.Windows.Forms.Panel();
            lblSpdLbl       = new System.Windows.Forms.Label();
            lblSpdVal       = new System.Windows.Forms.Label();
            trkSpeed        = new System.Windows.Forms.TrackBar();
            cardPitch       = new System.Windows.Forms.Panel();
            lblPitchLbl     = new System.Windows.Forms.Label();
            lblPitchVal     = new System.Windows.Forms.Label();
            trkPitch        = new System.Windows.Forms.TrackBar();
            pnlBtns         = new System.Windows.Forms.Panel();
            btnPlay         = new System.Windows.Forms.Button();
            btnStop         = new System.Windows.Forms.Button();
            btnClearTTS     = new System.Windows.Forms.Button();
            btnExport       = new System.Windows.Forms.Button();
            btnOpen         = new System.Windows.Forms.Button();
            btnSaveTxt      = new System.Windows.Forms.Button();
            cardStatus      = new System.Windows.Forms.Panel();
            lblStatus       = new System.Windows.Forms.Label();
            rtbText         = new System.Windows.Forms.RichTextBox();
            lblHint         = new System.Windows.Forms.Label();

            pnlTrans        = new System.Windows.Forms.Panel();
            pnlTransTop     = new System.Windows.Forms.Panel();
            lblTransTitle   = new System.Windows.Forms.Label();
            pnlTransBody    = new System.Windows.Forms.Panel();
            pnlTransLeft    = new System.Windows.Forms.Panel();
            pnlTransDivider = new System.Windows.Forms.Panel();
            pnlTransRight   = new System.Windows.Forms.Panel();
            lblSrcLangLbl   = new System.Windows.Forms.Label();
            lblDstLangLbl   = new System.Windows.Forms.Label();
            cmbSrcLang      = new System.Windows.Forms.ComboBox();
            cmbDstLang      = new System.Windows.Forms.ComboBox();
            btnSwap         = new System.Windows.Forms.Button();
            rtbSrc          = new System.Windows.Forms.RichTextBox();
            rtbDst          = new System.Windows.Forms.RichTextBox();
            btnSpeakSrc     = new System.Windows.Forms.Button();
            btnSpeakDst     = new System.Windows.Forms.Button();
            btnCopyDst      = new System.Windows.Forms.Button();
            btnSendToTTS    = new System.Windows.Forms.Button();
            btnTranslate    = new System.Windows.Forms.Button();
            pnlPhonetic     = new System.Windows.Forms.Panel();
            lblPhoneticLbl  = new System.Windows.Forms.Label();
            lblPhonetic     = new System.Windows.Forms.Label();
            lblTransStatus  = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkSpeed).BeginInit();
            SuspendLayout();

            // ══════════════════════════════════════════════════════════════════
            //  FORM
            // ══════════════════════════════════════════════════════════════════
            Text            = "Thai TTS & Translator";
            Size            = new System.Drawing.Size(960, 720);
            MinimumSize     = new System.Drawing.Size(800, 600);
            StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            Font            = fBody;

            // ══════════════════════════════════════════════════════════════════
            //  HEADER
            // ══════════════════════════════════════════════════════════════════
            pnlHeader.Dock    = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height  = 68;
            pnlHeader.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);

            lblTitle.AutoSize  = true;
            lblTitle.Font      = fTitle;
            lblTitle.Text      = "🔊  Thai TTS & Translator";
            lblTitle.Location  = new System.Drawing.Point(18, 10);

            lblSubtitle.AutoSize  = true;
            lblSubtitle.Font      = fSub;
            lblSubtitle.Text      = "Text-to-Speech • Thai / English • Dark & Light Theme";
            lblSubtitle.Location  = new System.Drawing.Point(20, 42);

            // Theme button — top-right corner
            btnTheme.Size      = new System.Drawing.Size(96, 30);
            btnTheme.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTheme.Location  = new System.Drawing.Point(840, 19);
            btnTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTheme.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnTheme.FlatAppearance.BorderSize = 0;
            btnTheme.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnTheme.Click    += btnTheme_Click;

            // Mini Mode button — left of theme
            btnMiniMode.Size      = new System.Drawing.Size(40, 30);
            btnMiniMode.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnMiniMode.Location  = new System.Drawing.Point(795, 19);
            btnMiniMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMiniMode.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnMiniMode.FlatAppearance.BorderSize = 0;
            btnMiniMode.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnMiniMode.Text      = "📌";
            btnMiniMode.Click    += btnMiniMode_Click;

            // State badge — right of title
            lblStateBadge.AutoSize  = true;
            lblStateBadge.Font      = fBadge;
            lblStateBadge.Text      = "■ พร้อม";
            lblStateBadge.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblStateBadge.Location  = new System.Drawing.Point(730, 26);

            pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblTitle, lblSubtitle, btnMiniMode, btnTheme, lblStateBadge });

            // ══════════════════════════════════════════════════════════════════
            //  TAB CONTROL
            // ══════════════════════════════════════════════════════════════════
            tabMain.Dock     = System.Windows.Forms.DockStyle.Fill;
            tabMain.Font     = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            tabMain.Padding  = new System.Drawing.Point(14, 6);
            tabMain.TabPages.Add(tabTTS);
            tabMain.TabPages.Add(tabTranslate);

            tabTTS.Text       = "  🔊  พูดข้อความ (TTS)  ";
            tabTTS.UseVisualStyleBackColor = false;

            tabTranslate.Text = "  🌐  แปลภาษา  ";
            tabTranslate.UseVisualStyleBackColor = false;

            // ══════════════════════════════════════════════════════════════════
            //  TTS TAB  ─  SIDEBAR (right, 252px)
            // ══════════════════════════════════════════════════════════════════
            pnlSidebar.Dock    = System.Windows.Forms.DockStyle.Right;
            pnlSidebar.Width   = 252;
            pnlSidebar.Padding = new System.Windows.Forms.Padding(12);

            // ── card: voice ──────────────────────────────────────────────────
            cardVoice.Size     = new System.Drawing.Size(228, 68);
            cardVoice.Location = new System.Drawing.Point(12, 12);
            cardVoice.Padding  = new System.Windows.Forms.Padding(10, 8, 10, 8);

            lblVoiceLbl.AutoSize = true;
            lblVoiceLbl.Font     = fLabel;
            lblVoiceLbl.Text     = "เสียง (VOICE)";
            lblVoiceLbl.Location = new System.Drawing.Point(0, 0);

            cmbVoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbVoice.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            cmbVoice.Font          = new System.Drawing.Font("Segoe UI", 8.8f);
            cmbVoice.Size          = new System.Drawing.Size(208, 26);
            cmbVoice.Location      = new System.Drawing.Point(0, 18);

            cardVoice.Controls.AddRange(new System.Windows.Forms.Control[] { lblVoiceLbl, cmbVoice });

            // ── auto-detect ──────────────────────────────────────────────────
            btnAutoDetect.Size      = new System.Drawing.Size(228, 28);
            btnAutoDetect.Location  = new System.Drawing.Point(12, 88);
            btnAutoDetect.Text      = "🔍  ตรวจจับภาษาอัตโนมัติ";
            btnAutoDetect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAutoDetect.Font      = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            btnAutoDetect.FlatAppearance.BorderSize = 0;
            btnAutoDetect.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnAutoDetect.Click    += btnAutoDetect_Click;

            // ── card: volume ─────────────────────────────────────────────────
            cardVolume.Size     = new System.Drawing.Size(228, 74);
            cardVolume.Location = new System.Drawing.Point(12, 128);
            cardVolume.Padding  = new System.Windows.Forms.Padding(10, 8, 10, 4);

            lblVolLbl.AutoSize = true;
            lblVolLbl.Font     = fLabel;
            lblVolLbl.Text     = "ระดับเสียง (VOLUME)";
            lblVolLbl.Location = new System.Drawing.Point(0, 0);

            lblVolVal.AutoSize  = true;
            lblVolVal.Font      = fLabel;
            lblVolVal.Text      = "100";
            lblVolVal.Location  = new System.Drawing.Point(190, 0);

            trkVolume.Minimum      = 0;
            trkVolume.Maximum      = 100;
            trkVolume.Value        = 100;
            trkVolume.TickFrequency = 10;
            trkVolume.Size         = new System.Drawing.Size(208, 38);
            trkVolume.Location     = new System.Drawing.Point(0, 18);

            cardVolume.Controls.AddRange(new System.Windows.Forms.Control[] { lblVolLbl, lblVolVal, trkVolume });

            // ── card: speed ──────────────────────────────────────────────────
            cardSpeed.Size     = new System.Drawing.Size(228, 74);
            cardSpeed.Location = new System.Drawing.Point(12, 212);
            cardSpeed.Padding  = new System.Windows.Forms.Padding(10, 8, 10, 4);

            lblSpdLbl.AutoSize = true;
            lblSpdLbl.Font     = fLabel;
            lblSpdLbl.Text     = "ความเร็ว (SPEED)";
            lblSpdLbl.Location = new System.Drawing.Point(0, 0);

            lblSpdVal.AutoSize  = true;
            lblSpdVal.Font      = fLabel;
            lblSpdVal.Text      = "0";
            lblSpdVal.Location  = new System.Drawing.Point(196, 0);

            trkSpeed.Minimum      = -10;
            trkSpeed.Maximum      = 10;
            trkSpeed.Value        = 0;
            trkSpeed.TickFrequency = 2;
            trkSpeed.Size         = new System.Drawing.Size(208, 38);
            trkSpeed.Location     = new System.Drawing.Point(0, 18);

            cardSpeed.Controls.AddRange(new System.Windows.Forms.Control[] { lblSpdLbl, lblSpdVal, trkSpeed });
            
            // ── card: pitch ──────────────────────────────────────────────────
            cardPitch.Size     = new System.Drawing.Size(228, 74);
            cardPitch.Location = new System.Drawing.Point(12, 296);
            cardPitch.Padding  = new System.Windows.Forms.Padding(10, 8, 10, 4);

            lblPitchLbl.AutoSize = true;
            lblPitchLbl.Font     = fLabel;
            lblPitchLbl.Text     = "โทนเสียง (PITCH)";
            lblPitchLbl.Location = new System.Drawing.Point(0, 0);

            lblPitchVal.AutoSize  = true;
            lblPitchVal.Font      = fLabel;
            lblPitchVal.Text      = "0";
            lblPitchVal.Location  = new System.Drawing.Point(196, 0);

            trkPitch.Minimum      = -10;
            trkPitch.Maximum      = 10;
            trkPitch.Value        = 0;
            trkPitch.TickFrequency = 2;
            trkPitch.Size         = new System.Drawing.Size(208, 38);
            trkPitch.Location     = new System.Drawing.Point(0, 18);

            cardPitch.Controls.AddRange(new System.Windows.Forms.Control[] { lblPitchLbl, lblPitchVal, trkPitch });

            btnPlay.Text      = "▶  เล่นเสียง (PLAY)";
            btnPlay.Size      = new System.Drawing.Size(170, 98);
            btnPlay.Location  = new System.Drawing.Point(0, 0);
            btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPlay.Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            btnPlay.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnPlay.ForeColor = System.Drawing.Color.White;
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnPlay.Click    += btnPlay_Click;

            btnStop.Text      = "⏹";
            btnStop.Size      = new System.Drawing.Size(50, 98);
            btnStop.Location  = new System.Drawing.Point(178, 0);
            btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStop.Font      = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold);
            btnStop.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnStop.ForeColor = System.Drawing.Color.White;
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnStop.Click    += btnStop_Click;

            btnClearTTS.Text      = "✕  ล้างข้อความทั้งหมด";
            btnClearTTS.Size      = new System.Drawing.Size(228, 32);
            btnClearTTS.Location  = new System.Drawing.Point(0, 106);
            btnClearTTS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClearTTS.Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            btnClearTTS.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnClearTTS.ForeColor = System.Drawing.Color.White;
            btnClearTTS.FlatAppearance.BorderSize = 0;
            btnClearTTS.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnClearTTS.Click    += btnClearTTS_Click;
            
            btnExport.Text      = "💾  บันทึกเสียง (Export Audio)";
            btnExport.Size      = new System.Drawing.Size(228, 32);
            btnExport.Location  = new System.Drawing.Point(0, 146);
            btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExport.Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            btnExport.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnExport.ForeColor = System.Drawing.Color.White;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnExport.Click    += btnExport_Click;

            btnOpen.Text      = "📂  เปิดสคริปต์ (.txt)";
            btnOpen.Size      = new System.Drawing.Size(110, 32);
            btnOpen.Location  = new System.Drawing.Point(0, 186);
            btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOpen.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnOpen.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            btnOpen.ForeColor = System.Drawing.Color.White;
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnOpen.Click    += btnOpen_Click;

            btnSaveTxt.Text      = "💾  เซฟข้อความ";
            btnSaveTxt.Size      = new System.Drawing.Size(110, 32);
            btnSaveTxt.Location  = new System.Drawing.Point(118, 186);
            btnSaveTxt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveTxt.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSaveTxt.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            btnSaveTxt.ForeColor = System.Drawing.Color.White;
            btnSaveTxt.FlatAppearance.BorderSize = 0;
            btnSaveTxt.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnSaveTxt.Click    += btnSaveTxt_Click;

            pnlBtns.Size     = new System.Drawing.Size(228, 226);
            pnlBtns.Location = new System.Drawing.Point(12, 380);
            pnlBtns.Controls.AddRange(new System.Windows.Forms.Control[] { btnPlay, btnStop, btnClearTTS, btnExport, btnOpen, btnSaveTxt });

            // ── status card ──────────────────────────────────────────────────
            cardStatus.Anchor  = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cardStatus.Size    = new System.Drawing.Size(228, 36);
            cardStatus.Location = new System.Drawing.Point(12, 620);
            cardStatus.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);

            lblStatus.Dock      = System.Windows.Forms.DockStyle.Fill;
            lblStatus.Font      = fSmall;
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblStatus.Text      = "พร้อมใช้งาน";

            cardStatus.Controls.Add(lblStatus);

            pnlSidebar.Controls.AddRange(new System.Windows.Forms.Control[]
                { cardVoice, btnAutoDetect, cardVolume, cardSpeed, cardPitch, pnlBtns, cardStatus });

            // ── text area ────────────────────────────────────────────────────
            var pnlTextWrap = new System.Windows.Forms.Panel();
            pnlTextWrap.Dock = System.Windows.Forms.DockStyle.Fill;

            rtbText.Dock        = System.Windows.Forms.DockStyle.Fill;
            rtbText.Font        = fMono;
            rtbText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbText.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            rtbText.Padding     = new System.Windows.Forms.Padding(14, 12, 14, 12);

            lblHint.Dock      = System.Windows.Forms.DockStyle.Fill;
            lblHint.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Italic);
            lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblHint.Text      = "วางข้อความที่นี่…\n\nรองรับภาษาไทยและภาษาอังกฤษ";
            lblHint.Visible   = true;

            pnlTextWrap.Controls.Add(rtbText);
            pnlTextWrap.Controls.Add(lblHint);

            // assemble TTS tab
            tabTTS.Controls.Add(pnlTextWrap);
            tabTTS.Controls.Add(pnlSidebar);

            // ══════════════════════════════════════════════════════════════════
            //  TRANSLATE TAB
            // ══════════════════════════════════════════════════════════════════
            pnlTrans.Dock = System.Windows.Forms.DockStyle.Fill;

            // ── top bar ──────────────────────────────────────────────────────
            pnlTransTop.Dock    = System.Windows.Forms.DockStyle.Top;
            pnlTransTop.Height  = 54;
            pnlTransTop.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);

            lblTransTitle.AutoSize  = true;
            lblTransTitle.Font      = fSect;
            lblTransTitle.Text      = "🌐  แปลภาษา  —  Thai ⟷ English & More";
            lblTransTitle.Location  = new System.Drawing.Point(16, 16);

            // ── translate button (centered top bar) ──────────────────────────
            btnTranslate.Size      = new System.Drawing.Size(140, 36);
            btnTranslate.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTranslate.Location  = new System.Drawing.Point(790, 9);
            btnTranslate.Text      = "🌐  แปลเลย!";
            btnTranslate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTranslate.Font      = fBtn;
            btnTranslate.FlatAppearance.BorderSize = 0;
            btnTranslate.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnTranslate.Click    += btnTranslate_Click;

            pnlTransTop.Controls.AddRange(new System.Windows.Forms.Control[] { lblTransTitle, btnTranslate });

            // ── body: 3-column (left | divider | right) ───────────────────────
            pnlTransBody.Dock = System.Windows.Forms.DockStyle.Fill;

            pnlTransLeft.Dock    = System.Windows.Forms.DockStyle.Left;
            pnlTransLeft.Width   = 430;
            pnlTransLeft.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            pnlTransDivider.Dock      = System.Windows.Forms.DockStyle.Left;
            pnlTransDivider.Width     = 6;

            pnlTransRight.Dock    = System.Windows.Forms.DockStyle.Fill;
            pnlTransRight.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            // ── LEFT panel ───────────────────────────────────────────────────
            lblSrcLangLbl.AutoSize = true;
            lblSrcLangLbl.Font     = fLabel;
            lblSrcLangLbl.Text     = "ภาษาต้นทาง";
            lblSrcLangLbl.Location = new System.Drawing.Point(0, 0);
            lblSrcLangLbl.Dock     = System.Windows.Forms.DockStyle.None;

            cmbSrcLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSrcLang.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            cmbSrcLang.Font          = fBody;
            cmbSrcLang.Size          = new System.Drawing.Size(280, 28);
            cmbSrcLang.Location      = new System.Drawing.Point(0, 20);
            cmbSrcLang.Anchor        = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;

            // swap button (between the two lang selectors)
            btnSwap.Size      = new System.Drawing.Size(64, 28);
            btnSwap.Location  = new System.Drawing.Point(290, 20);
            btnSwap.Text      = "⇌ สลับ";
            btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSwap.Font      = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            btnSwap.FlatAppearance.BorderSize = 0;
            btnSwap.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnSwap.Click    += btnSwap_Click;

            rtbSrc.Location    = new System.Drawing.Point(0, 56);
            rtbSrc.Size        = new System.Drawing.Size(406, 300);
            rtbSrc.Anchor      = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            rtbSrc.Font        = fMono;
            rtbSrc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbSrc.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            rtbSrc.Padding     = new System.Windows.Forms.Padding(8);

            btnSpeakSrc.Size      = new System.Drawing.Size(406, 30);
            btnSpeakSrc.Anchor    = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnSpeakSrc.Location  = new System.Drawing.Point(0, 362);
            btnSpeakSrc.Text      = "🔊  ฟังต้นทาง";
            btnSpeakSrc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSpeakSrc.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSpeakSrc.FlatAppearance.BorderSize = 0;
            btnSpeakSrc.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnSpeakSrc.Click    += btnSpeakSrc_Click;

            pnlTransLeft.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblSrcLangLbl, cmbSrcLang, btnSwap, rtbSrc, btnSpeakSrc });

            // ── RIGHT panel ──────────────────────────────────────────────────
            lblDstLangLbl.AutoSize = true;
            lblDstLangLbl.Font     = fLabel;
            lblDstLangLbl.Text     = "ภาษาปลายทาง";
            lblDstLangLbl.Location = new System.Drawing.Point(0, 0);

            cmbDstLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDstLang.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            cmbDstLang.Font          = fBody;
            cmbDstLang.Size          = new System.Drawing.Size(330, 28);
            cmbDstLang.Location      = new System.Drawing.Point(0, 20);
            cmbDstLang.Anchor        = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            rtbDst.Location    = new System.Drawing.Point(0, 56);
            rtbDst.Size        = new System.Drawing.Size(450, 260);
            rtbDst.Anchor      = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            rtbDst.Font        = fMono;
            rtbDst.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbDst.ReadOnly    = true;
            rtbDst.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            rtbDst.Padding     = new System.Windows.Forms.Padding(8);

            // phonetic panel (hidden until translation provides one)
            pnlPhonetic.Location = new System.Drawing.Point(0, 322);
            pnlPhonetic.Size     = new System.Drawing.Size(450, 34);
            pnlPhonetic.Anchor   = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlPhonetic.Padding  = new System.Windows.Forms.Padding(8, 4, 8, 4);
            pnlPhonetic.Visible  = false;

            lblPhoneticLbl.AutoSize = true;
            lblPhoneticLbl.Font     = fLabel;
            lblPhoneticLbl.Text     = "คำอ่าน: ";
            lblPhoneticLbl.Location = new System.Drawing.Point(0, 8);

            lblPhonetic.AutoSize = true;
            lblPhonetic.Font     = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Italic);
            lblPhonetic.Text     = "";
            lblPhonetic.Location = new System.Drawing.Point(60, 8);

            pnlPhonetic.Controls.AddRange(new System.Windows.Forms.Control[] { lblPhoneticLbl, lblPhonetic });

            // action buttons row (bottom of right panel)
            btnSpeakDst.Size      = new System.Drawing.Size(148, 30);
            btnSpeakDst.Anchor    = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSpeakDst.Location  = new System.Drawing.Point(0, 362);
            btnSpeakDst.Text      = "🔊  ฟังคำแปล";
            btnSpeakDst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSpeakDst.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSpeakDst.FlatAppearance.BorderSize = 0;
            btnSpeakDst.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnSpeakDst.Click    += btnSpeakDst_Click;

            btnCopyDst.Size      = new System.Drawing.Size(130, 30);
            btnCopyDst.Anchor    = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnCopyDst.Location  = new System.Drawing.Point(156, 362);
            btnCopyDst.Text      = "📋  คัดลอก";
            btnCopyDst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCopyDst.Font      = new System.Drawing.Font("Segoe UI", 9f);
            btnCopyDst.FlatAppearance.BorderSize = 0;
            btnCopyDst.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCopyDst.Click    += btnCopyDst_Click;

            btnSendToTTS.Size      = new System.Drawing.Size(148, 30);
            btnSendToTTS.Anchor    = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnSendToTTS.Location  = new System.Drawing.Point(302, 362);
            btnSendToTTS.Text      = "➡  ส่งไปที่ TTS";
            btnSendToTTS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSendToTTS.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            btnSendToTTS.FlatAppearance.BorderSize = 0;
            btnSendToTTS.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnSendToTTS.Click    += btnSendToTTS_Click;

            // status label (very bottom)
            lblTransStatus.Dock      = System.Windows.Forms.DockStyle.Bottom;
            lblTransStatus.Height    = 22;
            lblTransStatus.Font      = fSmall;
            lblTransStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTransStatus.Padding   = new System.Windows.Forms.Padding(4, 0, 0, 0);
            lblTransStatus.Text      = "พิมพ์หรือวางข้อความ แล้วกด 'แปลเลย!'";

            pnlTransRight.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblDstLangLbl, cmbDstLang, rtbDst, pnlPhonetic, btnSpeakDst, btnCopyDst, btnSendToTTS, lblTransStatus });

            pnlTransBody.Controls.AddRange(new System.Windows.Forms.Control[]
                { pnlTransRight, pnlTransDivider, pnlTransLeft });

            pnlTrans.Controls.AddRange(new System.Windows.Forms.Control[]
                { pnlTransBody, pnlTransTop });

            tabTranslate.Controls.Add(pnlTrans);

            // ══════════════════════════════════════════════════════════════════
            //  ASSEMBLE FORM
            // ══════════════════════════════════════════════════════════════════
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);

            ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSpeed).EndInit();
            ResumeLayout(false);
        }
    }
}

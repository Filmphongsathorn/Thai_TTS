using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using Windows.Media.SpeechSynthesis;
using Windows.Media.Playback;
using Windows.Media.Core;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Threading;
using System.IO;

namespace ThaiTTS
{
    public partial class Form1 : Form
    {
        // ── TTS Engine ────────────────────────────────────────────────────────
        private readonly List<MediaPlayer> _activePlayers = new List<MediaPlayer>();
        private CancellationTokenSource _playCts;

        // ── Global Hotkey ─────────────────────────────────────────────────────
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        private const int HOTKEY_ID = 9000;

        // ── HTTP (translation) ────────────────────────────────────────────────
        private static readonly HttpClient _http = new HttpClient();
        
        static Form1()
        {
            _http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        }

        // ── Theme ─────────────────────────────────────────────────────────────
        private bool _isDark = true;

        // ── Voice keywords ────────────────────────────────────────────────────
        private static readonly string[] ThaiKw = { "pattara", "thai" };
        private static readonly string[] EnKw   = { "zira", "david", "mark", "aria", "jenny" };
        private static readonly Regex    ThaiRx  = new Regex(@"[\u0E00-\u0E7F]", RegexOptions.Compiled);

        private readonly ToolTip _tip = new ToolTip();
        private readonly System.Windows.Forms.Timer _transTimer = new System.Windows.Forms.Timer { Interval = 600 };

        // ─────────────────────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
            try { this.Icon = new System.Drawing.Icon("appicon.ico"); } catch { }
            PopulateVoiceCombo();
            PopulateLangCombos();
            InitSynth();
            WireEvents();
            ApplyTheme(true);
            
            // Register Ctrl + Shift + S
            RegisterHotKey(this.Handle, HOTKEY_ID, 0x0002 | 0x0004, 0x53); 
        }

        // ═════════════════════════════════════════════════════════════════════
        //  THEME
        // ═════════════════════════════════════════════════════════════════════

        private static class C
        {
            // Dark palette
            public static Color DBg0  = Color.FromArgb(15,  15,  22);
            public static Color DBg1  = Color.FromArgb(24,  24,  36);
            public static Color DBg2  = Color.FromArgb(34,  34,  50);
            public static Color DBg3  = Color.FromArgb(46,  46,  66);
            public static Color DAcc  = Color.FromArgb(99,  179, 237);
            public static Color DT1   = Color.FromArgb(228, 232, 240);
            public static Color DT2   = Color.FromArgb(138, 143, 168);

            // Light palette
            public static Color LBg0  = Color.FromArgb(244, 246, 252);
            public static Color LBg1  = Color.FromArgb(255, 255, 255);
            public static Color LBg2  = Color.FromArgb(233, 237, 250);
            public static Color LBg3  = Color.FromArgb(215, 221, 240);
            public static Color LAcc  = Color.FromArgb(37,  99,  235);
            public static Color LT1   = Color.FromArgb(18,  18,  40);
            public static Color LT2   = Color.FromArgb(88,  93,  128);

            // Shared status colours
            public static Color Ok    = Color.FromArgb(34,  197, 94);
            public static Color Warn  = Color.FromArgb(234, 179, 8);
            public static Color Err   = Color.FromArgb(220, 38,  38);
            public static Color Info  = Color.FromArgb(99,  179, 237);
        }

        private void ApplyTheme(bool dark)
        {
            _isDark = dark;

            Color bg0 = dark ? C.DBg0 : C.LBg0;
            Color bg1 = dark ? C.DBg1 : C.LBg1;
            Color bg2 = dark ? C.DBg2 : C.LBg2;
            Color bg3 = dark ? C.DBg3 : C.LBg3;
            Color acc = dark ? C.DAcc : C.LAcc;
            Color t1  = dark ? C.DT1  : C.LT1;
            Color t2  = dark ? C.DT2  : C.LT2;

            // Form & header
            BackColor              = bg0;
            ForeColor              = t1;
            pnlHeader.BackColor    = bg1;
            lblTitle.ForeColor     = acc;
            lblSubtitle.ForeColor  = t2;
            btnTheme.BackColor     = bg3;
            btnTheme.ForeColor     = t1;
            btnTheme.Text          = dark ? "☀  Light" : "🌙  Dark";
            btnTheme.FlatAppearance.BorderColor = bg3;
            
            btnMiniMode.BackColor  = bg3;
            btnMiniMode.ForeColor  = t1;
            btnMiniMode.FlatAppearance.BorderColor = bg3;

            lblStateBadge.ForeColor = t2;

            // Tab strip
            tabMain.BackColor = bg0;

            // ── TTS Panel ──
            pnlSidebar.BackColor = bg1;

            // Voice card
            cardVoice.BackColor      = bg2;
            lblVoiceLbl.ForeColor    = t2;
            cmbVoice.BackColor       = bg3;
            cmbVoice.ForeColor       = t1;

            // Auto-detect
            btnAutoDetect.BackColor  = bg3;
            btnAutoDetect.ForeColor  = acc;
            btnAutoDetect.FlatAppearance.BorderColor = bg3;

            // Volume card
            cardVolume.BackColor     = bg2;
            lblVolLbl.ForeColor      = t2;
            lblVolVal.ForeColor      = acc;
            trkVolume.BackColor      = bg2;

            // Speed card
            cardSpeed.BackColor      = bg2;
            lblSpdLbl.ForeColor      = t2;
            lblSpdVal.ForeColor      = acc;
            trkSpeed.BackColor       = bg2;

            // Pitch card
            cardPitch.BackColor      = bg2;
            lblPitchLbl.ForeColor    = t2;
            lblPitchVal.ForeColor    = acc;
            trkPitch.BackColor       = bg2;

            // Buttons
            pnlBtns.BackColor        = bg1;
            btnClearTTS.BackColor    = bg3;
            btnClearTTS.ForeColor    = t2;
            btnClearTTS.FlatAppearance.BorderColor = bg3;
            
            btnExport.BackColor      = acc;
            btnExport.ForeColor      = dark ? Color.FromArgb(8, 20, 40) : Color.White;
            btnExport.FlatAppearance.BorderColor = acc;
            
            btnOpen.BackColor        = bg3;
            btnOpen.ForeColor        = t1;
            btnOpen.FlatAppearance.BorderColor = bg3;
            
            btnSaveTxt.BackColor     = bg3;
            btnSaveTxt.ForeColor     = t1;
            btnSaveTxt.FlatAppearance.BorderColor = bg3;

            // Status bar
            cardStatus.BackColor     = bg2;
            lblStatus.ForeColor      = t2;

            // Text area
            rtbText.BackColor        = bg2;
            rtbText.ForeColor        = t1;
            lblHint.ForeColor        = dark ? Color.FromArgb(68, 72, 100) : Color.FromArgb(172, 176, 204);

            // ── Translate Panel ──
            pnlTrans.BackColor          = bg0;
            pnlTransTop.BackColor       = bg1;
            lblTransTitle.ForeColor     = acc;

            pnlTransLeft.BackColor      = bg1;
            pnlTransRight.BackColor     = bg1;
            pnlTransDivider.BackColor   = bg0;

            lblSrcLangLbl.ForeColor     = t2;
            lblDstLangLbl.ForeColor     = t2;
            cmbSrcLang.BackColor        = bg3;
            cmbSrcLang.ForeColor        = t1;
            cmbDstLang.BackColor        = bg3;
            cmbDstLang.ForeColor        = t1;

            rtbSrc.BackColor            = bg2;
            rtbSrc.ForeColor            = t1;
            rtbDst.BackColor            = bg2;
            rtbDst.ForeColor            = t1;

            btnSwap.BackColor           = bg3;
            btnSwap.ForeColor           = t1;
            btnSwap.FlatAppearance.BorderColor = bg3;

            btnTranslate.BackColor      = acc;
            btnTranslate.ForeColor      = dark ? Color.FromArgb(8, 20, 40) : Color.White;
            btnTranslate.FlatAppearance.BorderColor = acc;

            btnSpeakSrc.BackColor       = bg3;
            btnSpeakSrc.ForeColor       = acc;
            btnSpeakSrc.FlatAppearance.BorderColor = bg3;

            btnSpeakDst.BackColor       = bg3;
            btnSpeakDst.ForeColor       = acc;
            btnSpeakDst.FlatAppearance.BorderColor = bg3;

            btnCopyDst.BackColor        = bg3;
            btnCopyDst.ForeColor        = t2;
            btnCopyDst.FlatAppearance.BorderColor = bg3;

            btnSendToTTS.BackColor      = C.Ok;
            btnSendToTTS.ForeColor      = Color.FromArgb(8, 36, 18);
            btnSendToTTS.FlatAppearance.BorderColor = C.Ok;

            pnlPhonetic.BackColor       = bg2;
            lblPhoneticLbl.ForeColor    = t2;
            lblPhonetic.ForeColor       = dark ? Color.FromArgb(180, 200, 255) : Color.FromArgb(50, 80, 200);

            lblTransStatus.ForeColor    = t2;
        }

        // ═════════════════════════════════════════════════════════════════════
        //  INIT
        // ═════════════════════════════════════════════════════════════════════

        private void InitSynth()
        {
            // Removed global synth events since we use transient synths now
        }

        private void PopulateVoiceCombo()
        {
            // Add Google Fallbacks
            cmbVoice.Items.Add(new VoiceItem("✨ AI: 🇹🇭 หนูน้อยหมวกแดง (F5-TTS Local)", true));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Microsoft (Premwadee Neural)", "th-TH-PremwadeeNeural", true));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Microsoft (Niwat Neural)", "th-TH-NiwatNeural", true));
            cmbVoice.Items.Add(new VoiceItem("🌐 เสียง Google / สิริ (ไทย)", "th"));
            cmbVoice.Items.Add(new VoiceItem("🌐 เสียงสิริ 2 (สิริ แบบที่ 2)", "th"));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Google (ภาษาอังกฤษ - US)", "en-US"));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Google (ภาษาอังกฤษ - UK)", "en-GB"));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Google (ภาษาญี่ปุ่น - JP)", "ja"));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Google (ภาษาเกาหลี - KR)", "ko"));
            cmbVoice.Items.Add(new VoiceItem("☁ เสียง Google (ภาษาจีน - CN)", "zh-CN"));

            var voices = SpeechSynthesizer.AllVoices
                .OrderBy(VoicePriority).ThenBy(v => v.DisplayName).ToList();
            foreach (var v in voices) cmbVoice.Items.Add(new VoiceItem(v));
            cmbVoice.SelectedIndex = 0;
        }

        private static int VoicePriority(VoiceInformation vi)
        {
            string n = vi.DisplayName.ToLower();
            if (ThaiKw.Any(k => n.Contains(k)) || vi.Language.StartsWith("th", StringComparison.OrdinalIgnoreCase)) return 0;
            if (EnKw.Any(k => n.Contains(k)) || vi.Language.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return 1;
            return 2;
        }

        private void PopulateLangCombos()
        {
            var list = new LangItem[]
            {
                new("auto", "🌐 Auto-detect"),
                new("th",   "🇹🇭 ภาษาไทย"),
                new("en",   "🇺🇸 English"),
                new("zh-CN","🇨🇳 中文 (Simplified)"),
                new("ja",   "🇯🇵 日本語"),
                new("ko",   "🇰🇷 한국어"),
                new("fr",   "🇫🇷 Français"),
                new("de",   "🇩🇪 Deutsch"),
                new("es",   "🇪🇸 Español"),
                new("ru",   "🇷🇺 Русский"),
                new("vi",   "🇻🇳 Tiếng Việt"),
                new("ar",   "🇸🇦 العربية"),
            };
            cmbSrcLang.Items.AddRange(list);
            cmbDstLang.Items.AddRange(list);
            cmbSrcLang.SelectedIndex = 1; // th
            cmbDstLang.SelectedIndex = 2; // en
        }

        private void WireEvents()
        {
            trkVolume.Scroll += (s, e) => { lblVolVal.Text = trkVolume.Value.ToString(); };
            trkSpeed.Scroll  += (s, e) => { lblSpdVal.Text = trkSpeed.Value > 0 ? $"+{trkSpeed.Value}" : trkSpeed.Value.ToString(); };
            trkPitch.Scroll  += (s, e) => { lblPitchVal.Text = trkPitch.Value > 0 ? $"+{trkPitch.Value}" : trkPitch.Value.ToString(); };

            cmbVoice.SelectedIndexChanged += (s, e) => {
                var vi = cmbVoice.SelectedItem as VoiceItem;
                if (vi != null && vi.IsGoogle)
                {
                    trkPitch.Enabled = false;
                    lblPitchLbl.Text = "โทนเสียง (ไม่รองรับสิริ)";
                    lblPitchLbl.ForeColor = Color.Gray;
                }
                else
                {
                    trkPitch.Enabled = true;
                    lblPitchLbl.Text = "โทนเสียง (PITCH)";
                    lblPitchLbl.ForeColor = _isDark ? Color.FromArgb(203, 213, 225) : Color.FromArgb(71, 85, 105);
                }
            };

            rtbText.TextChanged += (s, e) => lblHint.Visible = string.IsNullOrEmpty(rtbText.Text);

            _transTimer.Tick += (s, e) =>
            {
                _transTimer.Stop();
                if (rtbSrc.Text.Trim().Length > 0)
                    btnTranslate.PerformClick();
                else
                {
                    rtbDst.Clear();
                    lblPhonetic.Text = "";
                    pnlPhonetic.Visible = false;
                }
            };
            rtbSrc.TextChanged += (s, e) =>
            {
                _transTimer.Stop();
                _transTimer.Start();
            };

            _tip.SetToolTip(btnPlay,      "เล่น / สแปมเสียงรัวๆ");
            _tip.SetToolTip(btnStop,      "หยุดเสียงทั้งหมด");
            _tip.SetToolTip(btnAutoDetect,"ตรวจจับภาษาอัตโนมัติ");
            _tip.SetToolTip(btnTheme,     "สลับธีมมืด/สว่าง");
            _tip.SetToolTip(btnSendToTTS, "ส่งคำแปลไปยังแท็บ TTS");
            _tip.SetToolTip(btnSwap,      "สลับภาษาต้นทาง/ปลายทาง");
        }

        // ═════════════════════════════════════════════════════════════════════
        //  TTS HANDLERS
        // ═════════════════════════════════════════════════════════════════════

        private void btnTheme_Click(object sender, EventArgs e) => ApplyTheme(!_isDark);

        private bool _isMiniMode = false;
        private void btnMiniMode_Click(object sender, EventArgs e)
        {
            _isMiniMode = !_isMiniMode;
            if (_isMiniMode)
            {
                pnlSidebar.Visible = false;
                pnlHeader.Height = 40;
                lblSubtitle.Visible = false;
                btnTheme.Visible = false;
                tabMain.Padding = new Point(0, 0);
                this.TopMost = true;
                this.Size = new Size(400, 300);
            }
            else
            {
                pnlSidebar.Visible = true;
                pnlHeader.Height = 68;
                lblSubtitle.Visible = true;
                btnTheme.Visible = true;
                tabMain.Padding = new Point(14, 6);
                this.TopMost = false;
                this.Size = new Size(960, 720);
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            Speak(rtbText.Text);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_playCts != null)
            {
                _playCts.Cancel();
            }
            lock (_activePlayers)
            {
                foreach (var p in _activePlayers) 
                {
                    try { p.Pause(); p.Source = null; } catch { }
                }
                _activePlayers.Clear();
            }
            rtbText.Select(0, 0);
            rtbText.SelectionBackColor = rtbText.BackColor;
            SetStatus("⏹ หยุดเสียงทั้งหมดแล้ว", C.DT2);
        }
        
        private void btnAutoDetect_Click(object sender, EventArgs e) => AutoPickVoice(rtbText.Text);
        private void btnClearTTS_Click(object sender, EventArgs e) { rtbText.Clear(); rtbText.Focus(); }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            string text = rtbText.Text.Trim();
            if (string.IsNullOrEmpty(text)) { SetStatus("⚠ ไม่มีข้อความให้เซฟ", C.Warn); return; }
            if (cmbVoice.SelectedItem == null) { SetStatus("⚠ กรุณาเลือกเสียง", C.Warn); return; }

            var vi = (VoiceItem)cmbVoice.SelectedItem;
            using var sfd = new SaveFileDialog();
            sfd.Filter = vi.IsGoogle ? "MP3 Audio (*.mp3)|*.mp3" : "WAV Audio (*.wav)|*.wav";
            sfd.FileName = "ThaiTTS_Audio";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                btnExport.Enabled = false;
                SetStatus("⏳ กำลังบันทึกไฟล์เสียง...", C.Warn);
                try
                {
                    if (vi.IsGoogle)
                    {
                        var chunks = ChunkTextForGoogle(text);
                        using var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                        foreach (var chunk in chunks)
                        {
                            if (string.IsNullOrEmpty(chunk)) continue;
                            string url = $"https://translate.google.com/translate_tts?ie=UTF-8&tl={vi.GoogleLang}&client=tw-ob&q={Uri.EscapeDataString(chunk)}";
                            var bytes = await _http.GetByteArrayAsync(url);
                            await fs.WriteAsync(bytes, 0, bytes.Length);
                        }
                    }
                    else
                    {
                        using var synth = new SpeechSynthesizer();
                        synth.Voice = vi.Info!;
                        double rate = 1.0;
                        if (trkSpeed.Value < 0) rate = 1.0 - (Math.Abs(trkSpeed.Value) / 10.0) * 0.5;
                        else if (trkSpeed.Value > 0) rate = 1.0 + (trkSpeed.Value / 10.0) * 1.5;
                        synth.Options.SpeakingRate = rate;
                        
                        double pitch = 1.0;
                        if (trkPitch.Value < 0) pitch = 1.0 - (Math.Abs(trkPitch.Value) / 10.0) * 0.5;
                        else if (trkPitch.Value > 0) pitch = 1.0 + (trkPitch.Value / 10.0) * 1.0;
                        synth.Options.AudioPitch = pitch;

                        var stream = await synth.SynthesizeTextToStreamAsync(text);
                        using var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                        await stream.AsStreamForRead().CopyToAsync(fs);
                    }
                    SetStatus("✔ บันทึกเสียงเรียบร้อย!", C.Ok);
                }
                catch (Exception ex) { SetStatus($"❌ เซฟล้มเหลว: {ex.Message}", C.Err); }
                finally { btnExport.Enabled = true; }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try { rtbText.Text = File.ReadAllText(ofd.FileName); SetStatus("📂 เปิดไฟล์เรียบร้อย", C.Ok); }
                catch (Exception ex) { SetStatus($"❌ เปิดไฟล์ล้มเหลว: {ex.Message}", C.Err); }
            }
        }

        private void btnSaveTxt_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Text Files (*.txt)|*.txt", FileName = "Script" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try { File.WriteAllText(sfd.FileName, rtbText.Text); SetStatus("💾 เซฟข้อความเรียบร้อย", C.Ok); }
                catch (Exception ex) { SetStatus($"❌ เซฟไฟล์ล้มเหลว: {ex.Message}", C.Err); }
            }
        }

        private async void Speak(string text)
        {
            text = text.Trim();
            if (string.IsNullOrEmpty(text)) { SetStatus("⚠ ไม่มีข้อความ", C.Warn); return; }
            if (cmbVoice.SelectedItem == null) { SetStatus("⚠ ยังไม่ได้เลือกเสียง", C.Warn); return; }
            try
            {
                btnStop_Click(this, EventArgs.Empty);
                _playCts = new CancellationTokenSource();
                var token = _playCts.Token;

                var vi = (VoiceItem)cmbVoice.SelectedItem;
                SetStatus($"▶ กำลังพูดด้วยเสียง {vi.Name}", C.Ok);

                if (vi.IsF5TTS)
                {
                    await PlayF5TTSAsync(text, token);
                    return;
                }

                if (vi.IsEdge)
                {
                    await PlayEdgeTTSAsync(text, vi.EdgeName, token);
                    return;
                }

                if (vi.IsGoogle)
                {
                    try
                    {
                        var chunks = ChunkTextForGoogle(text);
                        int searchStartIndex = 0;
                        Task<byte[]> nextDownloadTask = null;

                        for (int i = 0; i < chunks.Count; i++)
                        {
                            if (token.IsCancellationRequested) break;
                            string chunk = chunks[i];
                            if (string.IsNullOrEmpty(chunk)) continue;

                            byte[] bytes;
                            if (nextDownloadTask != null)
                            {
                                bytes = await nextDownloadTask;
                            }
                            else
                            {
                                string url = $"https://translate.google.com/translate_tts?ie=UTF-8&tl={vi.GoogleLang}&client=tw-ob&q={Uri.EscapeDataString(chunk)}";
                                bytes = await _http.GetByteArrayAsync(url);
                            }

                            if (token.IsCancellationRequested) break;

                            // Prefetch next
                            if (i + 1 < chunks.Count)
                            {
                                string nextChunk = chunks[i + 1];
                                string nextUrl = $"https://translate.google.com/translate_tts?ie=UTF-8&tl={vi.GoogleLang}&client=tw-ob&q={Uri.EscapeDataString(nextChunk)}";
                                nextDownloadTask = _http.GetByteArrayAsync(nextUrl);
                            }

                            await PlayBytesWithMediaPlayerAsync(bytes, trkVolume.Value / 100.0, trkSpeed.Value, token);
                        }
                        
                        if (!token.IsCancellationRequested)
                            SetStatus("✔ เล่นข้อความจบแล้ว", C.Ok);
                    }
                    catch (Exception ex) { SetStatus($"❌ โหลดเสียงไม่สำเร็จ: {ex.Message}", C.Err); }
                    return;
                }
                
                // Offline TTS Chunking & Prefetching
                var offChunks = ChunkTextForGoogle(text);
                int offSearchStartIndex = 0;
                
                var synth = new SpeechSynthesizer();
                synth.Voice = vi.Info!;
                
                double rate = 1.0;
                if (trkSpeed.Value < 0) rate = 1.0 - (Math.Abs(trkSpeed.Value) / 10.0) * 0.5;
                else if (trkSpeed.Value > 0) rate = 1.0 + (trkSpeed.Value / 10.0) * 1.5;
                synth.Options.SpeakingRate = rate;
                
                double pitch = 1.0;
                if (trkPitch.Value < 0) pitch = 1.0 - (Math.Abs(trkPitch.Value) / 10.0) * 0.5;
                else if (trkPitch.Value > 0) pitch = 1.0 + (trkPitch.Value / 10.0) * 1.0;
                synth.Options.AudioPitch = pitch;

                Task<SpeechSynthesisStream> nextSynthTask = null;

                for (int i = 0; i < offChunks.Count; i++)
                {
                    if (token.IsCancellationRequested) break;
                    string chunk = offChunks[i];
                    if (string.IsNullOrEmpty(chunk)) continue;

                    SpeechSynthesisStream stream;
                    if (nextSynthTask != null)
                    {
                        stream = await nextSynthTask;
                    }
                    else
                    {
                        stream = await synth.SynthesizeTextToStreamAsync(chunk);
                    }

                    if (token.IsCancellationRequested) return;

                    if (i + 1 < offChunks.Count)
                    {
                        nextSynthTask = synth.SynthesizeTextToStreamAsync(offChunks[i + 1]).AsTask();
                    }

                    await PlayOfflineStreamAsync(stream, trkVolume.Value / 100.0, token);
                }
                
                synth.Dispose();
                
                if (!token.IsCancellationRequested)
                    SetStatus("✔ เล่นข้อความจบแล้ว", C.Ok);
            }
            catch (Exception ex) { SetStatus($"❌ {ex.Message}", C.Err); }
        }

        private List<string> ChunkTextForGoogle(string text)
        {
            var list = new List<string>();
            int max = 150;
            while (text.Length > max)
            {
                int breakIndex = text.LastIndexOfAny(new[] { ' ', '\n', '\r', '。', '！', '？' }, max);
                if (breakIndex <= 0) breakIndex = max;
                
                list.Add(text.Substring(0, breakIndex).Trim());
                text = text.Substring(breakIndex).TrimStart();
            }
            if (text.Length > 0) list.Add(text.Trim());
            return list;
        }

        private async Task PlayEdgeTTSAsync(string text, string edgeVoice, CancellationToken token)
        {
            try
            {
                SetStatus("กำลังดาวน์โหลดเสียง Microsoft Neural...", C.DT2);
                string outFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "edge_tts_out.mp3");
                if (System.IO.File.Exists(outFile)) System.IO.File.Delete(outFile);

                string edgeCli = System.IO.Path.Combine(Application.StartupPath, "backend", "venv", "Scripts", "edge-tts.exe");
                if (!System.IO.File.Exists(edgeCli))
                {
                    edgeCli = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "backend", "venv", "Scripts", "edge-tts.exe");
                    if (!System.IO.File.Exists(edgeCli))
                    {
                        edgeCli = @"C:\Users\filmz\Downloads\ThaiTTS\ThaiTTS\backend\venv\Scripts\edge-tts.exe";
                        if (!System.IO.File.Exists(edgeCli)) edgeCli = "edge-tts";
                    }
                }
                
                // Rate string e.g. +10% or -10%
                string rateStr = "";
                int speed = trkSpeed.Value;
                if (speed != 0)
                {
                    int percentage = speed * 10;
                    rateStr = $"--rate {(percentage > 0 ? "+" : "")}{percentage}%";
                }

                string volumeStr = "";
                double vol = trkVolume.Value / 100.0;
                if (vol < 1.0)
                {
                    int vDrop = (int)((1.0 - vol) * -100);
                    volumeStr = $"--volume {vDrop}%";
                }
                
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = edgeCli,
                    Arguments = $"-v {edgeVoice} {rateStr} {volumeStr} -t \"{text.Replace("\"", "\\\"")}\" --write-media \"{outFile}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                
                using (var p = System.Diagnostics.Process.Start(psi))
                {
                    if (p != null) await p.WaitForExitAsync(token);
                }

                if (System.IO.File.Exists(outFile))
                {
                    byte[] audioBytes = await System.IO.File.ReadAllBytesAsync(outFile, token);
                    SetStatus($"🔊 กำลังเล่นเสียง...", C.Ok);
                    // We already applied speed/volume via edge-tts arguments, so pass normal values to player
                    await PlayBytesWithMediaPlayerAsync(audioBytes, 1.0, 0, token);
                }
                else
                {
                    SetStatus("❌ ไม่สามารถดึงเสียงจาก Microsoft ได้ (เช็คอินเทอร์เน็ต)", C.Err);
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    MessageBox.Show("Edge TTS Error:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetStatus("พร้อมใช้งาน", C.Ok);
            }
        }

        private async Task PlayF5TTSAsync(string text, CancellationToken token)
        {
            try
            {
                string refAudioPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "red_hood_ref.wav");
                string refText = "นี่คือเสียงต้นฉบับค่ะ";
                
                if (!System.IO.File.Exists(refAudioPath))
                {
                    using (var synth = new System.Speech.Synthesis.SpeechSynthesizer())
                    {
                        var voice = synth.GetInstalledVoices().FirstOrDefault(v => v.VoiceInfo.Culture.Name.StartsWith("th"))?.VoiceInfo.Name;
                        if (voice != null) synth.SelectVoice(voice);
                        synth.SetOutputToWaveFile(refAudioPath);
                        synth.Speak(refText);
                        synth.SetOutputToDefaultAudioDevice();
                    }
                }
                
                SetStatus("กำลังให้ AI สร้างเสียง (อาจใช้เวลาสักครู่)...", C.DT2);
                
                var payload = new
                {
                    text = text,
                    ref_audio_path = refAudioPath,
                    ref_text = refText
                };
                
                string json = System.Text.Json.JsonSerializer.Serialize(payload);
                var content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                using var client = new System.Net.Http.HttpClient();
                client.Timeout = TimeSpan.FromMinutes(5);
                var response = await client.PostAsync("http://127.0.0.1:5050/generate", content, token);
                
                if (response.IsSuccessStatusCode)
                {
                    byte[] audioBytes = await response.Content.ReadAsByteArrayAsync();
                    double vol = trkVolume.Value / 100.0;
                    int spd = trkSpeed.Value;
                    SetStatus($"🔊 กำลังเล่นเสียง...", C.Ok);
                    await PlayBytesWithMediaPlayerAsync(audioBytes, vol, spd, token);
                }
                else
                {
                    string errorMsg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("F5-TTS Error: " + errorMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    MessageBox.Show("F5-TTS Server might not be running.\n\n" + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetStatus("พร้อมใช้งาน", C.Ok);
            }
        }

        private async Task PlayBytesWithMediaPlayerAsync(byte[] bytes, double volume, int speed, CancellationToken token)
        {
            if (bytes == null || bytes.Length == 0) return;

            var tcs = new TaskCompletionSource<bool>();
            using var reg = token.Register(() => tcs.TrySetResult(false));

            var memStream = new Windows.Storage.Streams.InMemoryRandomAccessStream();
            using (var writer = new Windows.Storage.Streams.DataWriter(memStream.GetOutputStreamAt(0)))
            {
                writer.WriteBytes(bytes);
                await writer.StoreAsync();
                writer.DetachStream();
            }
            memStream.Seek(0);

            var player = new MediaPlayer();
            player.Volume = volume;
            
            double rate = 1.0;
            if (speed < 0) rate = 1.0 - (Math.Abs(speed) / 10.0) * 0.5;
            else if (speed > 0) rate = 1.0 + (speed / 10.0) * 1.5;
            
            player.MediaOpened += (s, ev) => {
                player.PlaybackSession.PlaybackRate = rate;
            };
            
            player.Source = MediaSource.CreateFromStream(memStream, "audio/mpeg");
            
            lock (_activePlayers) _activePlayers.Add(player);
            
            player.MediaEnded += (s, ev) => {
                lock (_activePlayers) _activePlayers.Remove(player);
                try { player.Source = null; } catch { }
                try { memStream.Dispose(); } catch { }
                tcs.TrySetResult(true);
            };

            player.MediaFailed += (s, ev) => {
                lock (_activePlayers) _activePlayers.Remove(player);
                try { player.Source = null; } catch { }
                try { memStream.Dispose(); } catch { }
                tcs.TrySetResult(false);
            };
            
            player.Play();
            
            await tcs.Task;
            if (token.IsCancellationRequested)
            {
                try { player.Pause(); } catch { }
                try { player.Source = null; } catch { }
                try { memStream.Dispose(); } catch { }
            }
        }
        
        private async Task PlayOfflineStreamAsync(SpeechSynthesisStream stream, double volume, CancellationToken token)
        {
            var tcs = new TaskCompletionSource<bool>();
            using var reg = token.Register(() => tcs.TrySetResult(false));

            var player = new MediaPlayer();
            player.Volume = volume;
            
            player.Source = MediaSource.CreateFromStream(stream, stream.ContentType);
            
            lock (_activePlayers) _activePlayers.Add(player);
            
            player.MediaEnded += (s, ev) => {
                lock (_activePlayers) _activePlayers.Remove(player);
                try { player.Source = null; } catch { }
                try { stream.Dispose(); } catch { }
                tcs.TrySetResult(true);
            };

            player.MediaFailed += (s, ev) => {
                lock (_activePlayers) _activePlayers.Remove(player);
                try { player.Source = null; } catch { }
                try { stream.Dispose(); } catch { }
                tcs.TrySetResult(false);
            };
            
            player.Play();
            
            await tcs.Task;
            if (token.IsCancellationRequested)
            {
                try { player.Pause(); } catch { }
                try { player.Source = null; } catch { }
                try { stream.Dispose(); } catch { }
            }
        }

        private void AutoPickVoice(string text)
        {
            bool isThai = ThaiRx.IsMatch(text);
            VoiceItem? best = isThai
                ? (FindVoice(ThaiKw) ?? FindVoiceByCulture("th"))
                : (FindVoice(EnKw)   ?? FindVoiceByCulture("en-US"));
            if (best != null) { cmbVoice.SelectedItem = best; SetStatus($"🔍 เลือกเสียง: {best.Name}", C.Info); }
            else SetStatus("🔍 ไม่พบเสียงที่เหมาะสม", C.Warn);
        }

        private VoiceItem? FindVoice(string[] kw) =>
            cmbVoice.Items.OfType<VoiceItem>().FirstOrDefault(v => !v.IsGoogle && kw.Any(k => v.Info!.DisplayName.ToLower().Contains(k)));

        private VoiceItem? FindVoiceByCulture(string prefix) =>
            cmbVoice.Items.OfType<VoiceItem>().FirstOrDefault(v => !v.IsGoogle && v.Info!.Language.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

        // ═════════════════════════════════════════════════════════════════════
        //  SYNTH EVENTS
        // ═════════════════════════════════════════════════════════════════════

        // Synth events removed as we don't manage a single global state for spamming.

        private void SetStatus(string msg, Color col) { lblStatus.Text = msg; lblStatus.ForeColor = col; }

        // ═════════════════════════════════════════════════════════════════════
        //  TRANSLATE HANDLERS
        // ═════════════════════════════════════════════════════════════════════

        private void btnSwap_Click(object sender, EventArgs e)
        {
            (cmbSrcLang.SelectedIndex, cmbDstLang.SelectedIndex) = (cmbDstLang.SelectedIndex, cmbSrcLang.SelectedIndex);
            (rtbSrc.Text, rtbDst.Text) = (rtbDst.Text, rtbSrc.Text);
            lblPhonetic.Text = "";
            pnlPhonetic.Visible = false;
        }

        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            string src = rtbSrc.Text.Trim();
            if (string.IsNullOrEmpty(src)) { lblTransStatus.Text = "⚠ กรุณาใส่ข้อความก่อน"; lblTransStatus.ForeColor = C.Warn; return; }

            btnTranslate.Enabled = false;
            lblTransStatus.Text  = "⏳ กำลังแปล…";
            lblTransStatus.ForeColor = _isDark ? C.DT2 : C.LT2;
            rtbDst.Text = "";
            pnlPhonetic.Visible = false;

            try
            {
                string srcCode = ((LangItem)cmbSrcLang.SelectedItem!).Code;
                string dstCode = ((LangItem)cmbDstLang.SelectedItem!).Code;
                var result = await TranslateAsync(src, srcCode, dstCode);

                rtbDst.Text = result.Text;

                if (!string.IsNullOrWhiteSpace(result.Phonetic))
                {
                    lblPhonetic.Text    = result.Phonetic;
                    pnlPhonetic.Visible = true;
                }

                lblTransStatus.Text      = "✔ แปลเสร็จแล้ว";
                lblTransStatus.ForeColor = C.Ok;
            }
            catch (Exception ex)
            {
                lblTransStatus.Text      = $"❌ ผิดพลาด: {ex.Message}";
                lblTransStatus.ForeColor = C.Err;
            }
            finally { btnTranslate.Enabled = true; }
        }

        private void btnSpeakSrc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbSrc.Text)) return;
            btnStop_Click(this, EventArgs.Empty);

            bool th = ((LangItem)cmbSrcLang.SelectedItem!).Code == "th";
            PickVoiceForLang(th);
            tabMain.SelectedTab = tabTTS;
            Speak(rtbSrc.Text);
        }

        private void btnSpeakDst_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbDst.Text)) return;
            btnStop_Click(this, EventArgs.Empty);

            bool th = ((LangItem)cmbDstLang.SelectedItem!).Code == "th";
            PickVoiceForLang(th);
            tabMain.SelectedTab = tabTTS;
            Speak(rtbDst.Text);
        }

        private void btnCopyDst_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rtbDst.Text))
            {
                Clipboard.SetText(rtbDst.Text);
                lblTransStatus.Text      = "📋 คัดลอกแล้ว";
                lblTransStatus.ForeColor = C.Ok;
            }
        }

        private void btnSendToTTS_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rtbDst.Text))
            {
                rtbText.Text = rtbDst.Text;
                tabMain.SelectedTab = tabTTS;
                AutoPickVoice(rtbDst.Text);
            }
        }

        private void PickVoiceForLang(bool preferThai)
        {
            var best = preferThai
                ? (FindVoice(ThaiKw) ?? FindVoiceByCulture("th"))
                : (FindVoice(EnKw)   ?? FindVoiceByCulture("en-US"));
            if (best != null) cmbVoice.SelectedItem = best;
        }

        // ═════════════════════════════════════════════════════════════════════
        //  GOOGLE TRANSLATE  — unofficial free endpoint (no API key)
        // ═════════════════════════════════════════════════════════════════════

        private static async Task<(string Text, string Phonetic)> TranslateAsync(string text, string src, string dst)
        {
            // Uses the same endpoint browsers call — no API key, no cost
            string url = "https://translate.googleapis.com/translate_a/single" +
                         $"?client=gtx&sl={src}&tl={dst}&dt=t&dt=rm&dj=1&q={Uri.EscapeDataString(text)}";

            if (!_http.DefaultRequestHeaders.UserAgent.Any())
                _http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            string json = await resp.Content.ReadAsStringAsync();
            return ParseResponse(json);
        }

        private static (string Text, string Phonetic) ParseResponse(string json)
        {
            using var doc  = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var sb   = new StringBuilder();
            string phonetic = "";

            if (root.TryGetProperty("sentences", out var sents))
            {
                foreach (var s in sents.EnumerateArray())
                {
                    if (s.TryGetProperty("trans", out var t)) sb.Append(t.GetString());
                    if (string.IsNullOrEmpty(phonetic))
                    {
                        if (s.TryGetProperty("src_translit", out var p) && !string.IsNullOrWhiteSpace(p.GetString()))
                            phonetic = p.GetString()!;
                        else if (s.TryGetProperty("translit", out var p2) && !string.IsNullOrWhiteSpace(p2.GetString()))
                            phonetic = p2.GetString()!;
                    }
                }
            }
            return (sb.ToString(), phonetic);
        }

        // ═════════════════════════════════════════════════════════════════════
        //  MODELS
        // ═════════════════════════════════════════════════════════════════════

        private class VoiceItem
        {
            public VoiceInformation? Info { get; }
            public string Name { get; }
            public bool IsGoogle { get; }
            public string GoogleLang { get; }
            public bool IsEdge { get; }
            public string EdgeName { get; }
            public bool IsF5TTS { get; }

            public VoiceItem(VoiceInformation i) 
            { 
                Info = i; 
                Name = i.DisplayName; 
                IsGoogle = false; 
                GoogleLang = "";
                IsF5TTS = false;
                IsEdge = false;
                EdgeName = "";
            }
            
            public VoiceItem(string name, string lang = "th") 
            { 
                Name = name; 
                IsGoogle = true; 
                GoogleLang = lang;
                IsF5TTS = false;
                IsEdge = false;
                EdgeName = "";
            }
            
            public VoiceItem(string name, string edgeName, bool isEdge)
            {
                Name = name;
                IsGoogle = false;
                GoogleLang = "";
                IsF5TTS = false;
                IsEdge = isEdge;
                EdgeName = edgeName;
            }
            
            public VoiceItem(string name, bool isF5TTS)
            {
                Name = name;
                IsGoogle = false;
                GoogleLang = "";
                IsF5TTS = isF5TTS;
                IsEdge = false;
                EdgeName = "";
            }
            
            public override string ToString() => (IsGoogle || IsF5TTS || IsEdge) ? $"{Name}" : $"{Name}  [{Info?.Language}]";
        }

        private class LangItem
        {
            public string Code { get; }
            private string Display { get; }
            public LangItem(string code, string display) { Code = code; Display = display; }
            public override string ToString() => Display;
        }

        // ═════════════════════════════════════════════════════════════════════
        //  CLEANUP
        // ═════════════════════════════════════════════════════════════════════

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            btnStop_Click(this, EventArgs.Empty);
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            base.OnFormClosing(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == HOTKEY_ID)
            {
                if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        this.Activate();
                        if (this.WindowState == FormWindowState.Minimized) this.WindowState = FormWindowState.Normal;
                        tabMain.SelectedTab = tabTTS;
                        rtbText.Text = text;
                        btnStop_Click(this, EventArgs.Empty);
                        AutoPickVoice(text);
                        Speak(text);
                    }
                }
            }
            base.WndProc(ref m);
        }
    }
}

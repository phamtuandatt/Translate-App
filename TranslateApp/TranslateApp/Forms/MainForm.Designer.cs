using System;
using System.Drawing;
using System.Windows.Forms;
using TranslateApp.Services;

namespace TranslateApp.Forms
{
    public partial class MainForm
    {
        private Panel pnlHeader;
        private Panel pnlMain;
        private Panel pnlToolbar;
        private Label lblTitle;
        private Label lblSourceLang;
        private Label lblTargetLang;
        private Button btnSwapLang;
        private TextBox txtSource;
        private TextBox txtResult;
        private Button btnTranslate;
        private Button btnClear;
        private Button btnCopy;
        private Button btnSpeakSource;
        private Button btnSpeakResult;
        private Button btnFavorite;
        private Button btnHistory;
        private Button btnDictionary;
        private Button btnOpenFile;
        private Button btnSaveFile;
        private Label lblCharCount;
        private ListBox lstSuggestions;
        private Label lblDetectedLang;
        private CheckBox chkAutoDetect;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatus;
        private ToolStripStatusLabel toolStripDbStatus;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "🌐 Ứng dụng Dịch Anh - Việt";
            this.Size = new Size(950, 800);
            this.MinimumSize = new Size(800, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.Icon = SystemIcons.Application;

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(37, 99, 235),
                Padding = new Padding(20, 0, 20, 0)
            };

            lblTitle = new Label
            {
                Text = "🌐  Dịch Anh - Việt",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(400, 50),
                Location = new Point(20, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblTitle);

            btnHistory = CreateHeaderButton("📋 Lịch sử", 570, BtnHistory_Click);
            btnDictionary = CreateHeaderButton("📖 Từ điển", 700, BtnDictionary_Click);
            pnlHeader.Controls.Add(btnHistory);
            pnlHeader.Controls.Add(btnDictionary);
            this.Controls.Add(pnlHeader);

            pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(15, 8, 15, 8)
            };

            lblSourceLang = new Label
            {
                Text = "🇬🇧 Tiếng Anh",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(20, 15),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            btnSwapLang = new Button
            {
                Text = "⇄",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Size = new Size(50, 38),
                Location = new Point(420, 8),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSwapLang.FlatAppearance.BorderSize = 0;
            btnSwapLang.Click += BtnSwapLang_Click;

            lblTargetLang = new Label
            {
                Text = "🇻🇳 Tiếng Việt",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(500, 15),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            chkAutoDetect = new CheckBox
            {
                Text = "Tự động phát hiện",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(750, 17),
                AutoSize = true,
                Checked = true
            };

            pnlToolbar.Controls.AddRange(new Control[] { lblSourceLang, btnSwapLang, lblTargetLang, chkAutoDetect });
            this.Controls.Add(pnlToolbar);

            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15)
            };

            txtSource = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 12F),
                Location = new Point(15, 15),
                Size = new Size(440, 270),
                BorderStyle = BorderStyle.FixedSingle,
                AcceptsReturn = true
            };
            txtSource.TextChanged += TxtSource_TextChanged;
            txtSource.KeyDown += TxtSource_KeyDown;

            btnSpeakSource = CreateIconButton("🔊", new Point(15, 295), "Phát âm");
            btnSpeakSource.Click += (s, e) => TextToSpeechService.Speak(txtSource.Text, _sourceLang);

            btnClear = CreateIconButton("🗑️", new Point(55, 295), "Xóa");
            btnClear.Click += (s, e) => { txtSource.Clear(); txtResult.Clear(); };

            btnOpenFile = CreateIconButton("📂", new Point(95, 295), "Mở file");
            btnOpenFile.Click += BtnOpenFile_Click;

            lblCharCount = new Label
            {
                Text = "0 ký tự",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Location = new Point(350, 298),
                AutoSize = true
            };

            lblDetectedLang = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(145, 298),
                AutoSize = true
            };

            txtResult = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 12F),
                Location = new Point(480, 15),
                Size = new Size(440, 270),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(249, 250, 251)
            };

            btnSpeakResult = CreateIconButton("🔊", new Point(480, 295), "Phát âm");
            btnSpeakResult.Click += (s, e) => TextToSpeechService.Speak(txtResult.Text, _targetLang);

            btnCopy = CreateIconButton("📋", new Point(520, 295), "Sao chép");
            btnCopy.Click += BtnCopy_Click;

            btnFavorite = CreateIconButton("⭐", new Point(560, 295), "Lưu yêu thích");
            btnFavorite.Click += BtnFavorite_Click;

            btnSaveFile = CreateIconButton("💾", new Point(600, 295), "Lưu file");
            btnSaveFile.Click += BtnSaveFile_Click;

            btnTranslate = new Button
            {
                Text = "🔄  DỊCH",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(890, 50),
                Location = new Point(15, 335),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnTranslate.FlatAppearance.BorderSize = 0;
            btnTranslate.Click += BtnTranslate_Click;

            lstSuggestions = new ListBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, 395),
                Size = new Size(440, 180),
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle
            };
            lstSuggestions.DoubleClick += LstSuggestions_DoubleClick;

            pnlMain.Controls.AddRange(new Control[] {
                txtSource, btnSpeakSource, btnClear, btnOpenFile, lblCharCount, lblDetectedLang,
                txtResult, btnSpeakResult, btnCopy, btnFavorite, btnSaveFile,
                btnTranslate, lstSuggestions
            });

            this.Controls.Add(pnlMain);

            statusStrip = new StatusStrip();
            toolStripStatus = new ToolStripStatusLabel("Sẵn sàng");
            toolStripDbStatus = new ToolStripStatusLabel("") { Alignment = ToolStripItemAlignment.Right };
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatus, toolStripDbStatus });
            this.Controls.Add(statusStrip);

            this.Resize += MainForm_Resize;

            this.ResumeLayout(false);
            this.PerformLayout();

            AdjustLayout();
        }
    }
}
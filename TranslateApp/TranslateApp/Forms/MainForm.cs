using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TranslateApp.Models;
using TranslateApp.Services;

namespace TranslateApp.Forms
{
    public partial class MainForm : Form
    {
        private string _sourceLang = "en";
        private string _targetLang = "vi";
        private Timer _autoDetectTimer;
        private Timer _suggestionTimer;
        public MainForm()
        {
            InitializeComponent();
            SetupTimers();
            CheckDatabaseConnection();
        }

        private Button CreateHeaderButton(string text, int x, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(x, 18),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private Button CreateIconButton(string text, Point location, string tooltip)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                Size = new Size(35, 30),
                Location = location,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            var tip = new ToolTip();
            tip.SetToolTip(btn, tooltip);
            return btn;
        }

        private void SetupTimers()
        {
            _autoDetectTimer = new Timer { Interval = 500 };
            _autoDetectTimer.Tick += AutoDetectTimer_Tick;

            _suggestionTimer = new Timer { Interval = 300 };
            _suggestionTimer.Tick += SuggestionTimer_Tick;
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                if (Data.DatabaseHelper.TestConnection())
                {
                    toolStripDbStatus.Text = "🟢 Database: Kết nối OK";
                    toolStripDbStatus.ForeColor = Color.Green;
                }
                else
                {
                    toolStripDbStatus.Text = "🔴 Database: Không kết nối";
                    toolStripDbStatus.ForeColor = Color.Red;
                }
            }
            catch
            {
                toolStripDbStatus.Text = "🔴 Database: Lỗi kết nối";
                toolStripDbStatus.ForeColor = Color.Red;
            }
        }

        private void AdjustLayout()
        {
            int halfWidth = (this.ClientSize.Width - 50) / 2;
            int mainTop = pnlHeader.Height + pnlToolbar.Height;

            txtSource.Size = new Size(halfWidth, 250);
            txtResult.Location = new Point(halfWidth + 30, txtResult.Location.Y);
            txtResult.Size = new Size(halfWidth, 250);

            btnTranslate.Size = new Size(this.ClientSize.Width - 30, 50);

            // Update header buttons position
            btnHistory.Location = new Point(this.ClientSize.Width - 270, 18);
            btnDictionary.Location = new Point(this.ClientSize.Width - 140, 18);

            // Update toolbar
            btnSwapLang.Location = new Point(this.ClientSize.Width / 2 - 25, 8);
            lblTargetLang.Location = new Point(this.ClientSize.Width / 2 + 35, 15);

            // Result controls
            btnSpeakResult.Location = new Point(halfWidth + 30, 295);
            btnCopy.Location = new Point(halfWidth + 70, 295);
            btnFavorite.Location = new Point(halfWidth + 110, 295);
            btnSaveFile.Location = new Point(halfWidth + 150, 295);

            lblCharCount.Location = new Point(halfWidth - 60, 298);
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            AdjustLayout();
        }

        // === EVENT HANDLERS ===

        private void TxtSource_TextChanged(object sender, EventArgs e)
        {
            lblCharCount.Text = $"{txtSource.Text.Length} ký tự";

            if (chkAutoDetect.Checked)
            {
                _autoDetectTimer.Stop();
                _autoDetectTimer.Start();
            }

            // Show suggestions
            _suggestionTimer.Stop();
            if (txtSource.Text.Length > 0 && txtSource.Text.Length < 30 && !txtSource.Text.Contains(" "))
            {
                _suggestionTimer.Start();
            }
            else
            {
                lstSuggestions.Visible = false;
            }
        }

        private void TxtSource_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && e.Control)
            {
                e.SuppressKeyPress = true;
                BtnTranslate_Click(sender, e);
            }
        }

        private void AutoDetectTimer_Tick(object sender, EventArgs e)
        {
            _autoDetectTimer.Stop();
            if (!string.IsNullOrWhiteSpace(txtSource.Text))
            {
                string detected = TranslationService.DetectLanguage(txtSource.Text);
                if (detected == "vi" && _sourceLang != "vi")
                {
                    _sourceLang = "vi";
                    _targetLang = "en";
                    UpdateLanguageLabels();
                    lblDetectedLang.Text = "🔍 Phát hiện: Tiếng Việt";
                }
                else if (detected == "en" && _sourceLang != "en")
                {
                    _sourceLang = "en";
                    _targetLang = "vi";
                    UpdateLanguageLabels();
                    lblDetectedLang.Text = "🔍 Phát hiện: Tiếng Anh";
                }
            }
        }

        private void SuggestionTimer_Tick(object sender, EventArgs e)
        {
            _suggestionTimer.Stop();
            try
            {
                string text = txtSource.Text.Trim();
                if (text.Length > 0 && _sourceLang == "en")
                {
                    var suggestions = DictionaryService.GetSuggestions(text);
                    if (suggestions.Count > 0)
                    {
                        lstSuggestions.Items.Clear();
                        foreach (var s in suggestions)
                            lstSuggestions.Items.Add(s);
                        lstSuggestions.Visible = true;
                    }
                    else
                    {
                        lstSuggestions.Visible = false;
                    }
                }
            }
            catch
            {
                lstSuggestions.Visible = false;
            }
        }

        private void LstSuggestions_DoubleClick(object sender, EventArgs e)
        {
            if (lstSuggestions.SelectedItem != null)
            {
                txtSource.Text = lstSuggestions.SelectedItem.ToString();
                lstSuggestions.Visible = false;
                BtnTranslate_Click(sender, e);
            }
        }

        private async void BtnTranslate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text))
            {
                MessageBox.Show("Vui lòng nhập văn bản cần dịch.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnTranslate.Enabled = false;
            btnTranslate.Text = "⏳ Đang dịch...";
            toolStripStatus.Text = "Đang dịch...";
            txtResult.Text = "";
            lstSuggestions.Visible = false;

            try
            {
                string sourceText = txtSource.Text.Trim();
                string translatedText = "";
                string translationSource = "Online";

                // Thử tra từ điển offline trước (cho từ đơn)
                if (!sourceText.Contains(" ") && _sourceLang == "en")
                {
                    var dictEntry = DictionaryService.FindExactEnglishWord(sourceText);
                    if (dictEntry != null)
                    {
                        translatedText = dictEntry.VietnameseMeaning;
                        if (!string.IsNullOrEmpty(dictEntry.Phonetic))
                            translatedText = $"/{dictEntry.Phonetic}/\n{translatedText}";
                        if (!string.IsNullOrEmpty(dictEntry.WordType))
                            translatedText = $"({dictEntry.WordType})\n{translatedText}";
                        if (!string.IsNullOrEmpty(dictEntry.ExampleSentence))
                            translatedText += $"\n\n📝 Ví dụ: {dictEntry.ExampleSentence}";
                        translationSource = "Offline Dictionary";
                    }
                }

                // Nếu không có kết quả offline, dịch online
                if (string.IsNullOrEmpty(translatedText))
                {
                    translatedText = await TranslationService.TranslateOnlineAsync(sourceText, _sourceLang, _targetLang);
                    translationSource = "MyMemory API";
                }

                txtResult.Text = translatedText;

                // Lưu lịch sử
                try
                {
                    HistoryService.AddHistory(sourceText, translatedText, _sourceLang, _targetLang, translationSource);
                }
                catch { /* Bỏ qua lỗi lưu lịch sử */ }

                toolStripStatus.Text = $"✅ Dịch thành công ({translationSource})";
            }
            catch (Exception ex)
            {
                txtResult.Text = "";
                MessageBox.Show($"Lỗi dịch: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                toolStripStatus.Text = "❌ Lỗi dịch";
            }
            finally
            {
                btnTranslate.Enabled = true;
                btnTranslate.Text = "🔄  DỊCH";
            }
        }

        private void BtnSwapLang_Click(object sender, EventArgs e)
        {
            string temp = _sourceLang;
            _sourceLang = _targetLang;
            _targetLang = temp;
            UpdateLanguageLabels();

            // Swap text nếu có
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                string tempText = txtSource.Text;
                txtSource.Text = txtResult.Text;
                txtResult.Text = tempText;
            }

            lblDetectedLang.Text = "";
        }

        private void UpdateLanguageLabels()
        {
            lblSourceLang.Text = _sourceLang == "en" ? "🇬🇧 Tiếng Anh" : "🇻🇳 Tiếng Việt";
            lblTargetLang.Text = _targetLang == "en" ? "🇬🇧 Tiếng Anh" : "🇻🇳 Tiếng Việt";
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                Clipboard.SetText(txtResult.Text);
                toolStripStatus.Text = "📋 Đã sao chép kết quả!";
            }
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text) || string.IsNullOrWhiteSpace(txtResult.Text))
            {
                MessageBox.Show("Chưa có nội dung để lưu yêu thích.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                FavoriteService.AddFavorite(txtSource.Text, txtResult.Text, _sourceLang, _targetLang);
                toolStripStatus.Text = "⭐ Đã lưu vào yêu thích!";
                MessageBox.Show("Đã lưu vào danh sách yêu thích!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu yêu thích: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOpenFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                ofd.Title = "Chọn file cần dịch";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (!FileTranslationService.IsSupportedFile(ofd.FileName))
                        {
                            MessageBox.Show("Chỉ hỗ trợ file .txt", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        txtSource.Text = FileTranslationService.ReadTextFile(ofd.FileName);
                        toolStripStatus.Text = $"📂 Đã mở file: {System.IO.Path.GetFileName(ofd.FileName)}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi đọc file: {ex.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSaveFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtResult.Text))
            {
                MessageBox.Show("Chưa có kết quả để lưu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt";
                sfd.Title = "Lưu kết quả dịch";
                sfd.FileName = "translated_result.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        FileTranslationService.SaveTextFile(sfd.FileName, txtResult.Text);
                        toolStripStatus.Text = $"💾 Đã lưu file: {System.IO.Path.GetFileName(sfd.FileName)}";
                        MessageBox.Show("Đã lưu file thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi lưu file: {ex.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            try
            {
                using (var historyForm = new HistoryForm())
                {
                    if (historyForm.ShowDialog() == DialogResult.OK)
                    {
                        // Load lại bản dịch đã chọn
                        if (historyForm.SelectedItem != null)
                        {
                            var item = historyForm.SelectedItem;
                            _sourceLang = item.SourceLanguage;
                            _targetLang = item.TargetLanguage;
                            UpdateLanguageLabels();
                            txtSource.Text = item.SourceText;
                            txtResult.Text = item.TranslatedText;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở lịch sử: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDictionary_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dictForm = new DictionaryForm())
                {
                    dictForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở từ điển: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
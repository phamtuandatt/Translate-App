using System;
using System.Windows.Forms;
using TranslateApp.Models;
using TranslateApp.Services;

namespace TranslateApp.Forms
{
    public partial class DictionaryForm : Form
    {
        private int _editingId = -1;

        public DictionaryForm()
        {
            InitializeComponent();
            LoadDictionary();
        }

        private void LoadDictionary()
        {
            try
            {
                dgvDictionary.Rows.Clear();
                var words = DictionaryService.GetAllWords();
                foreach (var w in words)
                {
                    dgvDictionary.Rows.Add(w.Id, w.EnglishWord, w.VietnameseMeaning,
                        w.WordType ?? "", w.Phonetic ?? "", w.ExampleSentence ?? "",
                        w.IsUserAdded ? "Người dùng" : "Hệ thống");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải từ điển: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnSearch_Click(sender, e);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadDictionary();
                return;
            }

            try
            {
                dgvDictionary.Rows.Clear();
                var results = cboSearchType.SelectedIndex == 0
                    ? DictionaryService.SearchEnglishWord(txtSearch.Text)
                    : DictionaryService.SearchVietnameseWord(txtSearch.Text);

                foreach (var w in results)
                {
                    dgvDictionary.Rows.Add(w.Id, w.EnglishWord, w.VietnameseMeaning,
                        w.WordType ?? "", w.Phonetic ?? "", w.ExampleSentence ?? "",
                        w.IsUserAdded ? "Người dùng" : "Hệ thống");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            _editingId = -1;
            lblEditTitle.Text = "➕ Thêm từ mới";
            ClearEditFields();
            pnlAddEdit.Visible = true;
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn từ cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvDictionary.SelectedRows[0];
            _editingId = Convert.ToInt32(row.Cells["Id"].Value);
            lblEditTitle.Text = "✏️ Sửa từ";
            txtEnglish.Text = row.Cells["English"].Value?.ToString() ?? "";
            txtVietnamese.Text = row.Cells["Vietnamese"].Value?.ToString() ?? "";
            txtWordType.Text = row.Cells["WordType"].Value?.ToString() ?? "";
            txtPhonetic.Text = row.Cells["Phonetic"].Value?.ToString() ?? "";
            txtExample.Text = row.Cells["Example"].Value?.ToString() ?? "";
            pnlAddEdit.Visible = true;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn từ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa từ này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvDictionary.SelectedRows[0].Cells["Id"].Value);
                DictionaryService.DeleteWord(id);
                LoadDictionary();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) || string.IsNullOrWhiteSpace(txtVietnamese.Text))
            {
                MessageBox.Show("Vui lòng nhập từ tiếng Anh và nghĩa tiếng Việt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entry = new DictionaryEntry
            {
                Id = _editingId,
                EnglishWord = txtEnglish.Text,
                VietnameseMeaning = txtVietnamese.Text,
                WordType = txtWordType.Text,
                Phonetic = txtPhonetic.Text,
                ExampleSentence = txtExample.Text
            };

            bool success;
            if (_editingId == -1)
                success = DictionaryService.AddWord(entry);
            else
                success = DictionaryService.UpdateWord(entry);

            if (success)
            {
                MessageBox.Show(_editingId == -1 ? "Đã thêm từ mới!" : "Đã cập nhật từ!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlAddEdit.Visible = false;
                _editingId = -1;
                LoadDictionary();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            pnlAddEdit.Visible = false;
            _editingId = -1;
        }

        private void ClearEditFields()
        {
            txtEnglish.Text = "";
            txtVietnamese.Text = "";
            txtWordType.Text = "";
            txtPhonetic.Text = "";
            txtExample.Text = "";
        }
    }
}
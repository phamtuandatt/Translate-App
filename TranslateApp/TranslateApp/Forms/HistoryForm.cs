using System;
using System.Windows.Forms;
using TranslateApp.Models;
using TranslateApp.Services;

namespace TranslateApp.Forms
{
    public partial class HistoryForm : Form
    {
        public TranslationHistoryItem SelectedItem { get; private set; }
        public HistoryForm()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                dgvHistory.Rows.Clear();
                var history = HistoryService.GetAllHistory();
                foreach (var item in history)
                {
                    string srcShort = item.SourceText.Length > 50 ? item.SourceText.Substring(0, 50) + "..." : item.SourceText;
                    string tgtShort = item.TranslatedText.Length > 50 ? item.TranslatedText.Substring(0, 50) + "..." : item.TranslatedText;
                    dgvHistory.Rows.Add(item.Id, srcShort, tgtShort, item.LanguagePair, item.TranslationSource, item.CreatedDate.ToString("dd/MM/yyyy HH:mm"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải lịch sử: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private TranslationHistoryItem GetSelectedHistoryItem()
        {
            if (dgvHistory.SelectedRows.Count == 0) return null;
            int id = Convert.ToInt32(dgvHistory.SelectedRows[0].Cells["Id"].Value);
            var allHistory = HistoryService.GetAllHistory();
            return allHistory.Find(h => h.Id == id);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            SelectedItem = GetSelectedHistoryItem();
            if (SelectedItem != null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một mục để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvHistory.SelectedRows[0].Cells["Id"].Value);
                HistoryService.DeleteHistory(id);
                LoadHistory();
            }
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa TẤT CẢ lịch sử?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                HistoryService.ClearAllHistory();
                LoadHistory();
            }
        }

        private void DgvHistory_DoubleClick(object sender, EventArgs e)
        {
            BtnLoad_Click(sender, e);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

using System;
using System.Windows.Forms;
using TranslateApp.Models;
using TranslateApp.Services;

namespace TranslateApp.Forms
{
    public partial class FavoritesForm : Form
    {
        public FavoriteItem SelectedItem { get; private set; }
        public FavoritesForm()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            try
            {
                dgvFavorites.Rows.Clear();
                var favorites = FavoriteService.GetAllFavorites();
                foreach (var item in favorites)
                {
                    string srcShort = item.SourceText.Length > 50 ? item.SourceText.Substring(0, 50) + "..." : item.SourceText;
                    string tgtShort = item.TranslatedText.Length > 50 ? item.TranslatedText.Substring(0, 50) + "..." : item.TranslatedText;
                    dgvFavorites.Rows.Add(item.Id, srcShort, tgtShort, item.LanguagePair, item.CreatedDate.ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách yêu thích: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private FavoriteItem GetSelectedFavoriteItem()
        {
            if (dgvFavorites.SelectedRows.Count == 0) return null;
            int id = Convert.ToInt32(dgvFavorites.SelectedRows[0].Cells["Id"].Value);
            var allFavorites = FavoriteService.GetAllFavorites();
            return allFavorites.Find(f => f.Id == id);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            SelectedItem = GetSelectedFavoriteItem();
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
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một mục để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvFavorites.SelectedRows[0].Cells["Id"].Value);
                FavoriteService.DeleteFavorite(id);
                LoadFavorites();
            }
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa TẤT CẢ mục yêu thích?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                FavoriteService.ClearAllFavorites();
                LoadFavorites();
            }
        }

        private void DgvFavorites_DoubleClick(object sender, EventArgs e)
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

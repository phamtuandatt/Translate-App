using System.Drawing;
using System.Windows.Forms;

namespace TranslateApp.Forms
{
    public partial class FavoritesForm
    {
        private DataGridView dgvFavorites;
        private Button btnLoad;
        private Button btnDelete;
        private Button btnClearAll;
        private Button btnClose;
        private Label lblTitle;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "⭐ Danh sách yêu thích";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblTitle = new Label
            {
                Text = "⭐ Từ vựng/Câu yêu thích",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(20, 15),
                AutoSize = true
            };

            dgvFavorites = new DataGridView
            {
                Location = new Point(20, 55),
                Size = new Size(795, 380),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9F)
            };
            dgvFavorites.DoubleClick += DgvFavorites_DoubleClick;

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50, FillWeight = 8 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "SourceText", HeaderText = "Văn bản gốc", FillWeight = 35 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "TranslatedText", HeaderText = "Kết quả dịch", FillWeight = 35 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "LangPair", HeaderText = "Ngôn ngữ", Width = 80, FillWeight = 12 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Ngày lưu", Width = 130, FillWeight = 10 });

            btnLoad = new Button
            {
                Text = "📥 Sử dụng",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(120, 38),
                Location = new Point(20, 445),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += BtnLoad_Click;

            btnDelete = new Button
            {
                Text = "🗑️ Xóa",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(100, 38),
                Location = new Point(150, 445),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            btnClearAll = new Button
            {
                Text = "🧹 Xóa tất cả",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(130, 38),
                Location = new Point(260, 445),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClearAll.FlatAppearance.BorderSize = 0;
            btnClearAll.Click += BtnClearAll_Click;

            btnClose = new Button
            {
                Text = "Đóng",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(100, 38),
                Location = new Point(715, 445),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += BtnClose_Click;

            this.Controls.AddRange(new Control[] { lblTitle, dgvFavorites, btnLoad, btnDelete, btnClearAll, btnClose });

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
using System.Drawing;
using System.Windows.Forms;

namespace TranslateApp.Forms
{
    public partial class DictionaryForm
    {
        private DataGridView dgvDictionary;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;
        private Label lblTitle;
        private ComboBox cboSearchType;
        private Panel pnlAddEdit;
        private TextBox txtEnglish;
        private TextBox txtVietnamese;
        private TextBox txtWordType;
        private TextBox txtPhonetic;
        private TextBox txtExample;
        private Button btnSave;
        private Button btnCancel;
        private Label lblEditTitle;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "📖 Từ điển Anh - Việt";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblTitle = new Label
            {
                Text = "📖 Từ điển Anh - Việt",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(20, 10),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(20, 50),
                Size = new Size(350, 30)
            };
            txtSearch.KeyDown += TxtSearch_KeyDown;

            cboSearchType = new ComboBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(380, 50),
                Size = new Size(140, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboSearchType.Items.AddRange(new object[] { "Tìm Anh → Việt", "Tìm Việt → Anh" });
            cboSearchType.SelectedIndex = 0;

            btnSearch = new Button
            {
                Text = "🔍 Tìm",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(80, 32),
                Location = new Point(530, 49),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;

            dgvDictionary = new DataGridView
            {
                Location = new Point(20, 90),
                Size = new Size(845, 300),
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

            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 6 });
            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "English", HeaderText = "Tiếng Anh", FillWeight = 18 });
            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "Vietnamese", HeaderText = "Tiếng Việt", FillWeight = 25 });
            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "WordType", HeaderText = "Loại từ", FillWeight = 10 });
            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phonetic", HeaderText = "Phiên âm", FillWeight = 12 });
            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "Example", HeaderText = "Ví dụ", FillWeight = 20 });
            dgvDictionary.Columns.Add(new DataGridViewTextBoxColumn { Name = "UserAdded", HeaderText = "Nguồn", FillWeight = 9 });

            btnAdd = new Button
            {
                Text = "➕ Thêm từ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(20, 400),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button
            {
                Text = "✏️ Sửa",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(100, 35),
                Location = new Point(150, 400),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 158, 11),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button
            {
                Text = "🗑️ Xóa",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(100, 35),
                Location = new Point(260, 400),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            btnClose = new Button
            {
                Text = "Đóng",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(100, 35),
                Location = new Point(765, 400),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += BtnClose_Click;

            pnlAddEdit = new Panel
            {
                Location = new Point(20, 445),
                Size = new Size(845, 155),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            lblEditTitle = new Label
            {
                Text = "➕ Thêm từ mới",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(10, 5),
                AutoSize = true
            };

            var lblEng = new Label { Text = "Tiếng Anh:", Location = new Point(10, 35), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtEnglish = new TextBox { Location = new Point(95, 32), Size = new Size(180, 25), Font = new Font("Segoe UI", 10F) };

            var lblVie = new Label { Text = "Tiếng Việt:", Location = new Point(290, 35), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtVietnamese = new TextBox { Location = new Point(375, 32), Size = new Size(200, 25), Font = new Font("Segoe UI", 10F) };

            var lblType = new Label { Text = "Loại từ:", Location = new Point(590, 35), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtWordType = new TextBox { Location = new Point(655, 32), Size = new Size(80, 25), Font = new Font("Segoe UI", 10F) };

            var lblPhn = new Label { Text = "Phiên âm:", Location = new Point(10, 70), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtPhonetic = new TextBox { Location = new Point(95, 67), Size = new Size(180, 25), Font = new Font("Segoe UI", 10F) };

            var lblEx = new Label { Text = "Ví dụ:", Location = new Point(290, 70), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtExample = new TextBox { Location = new Point(375, 67), Size = new Size(360, 25), Font = new Font("Segoe UI", 10F) };

            btnSave = new Button
            {
                Text = "💾 Lưu",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(590, 105),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Hủy",
                Font = new Font("Segoe UI", 10F),
                Size = new Size(80, 35),
                Location = new Point(700, 105),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            pnlAddEdit.Controls.AddRange(new Control[] {
                lblEditTitle, lblEng, txtEnglish, lblVie, txtVietnamese,
                lblType, txtWordType, lblPhn, txtPhonetic, lblEx, txtExample,
                btnSave, btnCancel
            });

            this.Controls.AddRange(new Control[] {
                lblTitle, txtSearch, cboSearchType, btnSearch,
                dgvDictionary, btnAdd, btnEdit, btnDelete, btnClose, pnlAddEdit
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
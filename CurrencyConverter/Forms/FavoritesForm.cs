using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly CurrencyService _service;
        private readonly MainForm _mainForm;

        public FavoritesForm()
        {
            InitializeComponent();
            _service = null;
            _mainForm = null;

            // ضمان عمل النقر المزدوج في أي مكان داخل الصف برمجياً
            dgvFavorites.CellDoubleClick -= dgvFavorites_CellDoubleClick;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;
        }

        public FavoritesForm(CurrencyService service, MainForm mainForm) : this()
        {
            _service = service;
            _mainForm = mainForm;

            ConfigureGrid();
            LoadFavorites();
        }

        private void ConfigureGrid()
        {
            dgvFavorites.AutoGenerateColumns = false;
            dgvFavorites.RowTemplate.Height = 34;
        }

        private void LoadFavorites()
        {
            if (_service == null) return;

            dgvFavorites.Rows.Clear();
            List<Tuple<string, string>> favorites = _service.GetFavorites();

            foreach (Tuple<string, string> pair in favorites)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }

            // ضبط ارتفاع الجدول تلقائياً ليكون على قد الصفوف الموجودة فقط (بحد أقصى 280 بيكسل)
            int totalHeight = dgvFavorites.ColumnHeadersHeight + (dgvFavorites.Rows.Count * dgvFavorites.RowTemplate.Height) + 2;
            dgvFavorites.Height = Math.Min(totalHeight, 280);
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0 && dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى تحديد زوج عملات من الجدول أولاً.",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvFavorites.SelectedRows.Count > 0
                ? dgvFavorites.SelectedRows[0]
                : dgvFavorites.CurrentRow;

            if (row == null || row.Index < 0)
                return;

            string fromCode = row.Cells["colFrom"].Value?.ToString();
            string toCode = row.Cells["colTo"].Value?.ToString();

            if (!string.IsNullOrEmpty(fromCode) && !string.IsNullOrEmpty(toCode) && _mainForm != null)
            {
                _mainForm.OpenConvertWithPair(fromCode, toCode);
            }
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0 && dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى تحديد الزوج المراد حذفه من الجدول أولاً.",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvFavorites.SelectedRows.Count > 0
                ? dgvFavorites.SelectedRows[0]
                : dgvFavorites.CurrentRow;

            if (row == null || row.Index < 0 || _service == null)
                return;

            string fromCode = row.Cells["colFrom"].Value?.ToString();
            string toCode = row.Cells["colTo"].Value?.ToString();

            if (!string.IsNullOrEmpty(fromCode) && !string.IsNullOrEmpty(toCode))
            {
                _service.RemoveFavorite(Tuple.Create(fromCode, toCode));
                LoadFavorites();
            }
        }

        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            UseSelectedPair();
        }
    }
}

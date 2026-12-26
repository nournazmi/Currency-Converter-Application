using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private bool isExpanded = true;
        private readonly CurrencyService _service;
        private readonly List<Control> _homeControls;
        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();

            _homeControls = pnlContent.Controls.Cast<Control>().ToList();

            _service = new CurrencyService(new JsonRateRepository());
            try
            {
                _service.LoadDefaultFolder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل ملفات الأسعار:\n" + ex.Message,
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            HighlightButton(btnHome);
        }

        private void HighlightButton(Button activeBtn)
        {
            Color normalColor = Color.FromArgb(22, 48, 76);
            Color activeColor = Color.FromArgb(37, 99, 158);

            btnHome.BackColor = normalColor;
            btnRates.BackColor = normalColor;
            btnConvert.BackColor = normalColor;
            btnFavorite.BackColor = normalColor;
            btnAnalysis.BackColor = normalColor;
            btnLogout.BackColor = normalColor;

            if (activeBtn != null)
                activeBtn.BackColor = activeColor;
        }

        private void ShowHomePage()
        {
            HighlightButton(btnHome);
            pnlContent.Controls.Clear();
            foreach (Control ctrl in _homeControls)
            {
                pnlContent.Controls.Add(ctrl);
            }
        }

        public void ShowPage(Form page)
        {
            pnlContent.Controls.Clear();
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.Show();
        }

        // دالة مساعدة لفتح شاشة التحويل وتعبئة زوج عملات جاهز من شاشة المفضلة
        public void OpenConvertWithPair(string fromCode, string toCode)
        {
            HighlightButton(btnConvert);
            ConvertForm convertForm = new ConvertForm(_service);
            convertForm.SetCurrencyPair(fromCode, toCode);
            ShowPage(convertForm);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            isExpanded = !isExpanded;
            pnlMenu.Width = isExpanded ? 233 : 55;

            btnMenu.Left = 0;
            btnMenu.Top = 0;
            btnMenu.Width = pnlMenu.Width;
            btnMenu.Text = isExpanded ? "القائمة" : "☰";
            btnMenu.Font = new Font("Segoe UI", isExpanded ? 11F : 16F, FontStyle.Regular);
            btnMenu.TextAlign = isExpanded ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter;
            btnMenu.BringToFront();

            btnHome.Visible = isExpanded;
            btnRates.Visible = isExpanded;
            btnConvert.Visible = isExpanded;
            btnFavorite.Visible = isExpanded;
            btnAnalysis.Visible = isExpanded;
            btnLogout.Visible = isExpanded;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHomePage();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            HighlightButton(btnRates);
            ShowPage(new RatesForm(_service));
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            HighlightButton(btnConvert);
            ShowPage(new ConvertForm(_service));
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            HighlightButton(btnFavorite);
            ShowPage(new FavoritesForm(_service, this));
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            HighlightButton(btnAnalysis);
            ShowPage(new AnalysisForm(_service));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            HighlightButton(btnLogout);
            _service.ClearFavorites();
            LoggedOut = true;
            this.Close();
        }

        private void MainForm_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void lblWelcome_Click(object sender, EventArgs e) { }
        private void lblSubtitle_Click(object sender, EventArgs e) { }
        private void pnlContent_Paint(object sender, PaintEventArgs e) { }

        private void btnMenu_Click_1(object sender, EventArgs e) { btnMenu_Click(sender, e); }
        private void btnHome_Click_1(object sender, EventArgs e) { btnHome_Click(sender, e); }
        private void btnRates_Click_1(object sender, EventArgs e) { btnRates_Click(sender, e); }
        private void btnConvert_Click_1(object sender, EventArgs e) { btnConvert_Click(sender, e); }
        private void btnFavorite_Click_1(object sender, EventArgs e) { btnFavorite_Click(sender, e); }
        private void btnAnalysis_Click_1(object sender, EventArgs e) { btnAnalysis_Click(sender, e); }
        private void btnLogout_Click_1(object sender, EventArgs e) { btnLogout_Click(sender, e); }
    }
}

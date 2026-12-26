using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class ConvertForm : Form
    {
        private readonly CurrencyService _service;
        private bool _isInitializing = true;

        public ConvertForm()
        {
            InitializeComponent();
            _service = null;
        }

        public ConvertForm(CurrencyService service) : this()
        {
            _service = service;

            LoadLatestCurrencies();
            _isInitializing = false;
            PerformConversion(showErrorMessages: false, withVisualEffect: false);
        }

        private void LoadLatestCurrencies()
        {
            if (_service == null) return;

            DateTime? latestDate = _service.GetLatestDate();
            if (!latestDate.HasValue)
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: غير متوفر";
                return;
            }

            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + latestDate.Value.ToString("dd-MM-yyyy");

            List<string> codes = _service.GetLatestCurrencyCodes();
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string code in codes)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (cmbFrom.Items.Count > 0)
            {
                int usdIdx = cmbFrom.Items.IndexOf("USD");
                cmbFrom.SelectedIndex = usdIdx >= 0 ? usdIdx : 0;

                int ilsIdx = cmbTo.Items.IndexOf("ILS");
                cmbTo.SelectedIndex = ilsIdx >= 0 ? ilsIdx : (cmbTo.Items.Count > 1 ? 1 : 0);
            }

            txtAmount.Text = "100";
        }

        public void SetCurrencyPair(string fromCode, string toCode)
        {
            _isInitializing = true;
            int fromIdx = cmbFrom.Items.IndexOf(fromCode);
            int toIdx = cmbTo.Items.IndexOf(toCode);

            if (fromIdx >= 0) cmbFrom.SelectedIndex = fromIdx;
            if (toIdx >= 0) cmbTo.SelectedIndex = toIdx;
            _isInitializing = false;

            PerformConversion(showErrorMessages: false, withVisualEffect: false);
        }

        private static string NormalizeDigits(string input)
        {
            StringBuilder sb = new StringBuilder(input.Length);
            foreach (char ch in input)
            {
                if (ch >= '\u0660' && ch <= '\u0669')
                    sb.Append((char)('0' + (ch - '\u0660')));
                else if (ch >= '\u06F0' && ch <= '\u06F9')
                    sb.Append((char)('0' + (ch - '\u06F0')));
                else if (ch == '٫' || ch == '،')
                    sb.Append('.');
                else
                    sb.Append(ch);
            }
            return sb.ToString();
        }

        private async void FlashResultBox()
        {
            txtResult.BackColor = Color.FromArgb(215, 232, 250);
            await Task.Delay(250);
            if (!txtResult.IsDisposed)
                txtResult.BackColor = Color.White;
        }

        private void PerformConversion(bool showErrorMessages, bool withVisualEffect)
        {
            if (_isInitializing || _service == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            try
            {
                _service.ConvertLatest(1m, fromCode, toCode, out decimal unitRate, out _);
                lblUnitRate.Text = $"\u200E1 {fromCode} = {unitRate:0.000000} {toCode}";

                string rawAmount = NormalizeDigits(txtAmount.Text.Trim());
                if (string.IsNullOrEmpty(rawAmount))
                {
                    txtResult.Text = string.Empty;
                    if (showErrorMessages)
                    {
                        MessageBox.Show("يرجى إدخال المبلغ المراد تحويله أولاً.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtAmount.Focus();
                    }
                    return;
                }

                if (!decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) &&
                    !decimal.TryParse(rawAmount, out amount))
                {
                    txtResult.Text = string.Empty;
                    if (showErrorMessages)
                    {
                        MessageBox.Show("يرجى إدخال قيمة رقمية صحيحة للمبلغ.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtAmount.Focus();
                    }
                    return;
                }

                if (amount < 0)
                {
                    txtResult.Text = string.Empty;
                    if (showErrorMessages)
                    {
                        MessageBox.Show("لا يمكن تحويل مبلغ سالب. أدخل قيمة أكبر من أو تساوي الصفر.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtAmount.Focus();
                    }
                    return;
                }

                decimal result = _service.ConvertLatest(amount, fromCode, toCode, out _, out _);
                txtResult.Text = $"\u200E{result:0.0000} {toCode}";

                if (withVisualEffect)
                    FlashResultBox();
            }
            catch (Exception ex)
            {
                if (showErrorMessages)
                    MessageBox.Show(ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            _isInitializing = true;
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            _isInitializing = false;

            PerformConversion(showErrorMessages: false, withVisualEffect: true);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            PerformConversion(showErrorMessages: true, withVisualEffect: true);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            bool added = _service.AddFavorite(fromCode, toCode);
            if (added)
            {
                MessageBox.Show($"تمت إضافة الزوج ({fromCode} → {toCode}) إلى المفضلة.",
                    "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"الزوج ({fromCode} → {toCode}) موجود بالفعل في قائمة المفضلة.",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            PerformConversion(showErrorMessages: false, withVisualEffect: false);
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerformConversion(showErrorMessages: false, withVisualEffect: false);
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerformConversion(showErrorMessages: false, withVisualEffect: false);
        }

        private void lblUnitRate_Click(object sender, EventArgs e) { }
        private void txtResult_TextChanged(object sender, EventArgs e) { }
        private void lblLatestDate_Click(object sender, EventArgs e) { }

        
    }
}

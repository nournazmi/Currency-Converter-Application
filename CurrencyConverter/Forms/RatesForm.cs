using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : Form
    {
        private readonly CurrencyService _service;

        public RatesForm()
        {
            InitializeComponent();
            _service = null;
        }

        public RatesForm(CurrencyService service) : this()
        {
            _service = service;

            ConfigureGrid();
            LoadDates();
        }

        private void ConfigureGrid()
        {
            dgvRates.AutoGenerateColumns = false;

            colCode.DataPropertyName = "Code";
            colName.DataPropertyName = "Name";
            colRate.DataPropertyName = "Rate";
            colRate.DefaultCellStyle.Format = "0.0000";

            dgvRates.RowTemplate.Height = 26;

            // إخفاء التظليل الأزرق عند النقر ليبدو الجدول كعارض أنيق
            dgvRates.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvRates.DefaultCellStyle.SelectionForeColor = Color.FromArgb(22, 48, 76);
            dgvRates.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvRates.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(22, 48, 76);
        }

        private void LoadDates(DateTime? selectDate = null)
        {
            if (_service == null) return;

            List<DateTime> dates = _service.GetAvailableDates();
            cmbDates.Items.Clear();

            foreach (DateTime d in dates)
            {
                cmbDates.Items.Add(d.ToString("dd-MM-yyyy"));
            }

            if (cmbDates.Items.Count > 0)
            {
                if (selectDate.HasValue)
                {
                    string target = selectDate.Value.ToString("dd-MM-yyyy");
                    int idx = cmbDates.Items.IndexOf(target);
                    cmbDates.SelectedIndex = idx >= 0 ? idx : cmbDates.Items.Count - 1;
                }
                else
                {
                    cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
                }
            }
        }

        private void DisplaySelectedDateRates()
        {
            if (_service == null || cmbDates.SelectedItem == null)
                return;

            DateTime selected = DateTime.ParseExact(
                cmbDates.SelectedItem.ToString(),
                "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture);

            List<CurrencyRateRow> rows = _service.GetRatesForDate(selected);
            dgvRates.DataSource = null;
            dgvRates.DataSource = rows;
            lblCount.Text = "عدد العملات: " + rows.Count;

            int totalHeight = dgvRates.ColumnHeadersHeight + (rows.Count * dgvRates.RowTemplate.Height) + 2;
            dgvRates.Height = Math.Min(totalHeight, 275);
            lblCount.Top = dgvRates.Bottom + 8;

            dgvRates.ClearSelection();
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplaySelectedDateRates();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (_service == null) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر ملف أو أكثر لأسعار العملات (JSON)";
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        JsonRateRepository validator = new JsonRateRepository();
                        foreach (string file in ofd.FileNames)
                        {
                            validator.LoadFile(file);
                        }

                        foreach (string file in ofd.FileNames)
                        {
                            _service.ImportFile(file);
                        }

                        DateTime? latest = _service.GetLatestDate();
                        LoadDates(latest);
                        MessageBox.Show("تم استيراد جميع الملفات بنجاح وتحديث القائمة.",
                            "نجاح الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("تعذر استيراد الملفات (لم يتم تعديل الأرشيف):\n" + ex.Message,
                            "خطأ في الملف", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class AnalysisForm : Form
    {
        private readonly CurrencyService _service;

        public AnalysisForm()
        {
            InitializeComponent();
            _service = null;
        }

        public AnalysisForm(CurrencyService service) : this()
        {
            _service = service;

            ConfigureChartStyle();
            LoadCurrenciesAndDates();
            ShowTrend();
        }

        private void ConfigureChartStyle()
        {
            chartHistory.Legends.Clear();

            ChartArea area = chartHistory.ChartAreas[0];
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 235, 240);
            area.AxisX.LineColor = Color.FromArgb(180, 190, 200);
            area.AxisY.LineColor = Color.FromArgb(180, 190, 200);
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9.5F);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9.5F);
            area.AxisY.LabelStyle.Format = "0.00";
            area.AxisY.IsStartedFromZero = false;

            Series series = chartHistory.Series[0];
            series.ChartType = SeriesChartType.Line;
            series.Color = Color.FromArgb(33, 102, 165);
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;
            series.MarkerColor = Color.FromArgb(22, 48, 76);
            series.XValueType = ChartValueType.Date;
        }

        private void LoadCurrenciesAndDates()
        {
            if (_service == null) return;

            List<string> codes = _service.GetLatestCurrencyCodes()
                .Where(c => !c.Equals("USD", StringComparison.OrdinalIgnoreCase))
                .ToList();

            cmbCurrency.Items.Clear();
            foreach (string code in codes)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
            {
                int ilsIdx = cmbCurrency.Items.IndexOf("ILS");
                cmbCurrency.SelectedIndex = ilsIdx >= 0 ? ilsIdx : 0;
            }

            List<DateTime> dates = _service.GetAvailableDates();
            if (dates.Count > 0)
            {
                dtpFrom.Value = dates.First();
                dtpTo.Value = dates.Last();
            }
        }

        private void ShowTrend()
        {
            if (_service == null || cmbCurrency.SelectedItem == null)
                return;

            DateTime start = dtpFrom.Value.Date;
            DateTime end = dtpTo.Value.Date;

            if (start > end)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.",
                    "خطأ في الفترة الزمنية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();
            List<TrendPoint> points = _service.GetTrend(currency, start, end);

            Series series = chartHistory.Series[0];
            series.Points.Clear();

            if (points.Count == 0)
            {
                lblDaysCount.Text = "عدد الأيام: 0";
                lblMinRate.Text = "أدنى: —";
                lblMaxRate.Text = "أعلى: —";
                lblAvgRate.Text = "المتوسط: —";
                MessageBox.Show("لا توجد بيانات أسعار متاحة لهذه العملة ضمن الفترة الزمنية المحددة.",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (TrendPoint pt in points)
            {
                series.Points.AddXY(pt.Date, (double)pt.Rate);
            }

            chartHistory.ChartAreas[0].RecalculateAxesScale();

            decimal minRate = points.Min(p => p.Rate);
            decimal maxRate = points.Max(p => p.Rate);
            decimal avgRate = points.Average(p => p.Rate);

            lblDaysCount.Text = $"عدد الأيام: {points.Count}";
            lblMinRate.Text = $"أدنى: {minRate:0.0000}";
            lblMaxRate.Text = $"أعلى: {maxRate:0.0000}";
            lblAvgRate.Text = $"المتوسط: {avgRate:0.0000}";
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            ShowTrend();
        }
    }
}

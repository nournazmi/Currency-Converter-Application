namespace CurrencyConverter.Forms
{
    partial class AnalysisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblAnalysisTitle = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.chartHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblDaysCount = new System.Windows.Forms.Label();
            this.lblMinRate = new System.Windows.Forms.Label();
            this.lblMaxRate = new System.Windows.Forms.Label();
            this.lblAvgRate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAnalysisTitle
            // 
            this.lblAnalysisTitle.AutoSize = true;
            this.lblAnalysisTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnalysisTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblAnalysisTitle.Location = new System.Drawing.Point(269, 65);
            this.lblAnalysisTitle.Name = "lblAnalysisTitle";
            this.lblAnalysisTitle.Size = new System.Drawing.Size(240, 25);
            this.lblAnalysisTitle.TabIndex = 0;
            this.lblAnalysisTitle.Text = "التحليل التاريخي مقابل الدولار";
            this.lblAnalysisTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblFrom.Location = new System.Drawing.Point(299, 101);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(62, 20);
            this.lblFrom.TabIndex = 1;
            this.lblFrom.Text = "من تاريخ";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblTo.Location = new System.Drawing.Point(298, 135);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(65, 20);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "الى تاريخ";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpFrom.CustomFormat = "dd-MM-yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(367, 99);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtpFrom.Size = new System.Drawing.Size(102, 25);
            this.dtpFrom.TabIndex = 3;
            // 
            // dtpTo
            // 
            this.dtpTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(367, 133);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtpTo.Size = new System.Drawing.Size(102, 25);
            this.dtpTo.TabIndex = 4;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblCurrency.Location = new System.Drawing.Point(628, 99);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(49, 20);
            this.lblCurrency.TabIndex = 5;
            this.lblCurrency.Text = "العملة";
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.BackColor = System.Drawing.SystemColors.Window;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(683, 93);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbCurrency.Size = new System.Drawing.Size(164, 28);
            this.cmbCurrency.TabIndex = 6;
            // 
            // btnShowChart
            // 
            this.btnShowChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(102)))), ((int)(((byte)(165)))));
            this.btnShowChart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowChart.FlatAppearance.BorderSize = 0;
            this.btnShowChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowChart.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnShowChart.ForeColor = System.Drawing.Color.White;
            this.btnShowChart.Location = new System.Drawing.Point(683, 127);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(164, 31);
            this.btnShowChart.TabIndex = 7;
            this.btnShowChart.Text = "عرض الرسم";
            this.btnShowChart.UseVisualStyleBackColor = false;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // chartHistory
            // 
            this.chartHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartHistory.BorderlineColor = System.Drawing.Color.LightGray;
            this.chartHistory.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.Name = "ChartArea1";
            this.chartHistory.ChartAreas.Add(chartArea2);
            this.chartHistory.Location = new System.Drawing.Point(274, 176);
            this.chartHistory.Name = "chartHistory";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.MarkerSize = 3;
            series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series2.Name = "rateSeries";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double;
            this.chartHistory.Series.Add(series2);
            this.chartHistory.Size = new System.Drawing.Size(573, 235);
            this.chartHistory.TabIndex = 8;
            this.chartHistory.Text = "chart1";
            // 
            // lblDaysCount
            // 
            this.lblDaysCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDaysCount.AutoSize = true;
            this.lblDaysCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaysCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblDaysCount.Location = new System.Drawing.Point(271, 438);
            this.lblDaysCount.Name = "lblDaysCount";
            this.lblDaysCount.Size = new System.Drawing.Size(64, 15);
            this.lblDaysCount.TabIndex = 9;
            this.lblDaysCount.Text = "عدد الأيام: 0";
            // 
            // lblMinRate
            // 
            this.lblMinRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMinRate.AutoSize = true;
            this.lblMinRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblMinRate.Location = new System.Drawing.Point(385, 438);
            this.lblMinRate.Name = "lblMinRate";
            this.lblMinRate.Size = new System.Drawing.Size(73, 15);
            this.lblMinRate.TabIndex = 10;
            this.lblMinRate.Text = "أدنى سعر: —";
            // 
            // lblMaxRate
            // 
            this.lblMaxRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMaxRate.AutoSize = true;
            this.lblMaxRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblMaxRate.Location = new System.Drawing.Point(534, 438);
            this.lblMaxRate.Name = "lblMaxRate";
            this.lblMaxRate.Size = new System.Drawing.Size(74, 15);
            this.lblMaxRate.TabIndex = 11;
            this.lblMaxRate.Text = "أعلى سعر: —";
            // 
            // lblAvgRate
            // 
            this.lblAvgRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAvgRate.AutoSize = true;
            this.lblAvgRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(48)))), ((int)(((byte)(76)))));
            this.lblAvgRate.Location = new System.Drawing.Point(664, 438);
            this.lblAvgRate.Name = "lblAvgRate";
            this.lblAvgRate.Size = new System.Drawing.Size(113, 15);
            this.lblAvgRate.TabIndex = 12;
            this.lblAvgRate.Text = "المتوسط الحسابي: —";
            // 
            // AnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(875, 503);
            this.Controls.Add(this.lblAvgRate);
            this.Controls.Add(this.lblMaxRate);
            this.Controls.Add(this.lblMinRate);
            this.Controls.Add(this.lblDaysCount);
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.btnShowChart);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblAnalysisTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.Name = "AnalysisForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAnalysisTitle;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistory;
        private System.Windows.Forms.Label lblDaysCount;
        private System.Windows.Forms.Label lblMinRate;
        private System.Windows.Forms.Label lblMaxRate;
        private System.Windows.Forms.Label lblAvgRate;
    }
}
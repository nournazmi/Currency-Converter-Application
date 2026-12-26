using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class CurrencyService : BaseCalculator
    {
        private readonly IRateRepository _repository;
        private readonly SortedList<DateTime, ExchangeRate> _archive =
            new SortedList<DateTime, ExchangeRate>();

        private readonly List<Tuple<string, string>> _favorites =
            new List<Tuple<string, string>>();

        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عماني" },
                { "TRY", "ليرة تركية" }
            };

        public CurrencyService(IRateRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public void LoadDefaultFolder()
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            List<ExchangeRate> allDays = _repository.LoadAllFiles(dataFolder);

            foreach (ExchangeRate day in allDays)
            {
                DateTime parsedDate = DateTime.ParseExact(day.date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                _archive[parsedDate.Date] = day;
            }
        }

        public void ImportFile(string filePath)
        {
            ExchangeRate day = _repository.LoadFile(filePath);
            DateTime parsedDate = DateTime.ParseExact(day.date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            _archive[parsedDate.Date] = day;
        }

        public List<DateTime> GetAvailableDates()
        {
            return _archive.Keys.ToList();
        }

        public DateTime? GetLatestDate()
        {
            return _archive.Count == 0 ? (DateTime?)null : _archive.Keys.Last();
        }

        public List<CurrencyRateRow> GetRatesForDate(DateTime date)
        {
            ExchangeRate day;
            if (!_archive.TryGetValue(date.Date, out day))
                return new List<CurrencyRateRow>();

            return day.rates
                .Select(r => new CurrencyRateRow(
                    r.Key,
                    ArabicNames.ContainsKey(r.Key) ? ArabicNames[r.Key] : r.Key,
                    r.Value))
                .ToList();
        }

        public List<string> GetLatestCurrencyCodes()
        {
            DateTime? latest = GetLatestDate();
            if (!latest.HasValue)
                return new List<string>();

            return _archive[latest.Value].rates.Keys.ToList();
        }

        public override decimal CalculateConversion(decimal amount, decimal fromRate, decimal toRate)
        {
            if (amount < 0m)
                throw new ArgumentException("المبلغ يجب ألا يكون سالباً.");

            if (fromRate <= 0m || toRate <= 0m)
                throw new ArgumentException("أسعار العملات يجب أن تكون أكبر من صفر.");

            return amount * (toRate / fromRate);
        }

        public decimal ConvertLatest(decimal amount, string fromCode, string toCode, out decimal unitRate, out DateTime usedDate)
        {
            DateTime? latest = GetLatestDate();
            if (!latest.HasValue)
                throw new InvalidOperationException("لا توجد بيانات أسعار محملة.");

            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                throw new ArgumentException("يجب تحديد رمز العملة المصدر والهدف.");

            string normalizedFrom = fromCode.Trim().ToUpperInvariant();
            string normalizedTo = toCode.Trim().ToUpperInvariant();

            usedDate = latest.Value;
            Dictionary<string, decimal> rates = new Dictionary<string, decimal>(
                _archive[usedDate].rates,
                StringComparer.OrdinalIgnoreCase);

            if (!rates.TryGetValue(normalizedFrom, out decimal fromRate) || fromRate <= 0m)
                throw new KeyNotFoundException($"سعر العملة المصدر ({normalizedFrom}) غير متوفر أو غير صالح.");

            if (!rates.TryGetValue(normalizedTo, out decimal toRate) || toRate <= 0m)
                throw new KeyNotFoundException($"سعر العملة الهدف ({normalizedTo}) غير متوفر أو غير صالح.");

            unitRate = CalculateConversion(1m, fromRate, toRate);
            return CalculateConversion(amount, fromRate, toRate);
        }

        public bool AddFavorite(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                return false;

            string normalizedFrom = fromCode.Trim().ToUpperInvariant();
            string normalizedTo = toCode.Trim().ToUpperInvariant();

            bool exists = _favorites.Any(p =>
                string.Equals(p.Item1, normalizedFrom, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Item2, normalizedTo, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            _favorites.Add(Tuple.Create(normalizedFrom, normalizedTo));
            return true;
        }

        public void RemoveFavorite(Tuple<string, string> pair)
        {
            if (pair == null)
                return;

            string normalizedFrom = (pair.Item1 ?? string.Empty).Trim().ToUpperInvariant();
            string normalizedTo = (pair.Item2 ?? string.Empty).Trim().ToUpperInvariant();

            _favorites.RemoveAll(p =>
                string.Equals(p.Item1, normalizedFrom, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Item2, normalizedTo, StringComparison.OrdinalIgnoreCase));
        }

        public void ClearFavorites()
        {
            _favorites.Clear();
        }

        public List<Tuple<string, string>> GetFavorites()
        {
            return _favorites.ToList();
        }

        public List<TrendPoint> GetTrend(string currencyCode, DateTime start, DateTime end)
        {
            if (start.Date > end.Date)
                throw new ArgumentException("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.");

            List<TrendPoint> points = new List<TrendPoint>();
            foreach (KeyValuePair<DateTime, ExchangeRate> entry in _archive)
            {
                decimal rate;
                if (entry.Key.Date >= start.Date &&
                    entry.Key.Date <= end.Date &&
                    entry.Value.rates.TryGetValue(currencyCode, out rate))
                {
                    points.Add(new TrendPoint { Date = entry.Key, Rate = rate });
                }
            }
            return points;
        }
    }
}
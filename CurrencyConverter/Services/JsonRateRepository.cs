
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CurrencyConverter.Models;
using Newtonsoft.Json;

namespace CurrencyConverter.Services
{
    public class JsonRateRepository : IRateRepository
    {
        public ExchangeRate LoadFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException(
                    "ملف الأسعار غير موجود.", filePath);

            string json = File.ReadAllText(filePath);

            ExchangeRate day =
                JsonConvert.DeserializeObject<ExchangeRate>(json);

            if (day == null ||
                string.IsNullOrWhiteSpace(day.date) ||
                day.rates == null)
                throw new InvalidDataException("محتوى ملف JSON غير صالح.");

            DateTime parsedDate;

            if (!DateTime.TryParseExact(
                day.date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out parsedDate))
                throw new InvalidDataException("صيغة التاريخ غير صحيحة.");

            if (!string.Equals(day.@base, "USD",
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    "العملة المرجعية يجب أن تكون USD.");

            decimal usdRate;

            if (!day.rates.TryGetValue("USD", out usdRate) ||
                usdRate != 1m)
                throw new InvalidDataException(
                    "سعر USD يجب أن يساوي 1.");

            foreach (KeyValuePair<string, decimal> item in day.rates)
            {
                if (item.Value <= 0m)
                    throw new InvalidDataException(
                        "سعر العملة " + item.Key +
                        " يجب أن يكون موجباً.");
            }

            return day;
        }

        public List<ExchangeRate> LoadAllFiles(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(
                    "مجلد Data غير موجود.");

            string[] files =
                Directory.GetFiles(folderPath, "*.json");

            List<ExchangeRate> allRates =
                new List<ExchangeRate>();

            foreach (string file in files)
            {
                allRates.Add(LoadFile(file));
            }

            allRates.Sort((a, b) =>
                DateTime.ParseExact(
                    a.date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture).CompareTo(
                DateTime.ParseExact(
                    b.date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture)));

            return allRates;
        }
    }
}

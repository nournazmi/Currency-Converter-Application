using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CurrencyConverter.Models
{
    public class CurrencyRateRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }

        public CurrencyRateRow()
        {
            Code = string.Empty;
            Name = string.Empty;
        }

        public CurrencyRateRow(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }
    }
}


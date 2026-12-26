using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Models
{
    public class ExchangeRate
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }

        public ExchangeRate()
        {
            date = string.Empty;
            @base = "USD";
            rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }
    }
}

  

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Services
{
    public class BaseCalculator
    {
        public virtual decimal CalculateConversion(decimal amount, decimal fromRate, decimal toRate)
        {
            if (amount < 0m)
                throw new ArgumentException("المبلغ يجب ألا يكون سالباً.");

            if (fromRate <= 0m || toRate <= 0m)
                throw new ArgumentException("أسعار العملات يجب أن تكون أكبر من صفر.");

            return amount * (toRate / fromRate);
        }
    }
}

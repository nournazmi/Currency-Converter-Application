using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface IRateRepository
    {
        ExchangeRate LoadFile(string filePath);

        List<ExchangeRate> LoadAllFiles(string folderPath);
    }
}


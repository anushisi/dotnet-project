using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Dto.ExternalDtos
{
    public class CurrencyResponseDto
    {
        public Dictionary<string, decimal> Data { get; set; } = new();

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACar.Domain.Entities
{
    public class Price
    {
        public int PriceID { get; set; }

        public string Name { get; set; }
        public List<CarPricing> CarPricing { get; set; }
    }
}

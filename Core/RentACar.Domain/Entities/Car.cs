using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACar.Domain.Entities
{
    public class Car
    {
        public int CarID { get; set; }

        public int BrandID { get; set; }
        public Brand Brand { get; set; }

        public string Model { get; set; }
        public string CoverImageUrl { get; set; }

        public int Km { get; set; }

        public string Transmission { get; set; } // e.g., "Automatic", "Manual"

        public byte SeatCount { get; set; } // e.g., 4, 5, 7

        public int LuggageCount { get; set; } // e.g., 1, 2, 3

        public string FuelType { get; set; } // e.g., "Petrol", "Diesel", "Electric"

        public string BigImageUrl { get; set; } 

        public List<CarFeature> CarFeatures { get; set; } 

        public List<CarDescription> CarDescriptions { get; set; }

        public List<CarPricing> CarPricing { get; set; }
    }
}

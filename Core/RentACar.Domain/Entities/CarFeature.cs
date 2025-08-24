using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACar.Domain.Entities
{
    public class CarFeature
    {
        public int CarFeatureID { get; set; }
        public int CarID { get; set; } // Foreign key to Car
        public Car Car { get; set; } // Navigation property to Car
        public int FeatureID { get; set; } // Foreign key to Feature
        public Feature Feature { get; set; } // Navigation property to Feature

        public bool IsAvailable { get; set; } 
    }
}

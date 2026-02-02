using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiPark.Models
{
    public class Car
    {
        public int CarId { get; set; }

        [MaxLength(20)]
        public string LicensePlate { get; set; }

        [MaxLength(50)]
        public string Brand { get; set; }

        [MaxLength(50)]
        public string Model { get; set; }

        public int Year { get; set; }

        [MaxLength(20)]
        public string Color { get; set; }

        [MaxLength(30)]
        public string VehicleType { get; set; }

        public DateTime RegistrationDate { get; set; }

        public DateTime InsuranceExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;

        public int? DriverId { get; set; }
        public Driver Driver { get; set; }

        public ICollection<Trip> Trips { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiPark.Models
{
    public class Trip
    {
        public int TripId { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public int DriverId { get; set; }
        public Driver Driver { get; set; }

        public int CarId { get; set; }
        public Car Car { get; set; }

        public DateTime PickupTime { get; set; }

        public DateTime? DropoffTime { get; set; }

        [MaxLength(200)]
        public string PickupLocation { get; set; }

        [MaxLength(200)]
        public string DropoffLocation { get; set; }

        public decimal Distance { get; set; } 

        public decimal Fare { get; set; }

        [MaxLength(20)]
        public string PaymentMethod { get; set; } 

        public bool IsPaid { get; set; } = false;

        [MaxLength(50)]
        public string Status { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}

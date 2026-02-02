using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace TaxiPark.Models
{
    public class Driver
    {
        public int DriverId { get; set; }

        [MaxLength(100)]
        public string FirstName { get; set; }

        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(20)]
        public string LicenseNumber { get; set; }

        public DateTime LicenseExpiryDate { get; set; }

        public DateTime HireDate { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Trip> Trips { get; set; }
        public ICollection<Car> Cars { get; set; }
    }
}

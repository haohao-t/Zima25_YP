using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Licences
    {
        public Licences()
        {
            LicenceStatusHistory = new HashSet<LicenceStatusHistory>();
            LicencesAndCategories = new HashSet<LicencesAndCategories>();
            VehiclesAndLicences = new HashSet<VehiclesAndLicences>();
        }

        public int LicenceId { get; set; }
        public int DriverId { get; set; }
        public DateTime LicenceDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public string LicenceSeries { get; set; }
        public string LicenceNumber { get; set; }

        public virtual Drivers Driver { get; set; }
        public virtual ICollection<LicenceStatusHistory> LicenceStatusHistory { get; set; }
        public virtual ICollection<LicencesAndCategories> LicencesAndCategories { get; set; }
        public virtual ICollection<VehiclesAndLicences> VehiclesAndLicences { get; set; }
    }
}

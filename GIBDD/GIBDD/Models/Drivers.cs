using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Drivers
    {
        public Drivers()
        {
            DriversAdresses = new HashSet<DriversAdresses>();
            Employment = new HashSet<Employment>();
            Licences = new HashSet<Licences>();
        }

        public int DriverId { get; set; }
        public string DriverName { get; set; }
        public string DriverLastname { get; set; }
        public string DriverMiddlename { get; set; }
        public string PassportSerial { get; set; }
        public string PassportNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Photo { get; set; }
        public string DriverDescription { get; set; }

        public virtual ICollection<DriversAdresses> DriversAdresses { get; set; }
        public virtual ICollection<Employment> Employment { get; set; }
        public virtual ICollection<Licences> Licences { get; set; }
    }
}

using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class DriversAdresses
    {
        public int DriverId { get; set; }
        public int AddressId { get; set; }
        public int? AddressLifeId { get; set; }

        public virtual Addresses Address { get; set; }
        public virtual Addresses AddressLife { get; set; }
        public virtual Drivers Driver { get; set; }
    }
}

using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Addresses
    {
        public Addresses()
        {
            DriversAdressesAddress = new HashSet<DriversAdresses>();
            DriversAdressesAddressLife = new HashSet<DriversAdresses>();
        }

        public int AddressId { get; set; }
        public string Postcode { get; set; }
        public string AddressLine { get; set; }

        public virtual ICollection<DriversAdresses> DriversAdressesAddress { get; set; }
        public virtual ICollection<DriversAdresses> DriversAdressesAddressLife { get; set; }
    }
}

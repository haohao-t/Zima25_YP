using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class VehiclesAndLicences
    {
        public int LicenceId { get; set; }
        public int VehiclesId { get; set; }

        public virtual Licences Licence { get; set; }
        public virtual Vehicles Vehicles { get; set; }
    }
}

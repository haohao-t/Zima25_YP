using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Vehicles
    {
        public Vehicles()
        {
            VehiclesAndLicences = new HashSet<VehiclesAndLicences>();
        }

        public int Id { get; set; }
        public string Vin { get; set; }
        public int ModelId { get; set; }
        public int VehicleYear { get; set; }
        public int VehicleWeight { get; set; }
        public int ColorNum { get; set; }
        public int EngineId { get; set; }
        public int TypeOfDriveId { get; set; }

        public virtual Colors ColorNumNavigation { get; set; }
        public virtual EngineTypes Engine { get; set; }
        public virtual CarModels Model { get; set; }
        public virtual TypeOfDrive TypeOfDrive { get; set; }
        public virtual ICollection<VehiclesAndLicences> VehiclesAndLicences { get; set; }
    }
}

using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class CarModels
    {
        public CarModels()
        {
            Vehicles = new HashSet<Vehicles>();
        }

        public int ModelId { get; set; }
        public int ManufacturerId { get; set; }
        public string ModelName { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }
        public virtual ICollection<Vehicles> Vehicles { get; set; }
    }
}

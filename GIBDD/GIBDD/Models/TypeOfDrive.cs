using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class TypeOfDrive
    {
        public TypeOfDrive()
        {
            Vehicles = new HashSet<Vehicles>();
        }

        public int Id { get; set; }
        public string TypeDriveName { get; set; }

        public virtual ICollection<Vehicles> Vehicles { get; set; }
    }
}

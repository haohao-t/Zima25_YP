using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class EngineTypes
    {
        public EngineTypes()
        {
            Vehicles = new HashSet<Vehicles>();
        }

        public int EngineId { get; set; }
        public string NameEn { get; set; }
        public string NameRu { get; set; }

        public virtual ICollection<Vehicles> Vehicles { get; set; }
    }
}

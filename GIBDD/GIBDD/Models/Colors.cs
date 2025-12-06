using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Colors
    {
        public Colors()
        {
            Vehicles = new HashSet<Vehicles>();
        }

        public int ColorNum { get; set; }
        public string ColorCode { get; set; }
        public string NameRu { get; set; }
        public string ColorNameRu { get; set; }
        public string NameEn { get; set; }
        public string ColorNameEn { get; set; }
        public bool? IsMettalic { get; set; }

        public virtual ICollection<Vehicles> Vehicles { get; set; }
    }
}

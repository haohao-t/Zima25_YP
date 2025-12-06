using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Regions
    {
        public Regions()
        {
            RegionAdditionalCodes = new HashSet<RegionAdditionalCodes>();
        }

        public int RegionId { get; set; }
        public string NameEn { get; set; }
        public string NameRu { get; set; }
        public string SubjectCode { get; set; }
        public string OkatoCode { get; set; }
        public string IsoCode { get; set; }

        public virtual ICollection<RegionAdditionalCodes> RegionAdditionalCodes { get; set; }
    }
}

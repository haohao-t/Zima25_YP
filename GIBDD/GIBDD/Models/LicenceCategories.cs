using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class LicenceCategories
    {
        public LicenceCategories()
        {
            LicencesAndCategories = new HashSet<LicencesAndCategories>();
        }

        public int CategoryId { get; set; }
        public string CategoryCode { get; set; }

        public virtual ICollection<LicencesAndCategories> LicencesAndCategories { get; set; }
    }
}

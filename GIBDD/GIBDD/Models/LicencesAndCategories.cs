using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class LicencesAndCategories
    {
        public int LicenceId { get; set; }
        public int CategoryId { get; set; }

        public virtual LicenceCategories Category { get; set; }
        public virtual Licences Licence { get; set; }
    }
}

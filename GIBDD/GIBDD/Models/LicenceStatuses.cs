using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class LicenceStatuses
    {
        public LicenceStatuses()
        {
            LicenceStatusHistory = new HashSet<LicenceStatusHistory>();
        }

        public int Id { get; set; }
        public string StatusName { get; set; }

        public virtual ICollection<LicenceStatusHistory> LicenceStatusHistory { get; set; }
    }
}

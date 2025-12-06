using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class LicenceStatusHistory
    {
        public int Id { get; set; }
        public int LicenceId { get; set; }
        public int StatusId { get; set; }
        public DateTime ChangeDate { get; set; }
        public string Reason { get; set; }

        public virtual Licences Licence { get; set; }
        public virtual LicenceStatuses Status { get; set; }
    }
}

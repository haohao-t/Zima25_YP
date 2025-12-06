using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class Employment
    {
        public int EmploymentId { get; set; }
        public int DriverId { get; set; }
        public int CompanyId { get; set; }
        public int JobId { get; set; }

        public virtual Companies Company { get; set; }
        public virtual Drivers Driver { get; set; }
        public virtual Jobs Job { get; set; }
    }
}

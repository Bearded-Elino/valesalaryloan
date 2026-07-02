using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Employer.Events
{
    public class PortalAccountCreatedEvent
    {
        public string CompanyName { get; init; }
        public string HrEmail { get; init; }
        public string TempPassword { get; init; }
    }
}

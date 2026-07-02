using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Employer.Dtos.Responses
{
    public class PartnerEmployeeDto
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string FullName { get; set; }
        public string OfficialEmail { get; set; }
        public string StaffId { get; set; }
    }
}

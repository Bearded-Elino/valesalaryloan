using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace Vale.Employer.Entities
{
    public class PartnerEmployee : Entity<Guid>
    {
        public Guid CompanyId { get; private set; }
        public string FullName { get; private set; }
        public string OfficialEmail { get; private set; }
        public string StaffId { get; private set; }

        protected PartnerEmployee()
        {
            // EF Core
        }

        public PartnerEmployee(
            Guid id,
            Guid companyId,
            string fullName,
            string officialEmail,
            string staffId)
            : base(id)
        {
            CompanyId = companyId;
            FullName = fullName;
            OfficialEmail = officialEmail;
            StaffId = staffId;
        }
    }

}

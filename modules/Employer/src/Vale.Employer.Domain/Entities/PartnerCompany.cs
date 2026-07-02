using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vale.Employer.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace Vale.Employer.Entities
{
    public class PartnerCompany : FullAuditedAggregateRoot<Guid>
    {
        public string CompanyCode { get; private set; }
        public string CompanyName { get; private set; }
        public string ContactEmail { get; private set; }
        public string ContactNumber { get; private set; }
        public string ContactName { get; private set; }
        public PartnerCompanyStatus OnboardingStatus { get; private set; }
        public Guid? IdentityUserId { get; private set; }
        public MakerCheckerStatus ApprovalStatus { get; private set; }

        public List<string> CompanyDomains { get; private set; } = new();
        public Industry Industry { get; private set; }
        public CompanySize CompanySize { get; private set; }
        public List<string> Branches { get; private set; } = new();
        public Guid? ReviewedByUserId { get; private set; }


        protected PartnerCompany() { } // EF Core

        public static PartnerCompany Onboard(Guid id, string companyCode, string companyName, string contactEmail, string contactName,
        string contactNumber,
        List<string> companyDomains,
        Industry industry,
        CompanySize companySize,
        List<string> branches)
        {
            return new PartnerCompany
            {
                Id = id,
                CompanyCode = companyCode,
                CompanyName = companyName,
                ContactEmail = contactEmail,
                ContactName = contactName,
                OnboardingStatus = PartnerCompanyStatus.PendingFirstLogin,
                ContactNumber = contactNumber,
                CompanyDomains = companyDomains,
                Industry = industry,
                CompanySize = companySize,
                Branches = branches,
                ApprovalStatus = MakerCheckerStatus.Pending
            };
        }

        public void LinkIdentityUser(Guid identityUserId)
        {
            IdentityUserId = identityUserId;
        }

        public void Approve(Guid approvedByUserId)
        {
            ApprovalStatus = MakerCheckerStatus.Approved;
            ReviewedByUserId = approvedByUserId;
        }

        public void Reject(Guid rejectedByUserId)
        {
            ApprovalStatus = MakerCheckerStatus.Rejected;
            ReviewedByUserId = rejectedByUserId;
        }
    }



}

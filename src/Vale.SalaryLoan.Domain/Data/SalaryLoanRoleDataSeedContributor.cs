using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;

namespace Vale.SalaryLoan.Data
{
    public class SalaryLoanRoleDataSeedContributor
    : IDataSeedContributor, ITransientDependency
    {
        private readonly IGuidGenerator _guidGenerator;
        private readonly IdentityRoleManager _roleManager;

        private static readonly string[] DefaultRoles =
        [
            "Employee",
            "Employer",
            "CreditOfficer",
            "LoanOfficer",
            "ComplianceOfficer"
        ];

        public SalaryLoanRoleDataSeedContributor(
            IGuidGenerator guidGenerator,
            IdentityRoleManager roleManager)
        {
            _guidGenerator = guidGenerator;
            _roleManager = roleManager;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            foreach (var roleName in DefaultRoles)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(
                        new IdentityRole(
                            _guidGenerator.Create(),
                            roleName));
                }
            }
        }
    }
}

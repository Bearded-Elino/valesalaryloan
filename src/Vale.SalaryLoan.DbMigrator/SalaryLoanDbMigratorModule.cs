using Vale.Employer.EntityFrameworkCore;
using Vale.SalaryLoan.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Vale.SalaryLoan.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(SalaryLoanEntityFrameworkCoreModule),
        typeof(EmployerEntityFrameworkCoreModule),

    typeof(SalaryLoanApplicationContractsModule)
    )]
public class SalaryLoanDbMigratorModule : AbpModule
{
}

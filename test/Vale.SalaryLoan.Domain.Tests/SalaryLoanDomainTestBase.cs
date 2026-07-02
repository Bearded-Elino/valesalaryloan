using Volo.Abp.Modularity;

namespace Vale.SalaryLoan;

/* Inherit from this class for your domain layer tests. */
public abstract class SalaryLoanDomainTestBase<TStartupModule> : SalaryLoanTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}

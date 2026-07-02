using Volo.Abp.Modularity;

namespace Vale.SalaryLoan;

public abstract class SalaryLoanApplicationTestBase<TStartupModule> : SalaryLoanTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}

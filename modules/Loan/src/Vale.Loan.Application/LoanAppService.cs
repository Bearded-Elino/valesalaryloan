using Vale.Loan.Localization;
using Volo.Abp.Application.Services;

namespace Vale.Loan;

public abstract class LoanAppService : ApplicationService
{
    protected LoanAppService()
    {
        LocalizationResource = typeof(LoanResource);
        ObjectMapperContext = typeof(LoanApplicationModule);
    }
}

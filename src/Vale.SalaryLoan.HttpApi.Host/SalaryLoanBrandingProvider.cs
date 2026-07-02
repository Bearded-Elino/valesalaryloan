using Microsoft.Extensions.Localization;
using Vale.SalaryLoan.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Vale.SalaryLoan;

[Dependency(ReplaceServices = true)]
public class SalaryLoanBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<SalaryLoanResource> _localizer;

    public SalaryLoanBrandingProvider(IStringLocalizer<SalaryLoanResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}

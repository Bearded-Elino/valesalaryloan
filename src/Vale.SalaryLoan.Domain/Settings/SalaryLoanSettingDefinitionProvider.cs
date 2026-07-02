using Volo.Abp.Settings;

namespace Vale.SalaryLoan.Settings;

public class SalaryLoanSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(SalaryLoanSettings.MySetting1));
    }
}

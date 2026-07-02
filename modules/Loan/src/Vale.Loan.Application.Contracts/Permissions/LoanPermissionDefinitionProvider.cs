using Vale.Loan.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.Loan.Permissions;

public class LoanPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(LoanPermissions.GroupName, L("Permission:Loan"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<LoanResource>(name);
    }
}

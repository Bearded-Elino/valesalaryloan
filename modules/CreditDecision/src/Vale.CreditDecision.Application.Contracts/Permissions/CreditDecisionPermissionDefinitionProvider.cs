using Vale.CreditDecision.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.CreditDecision.Permissions;

public class CreditDecisionPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(CreditDecisionPermissions.GroupName, L("Permission:CreditDecision"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CreditDecisionResource>(name);
    }
}

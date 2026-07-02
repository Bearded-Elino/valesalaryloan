using Vale.Mandate.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.Mandate.Permissions;

public class MandatePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MandatePermissions.GroupName, L("Permission:Mandate"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<MandateResource>(name);
    }
}

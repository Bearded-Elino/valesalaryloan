using Vale.Integration.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.Integration.Permissions;

public class IntegrationPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(IntegrationPermissions.GroupName, L("Permission:Integration"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<IntegrationResource>(name);
    }
}

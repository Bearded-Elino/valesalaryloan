using Vale.OperationsDashboard.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.OperationsDashboard.Permissions;

public class OperationsDashboardPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(OperationsDashboardPermissions.GroupName, L("Permission:OperationsDashboard"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<OperationsDashboardResource>(name);
    }
}

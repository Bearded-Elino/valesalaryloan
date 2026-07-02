using Vale.Employer.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.Employer.Permissions;

public class EmployerPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(EmployerPermissions.GroupName, L("Permission:Employer"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<EmployerResource>(name);
    }
}

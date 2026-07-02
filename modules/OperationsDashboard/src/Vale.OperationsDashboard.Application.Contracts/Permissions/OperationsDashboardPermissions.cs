using Volo.Abp.Reflection;

namespace Vale.OperationsDashboard.Permissions;

public class OperationsDashboardPermissions
{
    public const string GroupName = "OperationsDashboard";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(OperationsDashboardPermissions));
    }
}

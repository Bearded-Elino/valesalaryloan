using Volo.Abp.Reflection;

namespace Vale.Employer.Permissions;

public class EmployerPermissions
{
    public const string GroupName = "Employer";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(EmployerPermissions));
    }
}

using Volo.Abp.Reflection;

namespace Vale.Mandate.Permissions;

public class MandatePermissions
{
    public const string GroupName = "Mandate";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(MandatePermissions));
    }
}

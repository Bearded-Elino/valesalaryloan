using Volo.Abp.Reflection;

namespace Vale.CreditDecision.Permissions;

public class CreditDecisionPermissions
{
    public const string GroupName = "CreditDecision";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(CreditDecisionPermissions));
    }
}

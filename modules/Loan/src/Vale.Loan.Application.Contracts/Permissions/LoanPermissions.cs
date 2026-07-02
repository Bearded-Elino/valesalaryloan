using Volo.Abp.Reflection;

namespace Vale.Loan.Permissions;

public class LoanPermissions
{
    public const string GroupName = "Loan";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(LoanPermissions));
    }
}

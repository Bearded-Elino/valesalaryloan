namespace Vale.Employer;

public static class EmployerDbProperties
{
    public static string DbTablePrefix { get; set; } = "Employer";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Employer";
}

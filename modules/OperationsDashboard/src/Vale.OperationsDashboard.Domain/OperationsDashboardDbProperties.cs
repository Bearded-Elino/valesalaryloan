namespace Vale.OperationsDashboard;

public static class OperationsDashboardDbProperties
{
    public static string DbTablePrefix { get; set; } = "OperationsDashboard";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "OperationsDashboard";
}

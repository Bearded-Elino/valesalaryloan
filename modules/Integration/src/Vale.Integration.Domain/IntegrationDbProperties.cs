namespace Vale.Integration;

public static class IntegrationDbProperties
{
    public static string DbTablePrefix { get; set; } = "Integration";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Integration";
}

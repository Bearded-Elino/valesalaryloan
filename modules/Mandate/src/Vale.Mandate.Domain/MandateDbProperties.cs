namespace Vale.Mandate;

public static class MandateDbProperties
{
    public static string DbTablePrefix { get; set; } = "Mandate";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Mandate";
}

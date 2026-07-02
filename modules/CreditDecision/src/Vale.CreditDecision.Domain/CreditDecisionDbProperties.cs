namespace Vale.CreditDecision;

public static class CreditDecisionDbProperties
{
    public static string DbTablePrefix { get; set; } = "CreditDecision";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "CreditDecision";
}

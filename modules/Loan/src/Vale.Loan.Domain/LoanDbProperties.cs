namespace Vale.Loan;

public static class LoanDbProperties
{
    public static string DbTablePrefix { get; set; } = "Loan";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Loan";
}

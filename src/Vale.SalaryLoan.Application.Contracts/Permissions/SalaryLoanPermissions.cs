namespace Vale.SalaryLoan.Permissions;

public static class SalaryLoanPermissions
{
    public const string GroupName = "SalaryLoan";

    public static class Loans
    {
        public const string Default = GroupName + ".Loans";
        public const string Apply = Default + ".Apply";
        public const string View = Default + ".View";
        public const string Liquidate = Default + ".Liquidate";
    }

    public static class Employer
    {
        public const string Default = GroupName + ".Employer";
        public const string Manage = Default + ".Manage";
        public const string Verify = Default + ".Verify";
    }

    public static class CreditOps
    {
        public const string Default = GroupName + ".CreditOps";
        public const string View = Default + ".View";
        public const string Override = Default + ".Override";
    }

    public static class LoanOps
    {
        public const string Default = GroupName + ".LoanOps";
        public const string View = Default + ".View";
        public const string FollowUp = Default + ".FollowUp";
    }

    public static class Compliance
    {
        public const string Default = GroupName + ".Compliance";
        public const string KybReview = Default + ".KybReview";
    }
}

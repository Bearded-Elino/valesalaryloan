using Vale.SalaryLoan.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Vale.SalaryLoan.Permissions;

public class SalaryLoanPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(
            SalaryLoanPermissions.GroupName,
            L("Permission:SalaryLoan"));

        // --- Loans (Employee role) ---
        var loans = group.AddPermission(
            SalaryLoanPermissions.Loans.Default, L("Permission:Loans"));
        loans.AddChild(
            SalaryLoanPermissions.Loans.Apply, L("Permission:Loans.Apply"));
        loans.AddChild(
            SalaryLoanPermissions.Loans.View, L("Permission:Loans.View"));
        loans.AddChild(
            SalaryLoanPermissions.Loans.Liquidate, L("Permission:Loans.Liquidate"));

        // --- Employer (Employer role) ---
        var employer = group.AddPermission(
            SalaryLoanPermissions.Employer.Default, L("Permission:Employer"));
        employer.AddChild(
            SalaryLoanPermissions.Employer.Manage, L("Permission:Employer.Manage"));
        employer.AddChild(
            SalaryLoanPermissions.Employer.Verify, L("Permission:Employer.Verify"));

        // --- Credit Ops (CreditOfficer role) ---
        var creditOps = group.AddPermission(
            SalaryLoanPermissions.CreditOps.Default, L("Permission:CreditOps"));
        creditOps.AddChild(
            SalaryLoanPermissions.CreditOps.View, L("Permission:CreditOps.View"));
        creditOps.AddChild(
            SalaryLoanPermissions.CreditOps.Override, L("Permission:CreditOps.Override"));

        // --- Loan Ops (LoanOfficer role) ---
        var loanOps = group.AddPermission(
            SalaryLoanPermissions.LoanOps.Default, L("Permission:LoanOps"));
        loanOps.AddChild(
            SalaryLoanPermissions.LoanOps.View, L("Permission:LoanOps.View"));
        loanOps.AddChild(
            SalaryLoanPermissions.LoanOps.FollowUp, L("Permission:LoanOps.FollowUp"));

        // --- Compliance (ComplianceOfficer role) ---
        var compliance = group.AddPermission(
            SalaryLoanPermissions.Compliance.Default, L("Permission:Compliance"));
        compliance.AddChild(
            SalaryLoanPermissions.Compliance.KybReview, L("Permission:Compliance.KybReview"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SalaryLoanResource>(name);
    }
}
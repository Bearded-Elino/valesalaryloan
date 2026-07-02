using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vale.SalaryLoan.Migrations
{
    /// <inheritdoc />
    public partial class AddPartnerCompanyOnboardingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "PartnerCompanies",
                newName: "OnboardingStatus");

            migrationBuilder.RenameColumn(
                name: "HrEmail",
                table: "PartnerCompanies",
                newName: "ContactEmail");

            migrationBuilder.RenameIndex(
                name: "IX_PartnerCompanies_HrEmail",
                table: "PartnerCompanies",
                newName: "IX_PartnerCompanies_ContactEmail");

            migrationBuilder.AddColumn<int>(
                name: "ApprovalStatus",
                table: "PartnerCompanies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Branches",
                table: "PartnerCompanies",
                type: "json",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "CompanyDomains",
                table: "PartnerCompanies",
                type: "json",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "CompanySize",
                table: "PartnerCompanies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                table: "PartnerCompanies",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactNumber",
                table: "PartnerCompanies",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Industry",
                table: "PartnerCompanies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewedByUserId",
                table: "PartnerCompanies",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerCompanies_CompanyName",
                table: "PartnerCompanies",
                column: "CompanyName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerCompanies_CompanyName",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "Branches",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "CompanyDomains",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "CompanySize",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "ContactName",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "ContactNumber",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "Industry",
                table: "PartnerCompanies");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "PartnerCompanies");

            migrationBuilder.RenameColumn(
                name: "OnboardingStatus",
                table: "PartnerCompanies",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "ContactEmail",
                table: "PartnerCompanies",
                newName: "HrEmail");

            migrationBuilder.RenameIndex(
                name: "IX_PartnerCompanies_ContactEmail",
                table: "PartnerCompanies",
                newName: "IX_PartnerCompanies_HrEmail");
        }
    }
}

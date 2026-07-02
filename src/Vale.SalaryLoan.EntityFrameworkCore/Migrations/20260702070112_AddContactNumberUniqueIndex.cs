using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vale.SalaryLoan.Migrations
{
    /// <inheritdoc />
    public partial class AddContactNumberUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PartnerCompanies_ContactNumber",
                table: "PartnerCompanies",
                column: "ContactNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerCompanies_ContactNumber",
                table: "PartnerCompanies");
        }
    }
}

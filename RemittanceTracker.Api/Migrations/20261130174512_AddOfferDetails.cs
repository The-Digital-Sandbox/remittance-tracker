using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemittanceTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliveryMethod",
                table: "Offers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "QuotedAmount",
                table: "Offers",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SourceUrl",
                table: "Offers",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryMethod",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "QuotedAmount",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "SourceUrl",
                table: "Offers");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RemittanceTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferBenchmark : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BenchmarkRate",
                table: "Offers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "BenchmarkRateDate",
                table: "Offers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BenchmarkSource",
                table: "Offers",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BenchmarkRate",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "BenchmarkRateDate",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "BenchmarkSource",
                table: "Offers");
        }
    }
}

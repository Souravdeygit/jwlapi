using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations;

/// <inheritdoc />
public partial class _20261222120758_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EmployeeId = table.Column<string>(type: "TEXT", nullable: false),
                FullName = table.Column<string>(type: "TEXT", nullable: false),
                Designation = table.Column<string>(type: "TEXT", nullable: true),
                Department = table.Column<string>(type: "TEXT", nullable: true),
                Phone = table.Column<string>(type: "TEXT", nullable: true),
                Email = table.Column<string>(type: "TEXT", nullable: true),
                DateOfBirth = table.Column<DateTime>(type: "TEXT", nullable: true),
                Gender = table.Column<string>(type: "TEXT", nullable: true),
                JoiningDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                MonthlySalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                EmergencyContact = table.Column<string>(type: "TEXT", nullable: true),
                Address = table.Column<string>(type: "TEXT", nullable: true),
                Photo = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "JewelleryCostings",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                InvoiceNumber = table.Column<string>(type: "TEXT", nullable: false),
                InvoiceDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                CustomerName = table.Column<string>(type: "TEXT", nullable: false),
                CustomerPhone = table.Column<string>(type: "TEXT", nullable: true),
                CustomerAddress = table.Column<string>(type: "TEXT", nullable: true),
                ItemName = table.Column<string>(type: "TEXT", nullable: true),
                MetalPurity = table.Column<string>(type: "TEXT", nullable: true),
                GrossWeight = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                NetWeight = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                ItemDescription = table.Column<string>(type: "TEXT", nullable: true),
                Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TaxPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                GrandTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Notes = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JewelleryCostings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                email = table.Column<string>(type: "TEXT", nullable: false),
                password = table.Column<string>(type: "TEXT", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Stock = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "JewelleryCostingItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                JewelleryCostingId = table.Column<int>(type: "INTEGER", nullable: false),
                Category = table.Column<string>(type: "TEXT", nullable: false),
                CustomCategory = table.Column<string>(type: "TEXT", nullable: true),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JewelleryCostingItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_JewelleryCostingItems_JewelleryCostings_JewelleryCostingId",
                    column: x => x.JewelleryCostingId,
                    principalTable: "JewelleryCostings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_JewelleryCostingItems_JewelleryCostingId",
            table: "JewelleryCostingItems",
            column: "JewelleryCostingId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropTable(
            name: "JewelleryCostingItems");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "JewelleryCostings");
    }
}

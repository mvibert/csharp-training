using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CSharpTraining.Migrations;

/// <inheritdoc />
public partial class _20261211152642_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clients",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nom = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Actif = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Commandes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClientId = table.Column<int>(type: "INTEGER", nullable: false),
                Creation = table.Column<DateTimeOffset>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')"),
                ClientsId = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Commandes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Commandes_Clients_ClientsId",
                    column: x => x.ClientsId,
                    principalTable: "Clients",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_ClientsId",
            table: "Commandes",
            column: "ClientsId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Commandes");

        migrationBuilder.DropTable(
            name: "Clients");
    }
}

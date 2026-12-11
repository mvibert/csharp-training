using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CSharpTraining.Migrations;

/// <inheritdoc />
public partial class _20261211154043_CorrectionCleEtrangereCommande : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Commandes_Clients_ClientsId",
            table: "Commandes");

        migrationBuilder.DropIndex(
            name: "IX_Commandes_ClientsId",
            table: "Commandes");

        migrationBuilder.DropColumn(
            name: "ClientsId",
            table: "Commandes");

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_ClientId",
            table: "Commandes",
            column: "ClientId");

        migrationBuilder.AddForeignKey(
            name: "FK_Commandes_Clients_ClientId",
            table: "Commandes",
            column: "ClientId",
            principalTable: "Clients",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Commandes_Clients_ClientId",
            table: "Commandes");

        migrationBuilder.DropIndex(
            name: "IX_Commandes_ClientId",
            table: "Commandes");

        migrationBuilder.AddColumn<int>(
            name: "ClientsId",
            table: "Commandes",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Commandes_ClientsId",
            table: "Commandes",
            column: "ClientsId");

        migrationBuilder.AddForeignKey(
            name: "FK_Commandes_Clients_ClientsId",
            table: "Commandes",
            column: "ClientsId",
            principalTable: "Clients",
            principalColumn: "Id");
    }
}

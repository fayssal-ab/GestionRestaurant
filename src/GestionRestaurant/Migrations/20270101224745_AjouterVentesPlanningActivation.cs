using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionRestaurant.Migrations
{
    /// <inheritdoc />
    public partial class AjouterVentesPlanningActivation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EmailConfirme",
                table: "Utilisateurs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "JetonActivation",
                table: "Utilisateurs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "JetonExpiration",
                table: "Utilisateurs",
                type: "datetime2",
                nullable: true);

            // Les comptes créés avant cette migration restent utilisables sans activation
            migrationBuilder.Sql("UPDATE Utilisateurs SET EmailConfirme = 1");

            migrationBuilder.CreateTable(
                name: "Horaires",
                columns: table => new
                {
                    IdHoraire = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Jour = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeureDebut = table.Column<TimeSpan>(type: "time", nullable: false),
                    HeureFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    EmployeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horaires", x => x.IdHoraire);
                    table.ForeignKey(
                        name: "FK_Horaires_Utilisateurs_EmployeId",
                        column: x => x.EmployeId,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Taches",
                columns: table => new
                {
                    IdTache = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taches", x => x.IdTache);
                    table.ForeignKey(
                        name: "FK_Taches_Utilisateurs_EmployeId",
                        column: x => x.EmployeId,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ventes",
                columns: table => new
                {
                    IdVente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateVente = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontantTotal = table.Column<double>(type: "float", nullable: false),
                    CommandeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventes", x => x.IdVente);
                    table.ForeignKey(
                        name: "FK_Ventes_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "IdCommande",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Factures",
                columns: table => new
                {
                    IdFacture = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateFacture = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontantHT = table.Column<double>(type: "float", nullable: false),
                    Remise = table.Column<double>(type: "float", nullable: false),
                    MontantTTC = table.Column<double>(type: "float", nullable: false),
                    VenteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factures", x => x.IdFacture);
                    table.ForeignKey(
                        name: "FK_Factures_Ventes_VenteId",
                        column: x => x.VenteId,
                        principalTable: "Ventes",
                        principalColumn: "IdVente",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Factures_VenteId",
                table: "Factures",
                column: "VenteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Horaires_EmployeId",
                table: "Horaires",
                column: "EmployeId");

            migrationBuilder.CreateIndex(
                name: "IX_Taches_EmployeId",
                table: "Taches",
                column: "EmployeId");

            migrationBuilder.CreateIndex(
                name: "IX_Ventes_CommandeId",
                table: "Ventes",
                column: "CommandeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Factures");

            migrationBuilder.DropTable(
                name: "Horaires");

            migrationBuilder.DropTable(
                name: "Taches");

            migrationBuilder.DropTable(
                name: "Ventes");

            migrationBuilder.DropColumn(
                name: "EmailConfirme",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "JetonActivation",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "JetonExpiration",
                table: "Utilisateurs");
        }
    }
}

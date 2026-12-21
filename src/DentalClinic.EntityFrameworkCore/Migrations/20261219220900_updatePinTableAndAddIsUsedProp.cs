using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalClinic.Migrations
{
    /// <inheritdoc />
    public partial class updatePinTableAndAddIsUsedProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pins_Patients_PatientId",
                table: "Pins");

            migrationBuilder.DropIndex(
                name: "IX_Pins_PatientId",
                table: "Pins");

            migrationBuilder.DropColumn(
                name: "PatientName",
                table: "Pins");

            migrationBuilder.AddColumn<bool>(
                name: "IsUsed",
                table: "Pins",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsUsed",
                table: "Pins");

            migrationBuilder.AddColumn<string>(
                name: "PatientName",
                table: "Pins",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Pins_PatientId",
                table: "Pins",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pins_Patients_PatientId",
                table: "Pins",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BPOR.Domain.Migrations
{
    /// <inheritdoc />
    public partial class CRNCC3029Addindexforfilteringperformance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ParticipantContactMethod_IsDeleted_ParticipantId_ContactMeth~",
                table: "ParticipantContactMethod",
                columns: new[] { "IsDeleted", "ParticipantId", "ContactMethodId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ParticipantContactMethod_IsDeleted_ParticipantId_ContactMeth~",
                table: "ParticipantContactMethod");
        }
    }
}

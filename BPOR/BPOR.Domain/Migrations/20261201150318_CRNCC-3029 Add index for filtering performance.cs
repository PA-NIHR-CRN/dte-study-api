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
                name: "IX_ParticipantContactMethod_Method_Deleted_Participant",
                table: "ParticipantContactMethod",
                columns: new[] { "ContactMethodId", "IsDeleted", "ParticipantId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ParticipantContactMethod_Method_Deleted_Participant",
                table: "ParticipantContactMethod");
        }
    }
}

using BPOR.Domain.Entities;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Pomelo.EntityFrameworkCore.MySql.Metadata;

#nullable disable

namespace BPOR.Domain.Migrations;

[DbContext(typeof(ParticipantDbContext))]
[Migration("20261218095022_AddStudyType")]
public partial class AddStudyType : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SysRefStudyType",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SysRefStudyType", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "SysRefStudyType",
            columns: new[] { "Id", "Description" },
            values: new object[,]
            {
                { 1, "Study" },
                { 2, "Opportunity" }
            });

        migrationBuilder.AddColumn<int>(
            name: "StudyTypeId",
            table: "Studies",
            type: "int",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.CreateIndex(
            name: "IX_Studies_StudyTypeId",
            table: "Studies",
            column: "StudyTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Studies_SysRefStudyType_StudyTypeId",
            table: "Studies",
            column: "StudyTypeId",
            principalTable: "SysRefStudyType",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Studies_SysRefStudyType_StudyTypeId",
            table: "Studies");

        migrationBuilder.DropIndex(
            name: "IX_Studies_StudyTypeId",
            table: "Studies");

        migrationBuilder.DropColumn(
            name: "StudyTypeId",
            table: "Studies");

        migrationBuilder.DropTable(
            name: "SysRefStudyType");
    }
}

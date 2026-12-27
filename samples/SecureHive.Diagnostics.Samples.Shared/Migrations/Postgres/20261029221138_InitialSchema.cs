using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecureHive.Diagnostics.Samples.Shared.Migrations.Postgres;

/// <inheritdoc />
public partial class InitialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "diagnostics_sample",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_diagnostics_sample", x => x.id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "diagnostics_sample");
    }
}

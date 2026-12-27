using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecureHive.Diagnostics.Samples.Shared.Migrations.Sqlite;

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
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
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

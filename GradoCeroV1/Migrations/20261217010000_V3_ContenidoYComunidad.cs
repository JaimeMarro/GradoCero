using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradoCeroV1.Migrations;

public partial class V3_ContenidoYComunidad : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        var fechaActualSql = migrationBuilder.ActiveProvider.Contains("Npgsql", StringComparison.Ordinal)
            ? "CURRENT_TIMESTAMP"
            : "SYSUTCDATETIME()";
        migrationBuilder.AddColumn<DateTime>(
            name: "FechaCreacion", table: "Alabanzas", nullable: false,
            defaultValueSql: fechaActualSql);
        migrationBuilder.AddColumn<int>(
            name: "Puntuacion", table: "Alabanzas", nullable: false, defaultValue: 0);
        migrationBuilder.AddColumn<string>(
            name: "VideoUrl", table: "Alabanzas", maxLength: 500, nullable: true);

        if (migrationBuilder.ActiveProvider.Contains("Npgsql", StringComparison.Ordinal))
            migrationBuilder.Sql("UPDATE \"Alabanzas\" SET \"TonoBase\" = 'Bbm' WHERE \"TonoBase\" = 'A#m';");
        else
            migrationBuilder.Sql("UPDATE [Alabanzas] SET [TonoBase] = N'Bbm' WHERE [TonoBase] = N'A#m';");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "FechaCreacion", table: "Alabanzas");
        migrationBuilder.DropColumn(name: "Puntuacion", table: "Alabanzas");
        migrationBuilder.DropColumn(name: "VideoUrl", table: "Alabanzas");
    }
}

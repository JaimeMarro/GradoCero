using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradoCeroV1.Migrations
{
    /// <inheritdoc />
    public partial class V2_ModoString_TonoBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider.Contains("Npgsql", StringComparison.Ordinal))
            {
                migrationBuilder.Sql("""
                    ALTER TABLE "Alabanzas"
                    ALTER COLUMN "Modo" TYPE text
                    USING CASE WHEN "Modo" THEN 'MenorArmonico' ELSE 'Mayor' END;
                    ALTER TABLE "Alabanzas" ALTER COLUMN "Modo" DROP NOT NULL;
                    """);
                migrationBuilder.AddColumn<string>(name: "TonoBase", table: "Alabanzas", nullable: true);
                return;
            }

            migrationBuilder.Sql("ALTER TABLE [Alabanzas] ALTER COLUMN [Modo] nvarchar(max) NULL;");
            migrationBuilder.Sql("""
                UPDATE [Alabanzas]
                SET [Modo] = CASE WHEN [Modo] IN (N'1', N'true', N'True', N'MenorArmonico')
                                  THEN N'MenorArmonico' ELSE N'Mayor' END;
                """);
            migrationBuilder.AddColumn<string>(name: "TonoBase", table: "Alabanzas", nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "TonoBase", table: "Alabanzas");

            if (migrationBuilder.ActiveProvider.Contains("Npgsql", StringComparison.Ordinal))
            {
                migrationBuilder.Sql("""
                    ALTER TABLE "Alabanzas"
                    ALTER COLUMN "Modo" TYPE boolean
                    USING CASE WHEN "Modo" IS NULL OR "Modo" = 'Mayor' THEN FALSE ELSE TRUE END;
                    ALTER TABLE "Alabanzas" ALTER COLUMN "Modo" SET NOT NULL;
                    """);
                return;
            }

            migrationBuilder.Sql("""
                UPDATE [Alabanzas]
                SET [Modo] = CASE WHEN [Modo] IS NULL OR [Modo] = N'Mayor' THEN N'0' ELSE N'1' END;
                ALTER TABLE [Alabanzas] ALTER COLUMN [Modo] bit NOT NULL;
                """);
        }
    }
}

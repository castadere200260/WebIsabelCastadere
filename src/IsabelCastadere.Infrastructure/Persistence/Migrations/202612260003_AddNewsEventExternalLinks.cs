using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IsabelCastadere.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("202612260003_AddNewsEventExternalLinks")]
public sealed class AddNewsEventExternalLinks : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "NewsEvents"
                ADD COLUMN IF NOT EXISTS "WebsiteUrl" character varying(500),
                ADD COLUMN IF NOT EXISTS "FacebookUrl" character varying(500),
                ADD COLUMN IF NOT EXISTS "InstagramUrl" character varying(500);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "NewsEvents"
                DROP COLUMN IF EXISTS "WebsiteUrl",
                DROP COLUMN IF EXISTS "FacebookUrl",
                DROP COLUMN IF EXISTS "InstagramUrl";
            """);
    }
}
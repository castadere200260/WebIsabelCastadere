using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IsabelCastadere.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("202612260002_AddNewsEvents")]
public sealed class AddNewsEvents : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE IF NOT EXISTS "NewsEvents" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Title" character varying(180) NOT NULL,
                "Slug" character varying(200) NOT NULL,
                "Kind" character varying(20) NOT NULL,
                "Summary" character varying(600),
                "Body" text NOT NULL,
                "ImagePath" character varying(500),
                "AltText" character varying(300),
                "Location" character varying(180),
                "StartsAt" timestamp with time zone,
                "EndsAt" timestamp with time zone,
                "IsPublished" boolean NOT NULL,
                "PublishedAt" timestamp with time zone,
                "SortOrder" integer NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL,
                "UpdatedAt" timestamp with time zone NOT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_NewsEvents_Slug"
                ON "NewsEvents" ("Slug");

            CREATE INDEX IF NOT EXISTS "IX_NewsEvents_IsPublished_PublishedAt"
                ON "NewsEvents" ("IsPublished", "PublishedAt");

            CREATE INDEX IF NOT EXISTS "IX_NewsEvents_Kind"
                ON "NewsEvents" ("Kind");
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE IF EXISTS "NewsEvents";
            """);
    }
}
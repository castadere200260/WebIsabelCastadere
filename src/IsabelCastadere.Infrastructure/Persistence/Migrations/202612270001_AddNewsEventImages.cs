using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IsabelCastadere.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("202612270001_AddNewsEventImages")]
public sealed class AddNewsEventImages : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE IF NOT EXISTS "NewsEventImages" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "NewsEventId" uuid NOT NULL,
                "ImagePath" character varying(500) NOT NULL,
                "AltText" character varying(300),
                "SortOrder" integer NOT NULL,
                CONSTRAINT "FK_NewsEventImages_NewsEvents_NewsEventId"
                    FOREIGN KEY ("NewsEventId") REFERENCES "NewsEvents" ("Id") ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS "IX_NewsEventImages_NewsEventId_SortOrder"
                ON "NewsEventImages" ("NewsEventId", "SortOrder");

            INSERT INTO "NewsEventImages" ("Id", "NewsEventId", "ImagePath", "AltText", "SortOrder")
            SELECT gen_random_uuid(), event."Id", event."ImagePath", event."AltText", 0
            FROM "NewsEvents" AS event
            WHERE event."ImagePath" IS NOT NULL
              AND btrim(event."ImagePath") <> ''
              AND NOT EXISTS (
                  SELECT 1
                  FROM "NewsEventImages" AS image
                  WHERE image."NewsEventId" = event."Id"
                    AND image."ImagePath" = event."ImagePath"
              );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE IF EXISTS "NewsEventImages";
            """);
    }
}

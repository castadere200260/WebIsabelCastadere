using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IsabelCastadere.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("202612260001_InitialCms")]
public sealed class InitialCms : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE IF NOT EXISTS "Collections" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Name" character varying(160) NOT NULL,
                "Slug" character varying(180) NOT NULL,
                "Description" character varying(2000),
                "CoverImagePath" character varying(500),
                "IsPublished" boolean NOT NULL,
                "SortOrder" integer NOT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Collections_Slug" ON "Collections" ("Slug");

            CREATE TABLE IF NOT EXISTS "Photographies" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Title" character varying(180) NOT NULL,
                "Slug" character varying(200) NOT NULL,
                "ImagePath" character varying(500) NOT NULL,
                "AltText" character varying(300),
                "Description" character varying(2000),
                "IsPublished" boolean NOT NULL,
                "SortOrder" integer NOT NULL,
                "CollectionId" uuid,
                "CreatedAt" timestamp with time zone NOT NULL,
                CONSTRAINT "FK_Photographies_Collections_CollectionId"
                    FOREIGN KEY ("CollectionId") REFERENCES "Collections" ("Id") ON DELETE SET NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Photographies_Slug" ON "Photographies" ("Slug");
            CREATE INDEX IF NOT EXISTS "IX_Photographies_CollectionId" ON "Photographies" ("CollectionId");

            CREATE TABLE IF NOT EXISTS "ContactMessages" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Name" character varying(120) NOT NULL,
                "Email" character varying(254) NOT NULL,
                "Subject" character varying(180) NOT NULL,
                "Message" character varying(5000) NOT NULL,
                "ReceivedAt" timestamp with time zone NOT NULL,
                "IsRead" boolean NOT NULL
            );

            CREATE TABLE IF NOT EXISTS "ContentBlocks" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "PageKey" character varying(80) NOT NULL,
                "SectionKey" character varying(100) NOT NULL,
                "Title" character varying(240) NOT NULL,
                "Body" text,
                "ImagePath" character varying(500),
                "IsPublished" boolean NOT NULL,
                "SortOrder" integer NOT NULL,
                "UpdatedAt" timestamp with time zone NOT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_ContentBlocks_PageKey_SectionKey"
                ON "ContentBlocks" ("PageKey", "SectionKey");

            CREATE TABLE IF NOT EXISTS "ArtistProfiles" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "DisplayName" character varying(160) NOT NULL,
                "Tagline" character varying(300),
                "Biography" text,
                "PortraitPath" character varying(500),
                "ContactEmail" character varying(254),
                "ContactPhone" character varying(50),
                "Location" character varying(160),
                "InstagramUrl" character varying(500),
                "FacebookUrl" character varying(500),
                "WebsiteUrl" character varying(500),
                "UpdatedAt" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS "NavigationItems" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Label" character varying(100) NOT NULL,
                "Url" character varying(500) NOT NULL,
                "SortOrder" integer NOT NULL,
                "IsVisible" boolean NOT NULL,
                "OpensInNewTab" boolean NOT NULL
            );

            CREATE TABLE IF NOT EXISTS "SiteSettings" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "Key" character varying(120) NOT NULL,
                "Value" text NOT NULL,
                "Description" character varying(300)
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_SiteSettings_Key" ON "SiteSettings" ("Key");

            CREATE TABLE IF NOT EXISTS "MediaAssets" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "FileName" character varying(260) NOT NULL,
                "RelativePath" character varying(500) NOT NULL,
                "ContentType" character varying(120) NOT NULL,
                "SizeBytes" bigint NOT NULL,
                "AltText" character varying(300),
                "UploadedAt" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS "AspNetRoles" (
                "Id" character varying(256) NOT NULL PRIMARY KEY,
                "Name" character varying(256),
                "NormalizedName" character varying(256),
                "ConcurrencyStamp" text
            );

            CREATE TABLE IF NOT EXISTS "AspNetUsers" (
                "Id" character varying(256) NOT NULL PRIMARY KEY,
                "UserName" character varying(256),
                "NormalizedUserName" character varying(256),
                "Email" character varying(256),
                "NormalizedEmail" character varying(256),
                "EmailConfirmed" boolean NOT NULL,
                "PasswordHash" text,
                "SecurityStamp" text,
                "ConcurrencyStamp" text,
                "PhoneNumber" text,
                "PhoneNumberConfirmed" boolean NOT NULL,
                "TwoFactorEnabled" boolean NOT NULL,
                "LockoutEnd" timestamp with time zone,
                "LockoutEnabled" boolean NOT NULL,
                "AccessFailedCount" integer NOT NULL,
                "DisplayName" character varying(160) NOT NULL,
                "IsActive" boolean NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS "AspNetRoleClaims" (
                "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                "RoleId" character varying(256) NOT NULL,
                "ClaimType" text,
                "ClaimValue" text,
                CONSTRAINT "FK_AspNetRoleClaims_AspNetRoles_RoleId"
                    FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "AspNetUserClaims" (
                "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                "UserId" character varying(256) NOT NULL,
                "ClaimType" text,
                "ClaimValue" text,
                CONSTRAINT "FK_AspNetUserClaims_AspNetUsers_UserId"
                    FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "AspNetUserLogins" (
                "LoginProvider" character varying(128) NOT NULL,
                "ProviderKey" character varying(128) NOT NULL,
                "ProviderDisplayName" text,
                "UserId" character varying(256) NOT NULL,
                PRIMARY KEY ("LoginProvider", "ProviderKey"),
                CONSTRAINT "FK_AspNetUserLogins_AspNetUsers_UserId"
                    FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "AspNetUserRoles" (
                "UserId" character varying(256) NOT NULL,
                "RoleId" character varying(256) NOT NULL,
                PRIMARY KEY ("UserId", "RoleId"),
                CONSTRAINT "FK_AspNetUserRoles_AspNetUsers_UserId"
                    FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_AspNetUserRoles_AspNetRoles_RoleId"
                    FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "AspNetUserTokens" (
                "UserId" character varying(256) NOT NULL,
                "LoginProvider" character varying(128) NOT NULL,
                "Name" character varying(128) NOT NULL,
                "Value" text,
                PRIMARY KEY ("UserId", "LoginProvider", "Name"),
                CONSTRAINT "FK_AspNetUserTokens_AspNetUsers_UserId"
                    FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "RoleNameIndex" ON "AspNetRoles" ("NormalizedName");
            CREATE INDEX IF NOT EXISTS "IX_AspNetRoleClaims_RoleId" ON "AspNetRoleClaims" ("RoleId");
            CREATE INDEX IF NOT EXISTS "IX_AspNetUserClaims_UserId" ON "AspNetUserClaims" ("UserId");
            CREATE INDEX IF NOT EXISTS "IX_AspNetUserLogins_UserId" ON "AspNetUserLogins" ("UserId");
            CREATE INDEX IF NOT EXISTS "IX_AspNetUserRoles_RoleId" ON "AspNetUserRoles" ("RoleId");
            CREATE INDEX IF NOT EXISTS "EmailIndex" ON "AspNetUsers" ("NormalizedEmail");
            CREATE UNIQUE INDEX IF NOT EXISTS "UserNameIndex" ON "AspNetUsers" ("NormalizedUserName");
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE IF EXISTS "AspNetUserTokens";
            DROP TABLE IF EXISTS "AspNetUserRoles";
            DROP TABLE IF EXISTS "AspNetUserLogins";
            DROP TABLE IF EXISTS "AspNetUserClaims";
            DROP TABLE IF EXISTS "AspNetRoleClaims";
            DROP TABLE IF EXISTS "AspNetUsers";
            DROP TABLE IF EXISTS "AspNetRoles";
            DROP TABLE IF EXISTS "MediaAssets";
            DROP TABLE IF EXISTS "SiteSettings";
            DROP TABLE IF EXISTS "NavigationItems";
            DROP TABLE IF EXISTS "ArtistProfiles";
            DROP TABLE IF EXISTS "ContentBlocks";
            DROP TABLE IF EXISTS "ContactMessages";
            DROP TABLE IF EXISTS "Photographies";
            DROP TABLE IF EXISTS "Collections";
            """);
    }
}
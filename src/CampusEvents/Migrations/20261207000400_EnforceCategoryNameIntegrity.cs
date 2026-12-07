using CampusEvents.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CampusEvents.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261207000400_EnforceCategoryNameIntegrity")]
public sealed class EnforceCategoryNameIntegrity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE [Categories] ALTER COLUMN [Name] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL;
            CREATE UNIQUE INDEX [IX_Categories_Name] ON [Categories]([Name]);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP INDEX [IX_Categories_Name] ON [Categories];
            ALTER TABLE [Categories] ALTER COLUMN [Name] nvarchar(max) COLLATE DATABASE_DEFAULT NOT NULL;
            """);
    }
}

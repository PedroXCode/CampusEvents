using CampusEvents.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CampusEvents.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261207000100_InitialCemsCatalog")]
public sealed class InitialCemsCatalog : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE [AspNetUsers] (
                [Id] nvarchar(450) NOT NULL CONSTRAINT [PK_AspNetUsers] PRIMARY KEY,
                [DisplayName] nvarchar(max) NOT NULL
            );
            CREATE TABLE [Categories] (
                [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Categories] PRIMARY KEY,
                [Name] nvarchar(max) NOT NULL
            );
            CREATE TABLE [Events] (
                [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Events] PRIMARY KEY,
                [Title] nvarchar(max) NOT NULL, [Description] nvarchar(max) NOT NULL, [Location] nvarchar(max) NOT NULL,
                [StartDateTime] datetime2 NOT NULL, [EndDateTime] datetime2 NOT NULL, [Capacity] int NOT NULL,
                [Status] int NOT NULL, [CreatedAt] datetime2 NOT NULL, [CategoryId] int NOT NULL, [OrganizerId] nvarchar(450) NOT NULL,
                CONSTRAINT [FK_Events_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories]([Id]),
                CONSTRAINT [FK_Events_AspNetUsers_OrganizerId] FOREIGN KEY ([OrganizerId]) REFERENCES [AspNetUsers]([Id]),
                CONSTRAINT [CK_Events_StartBeforeEnd] CHECK ([StartDateTime] < [EndDateTime]),
                CONSTRAINT [CK_Events_CapacityPositive] CHECK ([Capacity] > 0)
            );
            CREATE INDEX [IX_Events_CategoryId] ON [Events]([CategoryId]);
            CREATE INDEX [IX_Events_OrganizerId] ON [Events]([OrganizerId]);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE [Events];
            DROP TABLE [Categories];
            DROP TABLE [AspNetUsers];
            """);
    }
}

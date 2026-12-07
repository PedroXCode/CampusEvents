using CampusEvents.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CampusEvents.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261207000300_AddParticipantRegistrations")]
public sealed class AddParticipantRegistrations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE [Registrations] (
                [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Registrations] PRIMARY KEY,
                [UserId] nvarchar(450) NOT NULL, [EventId] int NOT NULL, [CreatedAt] datetime2 NOT NULL,
                CONSTRAINT [FK_Registrations_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]),
                CONSTRAINT [FK_Registrations_Events_EventId] FOREIGN KEY ([EventId]) REFERENCES [Events]([Id])
            );
            CREATE INDEX [IX_Registrations_EventId] ON [Registrations]([EventId]);
            CREATE UNIQUE INDEX [IX_Registrations_UserId_EventId] ON [Registrations]([UserId],[EventId]);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE [Registrations];
            """);
    }
}

using CampusEvents.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CampusEvents.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261207000200_AddIdentityAuthentication")]
public sealed class AddIdentityAuthentication : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE [AspNetUsers] ADD
                [UserName] nvarchar(256) NULL, [NormalizedUserName] nvarchar(256) NULL,
                [Email] nvarchar(256) NULL, [NormalizedEmail] nvarchar(256) NULL,
                [EmailConfirmed] bit NOT NULL CONSTRAINT [DF_AspNetUsers_EmailConfirmed] DEFAULT (0),
                [PasswordHash] nvarchar(max) NULL, [SecurityStamp] nvarchar(max) NULL,
                [ConcurrencyStamp] nvarchar(max) NULL, [PhoneNumber] nvarchar(max) NULL,
                [PhoneNumberConfirmed] bit NOT NULL CONSTRAINT [DF_AspNetUsers_PhoneNumberConfirmed] DEFAULT (0),
                [TwoFactorEnabled] bit NOT NULL CONSTRAINT [DF_AspNetUsers_TwoFactorEnabled] DEFAULT (0),
                [LockoutEnd] datetimeoffset NULL,
                [LockoutEnabled] bit NOT NULL CONSTRAINT [DF_AspNetUsers_LockoutEnabled] DEFAULT (0),
                [AccessFailedCount] int NOT NULL CONSTRAINT [DF_AspNetUsers_AccessFailedCount] DEFAULT (0);
            """);
        migrationBuilder.Sql("""
            CREATE INDEX [EmailIndex] ON [AspNetUsers]([NormalizedEmail]);
            CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers]([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
            CREATE TABLE [AspNetRoles] (
                [Id] nvarchar(450) NOT NULL CONSTRAINT [PK_AspNetRoles] PRIMARY KEY,
                [Name] nvarchar(256) NULL, [NormalizedName] nvarchar(256) NULL, [ConcurrencyStamp] nvarchar(max) NULL
            );
            CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles]([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
            CREATE TABLE [AspNetUserClaims] (
                [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY,
                [UserId] nvarchar(450) NOT NULL, [ClaimType] nvarchar(max) NULL, [ClaimValue] nvarchar(max) NULL,
                CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
            );
            CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims]([UserId]);
            CREATE TABLE [AspNetRoleClaims] (
                [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY,
                [RoleId] nvarchar(450) NOT NULL, [ClaimType] nvarchar(max) NULL, [ClaimValue] nvarchar(max) NULL,
                CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE
            );
            CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims]([RoleId]);
            CREATE TABLE [AspNetUserRoles] (
                [UserId] nvarchar(450) NOT NULL, [RoleId] nvarchar(450) NOT NULL,
                CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId],[RoleId]),
                CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE,
                CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE
            );
            CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles]([RoleId]);
            CREATE TABLE [AspNetUserLogins] (
                [LoginProvider] nvarchar(128) NOT NULL, [ProviderKey] nvarchar(128) NOT NULL,
                [ProviderDisplayName] nvarchar(max) NULL, [UserId] nvarchar(450) NOT NULL,
                CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider],[ProviderKey]),
                CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
            );
            CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins]([UserId]);
            CREATE TABLE [AspNetUserTokens] (
                [UserId] nvarchar(450) NOT NULL, [LoginProvider] nvarchar(128) NOT NULL, [Name] nvarchar(128) NOT NULL, [Value] nvarchar(max) NULL,
                CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId],[LoginProvider],[Name]),
                CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE [AspNetRoleClaims];
            DROP TABLE [AspNetUserClaims];
            DROP TABLE [AspNetUserLogins];
            DROP TABLE [AspNetUserRoles];
            DROP TABLE [AspNetUserTokens];
            DROP TABLE [AspNetRoles];
            DROP INDEX [EmailIndex] ON [AspNetUsers];
            DROP INDEX [UserNameIndex] ON [AspNetUsers];
            ALTER TABLE [AspNetUsers] DROP CONSTRAINT [DF_AspNetUsers_EmailConfirmed], [DF_AspNetUsers_PhoneNumberConfirmed], [DF_AspNetUsers_TwoFactorEnabled], [DF_AspNetUsers_LockoutEnabled], [DF_AspNetUsers_AccessFailedCount];
            ALTER TABLE [AspNetUsers] DROP COLUMN [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount];
            """);
    }
}

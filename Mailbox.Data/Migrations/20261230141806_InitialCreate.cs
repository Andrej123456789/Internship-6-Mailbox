using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mailbox.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Password = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Folders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Folders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Folders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SenderId = table.Column<int>(type: "integer", nullable: false),
                    ReplyToMailId = table.Column<int>(type: "integer", nullable: true),
                    Subject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    SentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mails_Mails_ReplyToMailId",
                        column: x => x.ReplyToMailId,
                        principalTable: "Mails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Mails_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MailboxEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MailId = table.Column<int>(type: "integer", nullable: false),
                    FolderId = table.Column<int>(type: "integer", nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    IsStarred = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MailboxEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MailboxEntries_Folders_FolderId",
                        column: x => x.FolderId,
                        principalTable: "Folders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MailboxEntries_Mails_MailId",
                        column: x => x.MailId,
                        principalTable: "Mails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MailRecipients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MailId = table.Column<int>(type: "integer", nullable: false),
                    RecipientId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MailRecipients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MailRecipients_Mails_MailId",
                        column: x => x.MailId,
                        principalTable: "Mails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MailRecipients_Users_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "Password", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "admin@mailbox.com", "Luka Marić", "admin123", "Admin", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "ana@mailbox.com", "Ana Horvat", "ana12345", "User", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "ivan@mailbox.com", "Ivan Kovač", "ivan1234", "User", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "marija@mailbox.com", "Marija Babić", "marija123", "User", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "petar@mailbox.com", "Petar Novak", "petar123", "User", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Folders",
                columns: new[] { "Id", "CreatedAt", "Name", "Type", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Inbox", "Inbox", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Poslano", "Sent", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Označene", "Starred", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Smeće", "Trash", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Inbox", "Inbox", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Poslano", "Sent", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Označene", "Starred", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Smeće", "Trash", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 9, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Inbox", "Inbox", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Poslano", "Sent", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 11, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Označene", "Starred", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 12, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Smeće", "Trash", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 13, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Inbox", "Inbox", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 14, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Poslano", "Sent", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 15, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Označene", "Starred", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 16, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Smeće", "Trash", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 17, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Inbox", "Inbox", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 18, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Poslano", "Sent", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 19, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Označene", "Starred", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 20, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Smeće", "Trash", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 21, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Faks", "Custom", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 22, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Faks", "Custom", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 23, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Privatno", "Custom", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4 }
                });

            migrationBuilder.InsertData(
                table: "Mails",
                columns: new[] { "Id", "Body", "CreatedAt", "ReplyToMailId", "SenderId", "SentAt", "Subject", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Pozdrav svima,\nvaši računi su spremni za korištenje.\nZa sva pitanja slobodno mi se javite.", new DateTime(2026, 12, 2, 9, 0, 0, 0, DateTimeKind.Utc), null, 1, new DateTime(2026, 12, 2, 9, 0, 0, 0, DateTimeKind.Utc), "Dobrodošli u Mailbox", new DateTime(2026, 12, 2, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Bok Ivane,\njesi li za to da zajedno radimo projekt iz baza podataka?", new DateTime(2026, 12, 5, 10, 15, 0, 0, DateTimeKind.Utc), null, 2, new DateTime(2026, 12, 5, 10, 15, 0, 0, DateTimeKind.Utc), "Projekt iz baza podataka", new DateTime(2026, 12, 5, 10, 15, 0, 0, DateTimeKind.Utc) },
                    { 7, "Bok ekipa,\nu petak u 20 sati idemo na pizzu.\nJavite dolazite li.", new DateTime(2026, 12, 10, 18, 20, 0, 0, DateTimeKind.Utc), null, 4, new DateTime(2026, 12, 10, 18, 20, 0, 0, DateTimeKind.Utc), "Druženje u petak", new DateTime(2026, 12, 10, 18, 20, 0, 0, DateTimeKind.Utc) },
                    { 9, "Pogledaj ovu nagradnu igru, možda ti se posreći.", new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Utc), null, 5, new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Utc), "Nagradna igra", new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, "Bok,\nna zadnjem predavanju radili smo migracije i seed podataka.\nJavite ako vam trebaju moje bilješke.", new DateTime(2026, 12, 15, 16, 10, 0, 0, DateTimeKind.Utc), null, 3, new DateTime(2026, 12, 15, 16, 10, 0, 0, DateTimeKind.Utc), "Bilješke s predavanja", new DateTime(2026, 12, 15, 16, 10, 0, 0, DateTimeKind.Utc) },
                    { 11, "Pozdrav,\njučer se nisam mogla prijaviti u aplikaciju.\nMožete li provjeriti moj račun?", new DateTime(2026, 12, 17, 7, 55, 0, 0, DateTimeKind.Utc), null, 4, new DateTime(2026, 12, 17, 7, 55, 0, 0, DateTimeKind.Utc), "Problem s prijavom", new DateTime(2026, 12, 17, 7, 55, 0, 0, DateTimeKind.Utc) },
                    { 13, "Draga Marija,\nsretan ti rođendan! Vidimo se na proslavi.", new DateTime(2026, 12, 20, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, new DateTime(2026, 12, 20, 8, 0, 0, 0, DateTimeKind.Utc), "Sretan rođendan!", new DateTime(2026, 12, 20, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, "Pozdrav,\nbilo bi korisno kada bi se mailovi mogli pretraživati po naslovu.", new DateTime(2026, 12, 22, 13, 25, 0, 0, DateTimeKind.Utc), null, 3, new DateTime(2026, 12, 22, 13, 25, 0, 0, DateTimeKind.Utc), "Prijedlog za aplikaciju", new DateTime(2026, 12, 22, 13, 25, 0, 0, DateTimeKind.Utc) },
                    { 15, "Prodajem gotovo nov bicikl, javite se ako ste zainteresirani.", new DateTime(2026, 12, 23, 15, 50, 0, 0, DateTimeKind.Utc), null, 5, new DateTime(2026, 12, 23, 15, 50, 0, 0, DateTimeKind.Utc), "Prodajem bicikl", new DateTime(2026, 12, 23, 15, 50, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "MailRecipients",
                columns: new[] { "Id", "CreatedAt", "MailId", "RecipientId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 7, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 7, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 7, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 9, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 10, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 10, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 11, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 13, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 14, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 15, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "MailboxEntries",
                columns: new[] { "Id", "CreatedAt", "FolderId", "IsRead", "IsStarred", "MailId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2, true, false, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5, true, false, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 9, true, false, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 13, true, true, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 17, false, false, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 6, true, false, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 22, true, true, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 14, true, false, 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5, false, false, 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 12, true, false, 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 17, true, true, 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 22, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 20, true, false, 9, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 23, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 8, false, false, 9, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 24, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 10, true, false, 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 25, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 16, true, false, 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 26, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 17, false, false, 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 27, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 14, true, false, 11, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 28, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, true, true, 11, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 31, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 6, true, false, 13, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 32, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 23, true, false, 13, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 33, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 10, true, false, 14, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 34, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, false, false, 14, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 35, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 18, true, false, 15, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 36, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4, true, false, 15, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Mails",
                columns: new[] { "Id", "Body", "CreatedAt", "ReplyToMailId", "SenderId", "SentAt", "Subject", "UpdatedAt" },
                values: new object[,]
                {
                    { 3, "Bok Ana,\nmože! Imaš li već ideju za temu?", new DateTime(2026, 12, 5, 11, 2, 0, 0, DateTimeKind.Utc), 2, 3, new DateTime(2026, 12, 5, 11, 2, 0, 0, DateTimeKind.Utc), "Re: Projekt iz baza podataka", new DateTime(2026, 12, 5, 11, 2, 0, 0, DateTimeKind.Utc) },
                    { 8, "Dolazim! Mogu povesti još dvoje ljudi autom.", new DateTime(2026, 12, 10, 19, 45, 0, 0, DateTimeKind.Utc), 7, 5, new DateTime(2026, 12, 10, 19, 45, 0, 0, DateTimeKind.Utc), "Re: Druženje u petak", new DateTime(2026, 12, 10, 19, 45, 0, 0, DateTimeKind.Utc) },
                    { 12, "Pozdrav Marija,\nračun je u redu. Pokušajte ponovno i javite ako se problem ponovi.", new DateTime(2026, 12, 17, 9, 30, 0, 0, DateTimeKind.Utc), 11, 1, new DateTime(2026, 12, 17, 9, 30, 0, 0, DateTimeKind.Utc), "Re: Problem s prijavom", new DateTime(2026, 12, 17, 9, 30, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "MailRecipients",
                columns: new[] { "Id", "CreatedAt", "MailId", "RecipientId", "UpdatedAt" },
                values: new object[,]
                {
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 8, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 12, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "MailboxEntries",
                columns: new[] { "Id", "CreatedAt", "FolderId", "IsRead", "IsStarred", "MailId", "UpdatedAt" },
                values: new object[,]
                {
                    { 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 10, true, false, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 21, true, false, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 18, true, false, 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 13, false, false, 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 29, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2, true, false, 12, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 30, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 13, false, false, 12, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Mails",
                columns: new[] { "Id", "Body", "CreatedAt", "ReplyToMailId", "SenderId", "SentAt", "Subject", "UpdatedAt" },
                values: new object[] { 4, "Razmišljala sam o sustavu za knjižnicu.\nJa bih napravila ER dijagram, a ti upite.", new DateTime(2026, 12, 5, 12, 40, 0, 0, DateTimeKind.Utc), 3, 2, new DateTime(2026, 12, 5, 12, 40, 0, 0, DateTimeKind.Utc), "Re: Projekt iz baza podataka", new DateTime(2026, 12, 5, 12, 40, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "MailRecipients",
                columns: new[] { "Id", "CreatedAt", "MailId", "RecipientId", "UpdatedAt" },
                values: new object[] { 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 4, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "MailboxEntries",
                columns: new[] { "Id", "CreatedAt", "FolderId", "IsRead", "IsStarred", "MailId", "UpdatedAt" },
                values: new object[,]
                {
                    { 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 6, true, true, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 22, true, false, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Mails",
                columns: new[] { "Id", "Body", "CreatedAt", "ReplyToMailId", "SenderId", "SentAt", "Subject", "UpdatedAt" },
                values: new object[] { 5, "Odlično, slažem se.\nMožemo li se naći u utorak u 17 sati u knjižnici?", new DateTime(2026, 12, 6, 8, 30, 0, 0, DateTimeKind.Utc), 4, 3, new DateTime(2026, 12, 6, 8, 30, 0, 0, DateTimeKind.Utc), "Re: Projekt iz baza podataka", new DateTime(2026, 12, 6, 8, 30, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "MailRecipients",
                columns: new[] { "Id", "CreatedAt", "MailId", "RecipientId", "UpdatedAt" },
                values: new object[] { 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "MailboxEntries",
                columns: new[] { "Id", "CreatedAt", "FolderId", "IsRead", "IsStarred", "MailId", "UpdatedAt" },
                values: new object[,]
                {
                    { 12, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 10, true, false, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5, true, true, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Mails",
                columns: new[] { "Id", "Body", "CreatedAt", "ReplyToMailId", "SenderId", "SentAt", "Subject", "UpdatedAt" },
                values: new object[] { 6, "Utorak mi odgovara, vidimo se!", new DateTime(2026, 12, 6, 9, 5, 0, 0, DateTimeKind.Utc), 5, 2, new DateTime(2026, 12, 6, 9, 5, 0, 0, DateTimeKind.Utc), "Re: Projekt iz baza podataka", new DateTime(2026, 12, 6, 9, 5, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "MailRecipients",
                columns: new[] { "Id", "CreatedAt", "MailId", "RecipientId", "UpdatedAt" },
                values: new object[] { 9, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 6, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "MailboxEntries",
                columns: new[] { "Id", "CreatedAt", "FolderId", "IsRead", "IsStarred", "MailId", "UpdatedAt" },
                values: new object[,]
                {
                    { 14, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 6, true, false, 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 9, false, false, 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Folders_UserId_Name",
                table: "Folders",
                columns: new[] { "UserId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Folders_UserId_Type",
                table: "Folders",
                columns: new[] { "UserId", "Type" },
                unique: true,
                filter: "\"Type\" <> 'Custom'");

            migrationBuilder.CreateIndex(
                name: "IX_MailboxEntries_FolderId",
                table: "MailboxEntries",
                column: "FolderId");

            migrationBuilder.CreateIndex(
                name: "IX_MailboxEntries_MailId",
                table: "MailboxEntries",
                column: "MailId");

            migrationBuilder.CreateIndex(
                name: "IX_MailRecipients_MailId_RecipientId",
                table: "MailRecipients",
                columns: new[] { "MailId", "RecipientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MailRecipients_RecipientId",
                table: "MailRecipients",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_Mails_ReplyToMailId",
                table: "Mails",
                column: "ReplyToMailId");

            migrationBuilder.CreateIndex(
                name: "IX_Mails_SenderId",
                table: "Mails",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MailboxEntries");

            migrationBuilder.DropTable(
                name: "MailRecipients");

            migrationBuilder.DropTable(
                name: "Folders");

            migrationBuilder.DropTable(
                name: "Mails");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

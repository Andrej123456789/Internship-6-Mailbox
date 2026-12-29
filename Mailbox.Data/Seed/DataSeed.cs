using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Mailbox.Data.Entities;
using Mailbox.Data.Enums;

namespace Mailbox.Data.Seed
{
    public static class DataSeed
    {
        private static readonly DateTime SeedDate = new(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);

        private const int AdminId = 1;
        private const int AnaId = 2;
        private const int IvanId = 3;
        private const int MarijaId = 4;
        private const int PetarId = 5;

        private const int AdminInboxId = 1;
        private const int AdminSentId = 2;
        private const int AdminStarredId = 3;
        private const int AdminTrashId = 4;

        private const int AnaInboxId = 5;
        private const int AnaSentId = 6;
        private const int AnaStarredId = 7;
        private const int AnaTrashId = 8;

        private const int IvanInboxId = 9;
        private const int IvanSentId = 10;
        private const int IvanStarredId = 11;
        private const int IvanTrashId = 12;

        private const int MarijaInboxId = 13;
        private const int MarijaSentId = 14;
        private const int MarijaStarredId = 15;
        private const int MarijaTrashId = 16;

        private const int PetarInboxId = 17;
        private const int PetarSentId = 18;
        private const int PetarStarredId = 19;
        private const int PetarTrashId = 20;

        private const int AnaCollegeId = 21;
        private const int IvanCollegeId = 22;
        private const int MarijaPrivateId = 23;

        private const int WelcomeMailId = 1;
        private const int ProjectMailId = 2;
        private const int ProjectReply1Id = 3;
        private const int ProjectReply2Id = 4;
        private const int ProjectReply3Id = 5;
        private const int ProjectReply4Id = 6;
        private const int GatheringMailId = 7;
        private const int GatheringReplyId = 8;
        private const int PrizeMailId = 9;
        private const int NotesMailId = 10;
        private const int LoginProblemMailId = 11;
        private const int LoginProblemReplyId = 12;
        private const int BirthdayMailId = 13;
        private const int SuggestionMailId = 14;
        private const int AdMailId = 15;

        public static void Seed(this ModelBuilder modelBuilder)
        {
            SeedUsers(modelBuilder);
            SeedFolders(modelBuilder);
            SeedMails(modelBuilder);
            SeedMailRecipients(modelBuilder);
            SeedMailboxEntries(modelBuilder);
        }

        private static void SeedUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                CreateUser(AdminId, "Luka Marić", "admin@mailbox.com", "admin123", UserRole.Admin),
                CreateUser(AnaId, "Ana Horvat", "ana@mailbox.com", "ana12345", UserRole.User),
                CreateUser(IvanId, "Ivan Kovač", "ivan@mailbox.com", "ivan1234", UserRole.User),
                CreateUser(MarijaId, "Marija Babić", "marija@mailbox.com", "marija123", UserRole.User),
                CreateUser(PetarId, "Petar Novak", "petar@mailbox.com", "petar123", UserRole.User));
        }

        private static void SeedFolders(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Folder>().HasData(
                CreateFolder(AdminInboxId, AdminId, "Inbox", FolderType.Inbox),
                CreateFolder(AdminSentId, AdminId, "Poslano", FolderType.Sent),
                CreateFolder(AdminStarredId, AdminId, "Označene", FolderType.Starred),
                CreateFolder(AdminTrashId, AdminId, "Smeće", FolderType.Trash),

                CreateFolder(AnaInboxId, AnaId, "Inbox", FolderType.Inbox),
                CreateFolder(AnaSentId, AnaId, "Poslano", FolderType.Sent),
                CreateFolder(AnaStarredId, AnaId, "Označene", FolderType.Starred),
                CreateFolder(AnaTrashId, AnaId, "Smeće", FolderType.Trash),

                CreateFolder(IvanInboxId, IvanId, "Inbox", FolderType.Inbox),
                CreateFolder(IvanSentId, IvanId, "Poslano", FolderType.Sent),
                CreateFolder(IvanStarredId, IvanId, "Označene", FolderType.Starred),
                CreateFolder(IvanTrashId, IvanId, "Smeće", FolderType.Trash),

                CreateFolder(MarijaInboxId, MarijaId, "Inbox", FolderType.Inbox),
                CreateFolder(MarijaSentId, MarijaId, "Poslano", FolderType.Sent),
                CreateFolder(MarijaStarredId, MarijaId, "Označene", FolderType.Starred),
                CreateFolder(MarijaTrashId, MarijaId, "Smeće", FolderType.Trash),

                CreateFolder(PetarInboxId, PetarId, "Inbox", FolderType.Inbox),
                CreateFolder(PetarSentId, PetarId, "Poslano", FolderType.Sent),
                CreateFolder(PetarStarredId, PetarId, "Označene", FolderType.Starred),
                CreateFolder(PetarTrashId, PetarId, "Smeće", FolderType.Trash),

                CreateFolder(AnaCollegeId, AnaId, "Faks", FolderType.Custom),
                CreateFolder(IvanCollegeId, IvanId, "Faks", FolderType.Custom),
                CreateFolder(MarijaPrivateId, MarijaId, "Privatno", FolderType.Custom));
        }

        private static void SeedMails(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mail>().HasData(
                CreateMail(WelcomeMailId, AdminId, null, SentOn(2, 9, 0),
                    "Dobrodošli u Mailbox",
                    "Pozdrav svima,\nvaši računi su spremni za korištenje.\nZa sva pitanja slobodno mi se javite."),

                CreateMail(ProjectMailId, AnaId, null, SentOn(5, 10, 15),
                    "Projekt iz baza podataka",
                    "Bok Ivane,\njesi li za to da zajedno radimo projekt iz baza podataka?"),
                CreateMail(ProjectReply1Id, IvanId, ProjectMailId, SentOn(5, 11, 2),
                    "Re: Projekt iz baza podataka",
                    "Bok Ana,\nmože! Imaš li već ideju za temu?"),
                CreateMail(ProjectReply2Id, AnaId, ProjectReply1Id, SentOn(5, 12, 40),
                    "Re: Projekt iz baza podataka",
                    "Razmišljala sam o sustavu za knjižnicu.\nJa bih napravila ER dijagram, a ti upite."),
                CreateMail(ProjectReply3Id, IvanId, ProjectReply2Id, SentOn(6, 8, 30),
                    "Re: Projekt iz baza podataka",
                    "Odlično, slažem se.\nMožemo li se naći u utorak u 17 sati u knjižnici?"),
                CreateMail(ProjectReply4Id, AnaId, ProjectReply3Id, SentOn(6, 9, 5),
                    "Re: Projekt iz baza podataka",
                    "Utorak mi odgovara, vidimo se!"),

                CreateMail(GatheringMailId, MarijaId, null, SentOn(10, 18, 20),
                    "Druženje u petak",
                    "Bok ekipa,\nu petak u 20 sati idemo na pizzu.\nJavite dolazite li."),
                CreateMail(GatheringReplyId, PetarId, GatheringMailId, SentOn(10, 19, 45),
                    "Re: Druženje u petak",
                    "Dolazim! Mogu povesti još dvoje ljudi autom."),

                CreateMail(PrizeMailId, PetarId, null, SentOn(12, 14, 0),
                    "Nagradna igra",
                    "Pogledaj ovu nagradnu igru, možda ti se posreći."),

                CreateMail(NotesMailId, IvanId, null, SentOn(15, 16, 10),
                    "Bilješke s predavanja",
                    "Bok,\nna zadnjem predavanju radili smo migracije i seed podataka.\nJavite ako vam trebaju moje bilješke."),

                CreateMail(LoginProblemMailId, MarijaId, null, SentOn(17, 7, 55),
                    "Problem s prijavom",
                    "Pozdrav,\njučer se nisam mogla prijaviti u aplikaciju.\nMožete li provjeriti moj račun?"),
                CreateMail(LoginProblemReplyId, AdminId, LoginProblemMailId, SentOn(17, 9, 30),
                    "Re: Problem s prijavom",
                    "Pozdrav Marija,\nračun je u redu. Pokušajte ponovno i javite ako se problem ponovi."),

                CreateMail(BirthdayMailId, AnaId, null, SentOn(20, 8, 0),
                    "Sretan rođendan!",
                    "Draga Marija,\nsretan ti rođendan! Vidimo se na proslavi."),

                CreateMail(SuggestionMailId, IvanId, null, SentOn(22, 13, 25),
                    "Prijedlog za aplikaciju",
                    "Pozdrav,\nbilo bi korisno kada bi se mailovi mogli pretraživati po naslovu."),

                CreateMail(AdMailId, PetarId, null, SentOn(23, 15, 50),
                    "Prodajem bicikl",
                    "Prodajem gotovo nov bicikl, javite se ako ste zainteresirani."));
        }

        private static void SeedMailRecipients(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MailRecipient>().HasData(
                CreateRecipient(1, WelcomeMailId, AnaId),
                CreateRecipient(2, WelcomeMailId, IvanId),
                CreateRecipient(3, WelcomeMailId, MarijaId),
                CreateRecipient(4, WelcomeMailId, PetarId),

                CreateRecipient(5, ProjectMailId, IvanId),
                CreateRecipient(6, ProjectReply1Id, AnaId),
                CreateRecipient(7, ProjectReply2Id, IvanId),
                CreateRecipient(8, ProjectReply3Id, AnaId),
                CreateRecipient(9, ProjectReply4Id, IvanId),

                CreateRecipient(10, GatheringMailId, AnaId),
                CreateRecipient(11, GatheringMailId, IvanId),
                CreateRecipient(12, GatheringMailId, PetarId),
                CreateRecipient(13, GatheringReplyId, MarijaId),

                CreateRecipient(14, PrizeMailId, AnaId),

                CreateRecipient(15, NotesMailId, MarijaId),
                CreateRecipient(16, NotesMailId, PetarId),

                CreateRecipient(17, LoginProblemMailId, AdminId),
                CreateRecipient(18, LoginProblemReplyId, MarijaId),

                CreateRecipient(19, BirthdayMailId, MarijaId),
                CreateRecipient(20, SuggestionMailId, AdminId),
                CreateRecipient(21, AdMailId, AdminId));
        }

        private static void SeedMailboxEntries(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MailboxEntry>().HasData(
                CreateEntry(1, WelcomeMailId, AdminSentId, isRead: true),
                CreateEntry(2, WelcomeMailId, AnaInboxId, isRead: true),
                CreateEntry(3, WelcomeMailId, IvanInboxId, isRead: true),
                CreateEntry(4, WelcomeMailId, MarijaInboxId, isRead: true, isStarred: true),
                CreateEntry(5, WelcomeMailId, PetarInboxId, isRead: false),

                CreateEntry(6, ProjectMailId, AnaSentId, isRead: true),
                CreateEntry(7, ProjectMailId, IvanCollegeId, isRead: true, isStarred: true),
                CreateEntry(8, ProjectReply1Id, IvanSentId, isRead: true),
                CreateEntry(9, ProjectReply1Id, AnaCollegeId, isRead: true),
                CreateEntry(10, ProjectReply2Id, AnaSentId, isRead: true, isStarred: true),
                CreateEntry(11, ProjectReply2Id, IvanCollegeId, isRead: true),
                CreateEntry(12, ProjectReply3Id, IvanSentId, isRead: true),
                CreateEntry(13, ProjectReply3Id, AnaInboxId, isRead: true, isStarred: true),
                CreateEntry(14, ProjectReply4Id, AnaSentId, isRead: true),
                CreateEntry(15, ProjectReply4Id, IvanInboxId, isRead: false),

                CreateEntry(16, GatheringMailId, MarijaSentId, isRead: true),
                CreateEntry(17, GatheringMailId, AnaInboxId, isRead: false),
                CreateEntry(18, GatheringMailId, IvanTrashId, isRead: true),
                CreateEntry(19, GatheringMailId, PetarInboxId, isRead: true, isStarred: true),
                CreateEntry(20, GatheringReplyId, PetarSentId, isRead: true),
                CreateEntry(21, GatheringReplyId, MarijaInboxId, isRead: false),

                CreateEntry(22, PrizeMailId, PetarTrashId, isRead: true),
                CreateEntry(23, PrizeMailId, AnaTrashId, isRead: false),

                CreateEntry(24, NotesMailId, IvanSentId, isRead: true),
                CreateEntry(25, NotesMailId, MarijaTrashId, isRead: true),
                CreateEntry(26, NotesMailId, PetarInboxId, isRead: false),

                CreateEntry(27, LoginProblemMailId, MarijaSentId, isRead: true),
                CreateEntry(28, LoginProblemMailId, AdminInboxId, isRead: true, isStarred: true),
                CreateEntry(29, LoginProblemReplyId, AdminSentId, isRead: true),
                CreateEntry(30, LoginProblemReplyId, MarijaInboxId, isRead: false),

                CreateEntry(31, BirthdayMailId, AnaSentId, isRead: true),
                CreateEntry(32, BirthdayMailId, MarijaPrivateId, isRead: true),

                CreateEntry(33, SuggestionMailId, IvanSentId, isRead: true),
                CreateEntry(34, SuggestionMailId, AdminInboxId, isRead: false),

                CreateEntry(35, AdMailId, PetarSentId, isRead: true),
                CreateEntry(36, AdMailId, AdminTrashId, isRead: true));
        }

        private static DateTime SentOn(int day, int hour, int minute) =>
            new(2026, 12, day, hour, minute, 0, DateTimeKind.Utc);

        private static User CreateUser(int id, string fullName, string email, string password, UserRole role) => new()
        {
            Id = id,
            FullName = fullName,
            Email = email,
            Password = password,
            Role = role,
            CreatedAt = SeedDate,
            UpdatedAt = SeedDate
        };

        private static Folder CreateFolder(int id, int userId, string name, FolderType type) => new()
        {
            Id = id,
            UserId = userId,
            Name = name,
            Type = type,
            CreatedAt = SeedDate,
            UpdatedAt = SeedDate
        };

        private static Mail CreateMail(int id, int senderId, int? replyToMailId, DateTime sentAt, string subject, string body) => new()
        {
            Id = id,
            SenderId = senderId,
            ReplyToMailId = replyToMailId,
            Subject = subject,
            Body = body,
            SentAt = sentAt,
            CreatedAt = sentAt,
            UpdatedAt = sentAt
        };

        private static MailRecipient CreateRecipient(int id, int mailId, int recipientId) => new()
        {
            Id = id,
            MailId = mailId,
            RecipientId = recipientId,
            CreatedAt = SeedDate,
            UpdatedAt = SeedDate
        };

        private static MailboxEntry CreateEntry(int id, int mailId, int folderId, bool isRead, bool isStarred = false) => new()
        {
            Id = id,
            MailId = mailId,
            FolderId = folderId,
            IsRead = isRead,
            IsStarred = isStarred,
            CreatedAt = SeedDate,
            UpdatedAt = SeedDate
        };
    }
}

using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Mailbox.Data.Constants;
using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Data.Seed;

namespace Mailbox.Data
{
    public class MailboxDbContext(DbContextOptions<MailboxDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Folder> Folders { get; set; }
        public DbSet<Mail> Mails { get; set; }
        public DbSet<MailRecipient> MailRecipients { get; set; }
        public DbSet<MailboxEntry> MailboxEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(user =>
            {
                user.Property(u => u.FullName).HasMaxLength(EntityConstraints.UserFullNameMaxLength);
                user.Property(u => u.Email).HasMaxLength(EntityConstraints.UserEmailMaxLength);
                user.Property(u => u.Password).HasMaxLength(EntityConstraints.UserPasswordMaxLength);
                user.Property(u => u.Role)
                    .HasConversion<string>()
                    .HasMaxLength(EntityConstraints.UserRoleMaxLength);

                user.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Folder>(folder =>
            {
                folder.Property(f => f.Name).HasMaxLength(EntityConstraints.FolderNameMaxLength);
                folder.Property(f => f.Type)
                    .HasConversion<string>()
                    .HasMaxLength(EntityConstraints.FolderTypeMaxLength);

                folder.HasIndex(f => new { f.UserId, f.Name }).IsUnique();

                folder.HasIndex(f => new { f.UserId, f.Type })
                    .IsUnique()
                    .HasFilter($"\"{nameof(Folder.Type)}\" <> '{nameof(FolderType.Custom)}'");

                folder.HasOne(f => f.User)
                    .WithMany(u => u.Folders)
                    .HasForeignKey(f => f.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Mail>(mail =>
            {
                mail.Property(m => m.Subject).HasMaxLength(EntityConstraints.MailSubjectMaxLength);

                mail.HasOne(m => m.Sender)
                    .WithMany(u => u.SentMails)
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Cascade);

                mail.HasOne(m => m.ReplyTo)
                    .WithMany(m => m.Replies)
                    .HasForeignKey(m => m.ReplyToMailId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<MailRecipient>(recipient =>
            {
                recipient.HasIndex(r => new { r.MailId, r.RecipientId }).IsUnique();

                recipient.HasOne(r => r.Mail)
                    .WithMany(m => m.Recipients)
                    .HasForeignKey(r => r.MailId)
                    .OnDelete(DeleteBehavior.Cascade);

                recipient.HasOne(r => r.Recipient)
                    .WithMany(u => u.ReceivedMails)
                    .HasForeignKey(r => r.RecipientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MailboxEntry>(entry =>
            {
                entry.HasOne(e => e.Mail)
                    .WithMany(m => m.Entries)
                    .HasForeignKey(e => e.MailId)
                    .OnDelete(DeleteBehavior.Cascade);

                entry.HasOne(e => e.Folder)
                    .WithMany(f => f.Entries)
                    .HasForeignKey(e => e.FolderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Seed();
        }
    }
}

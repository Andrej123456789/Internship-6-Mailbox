using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

using Mailbox.Data;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Repositories;
using Mailbox.Domain.Services;

namespace Mailbox.Domain.Factories
{
    public static class DbContext
    {
        private static MailboxDbContext? _dbContext;

        private static DbContextOptions<MailboxDbContext> CreateDbContextOptions()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("Database");
            return new DbContextOptionsBuilder<MailboxDbContext>().UseNpgsql(connectionString).Options;
        }

        private static MailboxDbContext CreateDbContext()
        {
            var options = CreateDbContextOptions();
            return new MailboxDbContext(options);
        }

        private static MailboxDbContext GetDbContext() => _dbContext ??= CreateDbContext();

        public static IAuthService CreateAuthService()
        {
            var dbContext = GetDbContext();
            return new AuthService(new UserRepository(dbContext));
        }

        public static IFolderService CreateFolderService(IAuthService authService)
        {
            var dbContext = GetDbContext();
            return new FolderService(new FolderRepository(dbContext), authService);
        }

        public static IMailService CreateMailService(IAuthService authService)
        {
            var dbContext = GetDbContext();
            return new MailService(
                new MailRepository(dbContext),
                new MailboxEntryRepository(dbContext),
                new FolderRepository(dbContext),
                new UserRepository(dbContext),
                authService);
        }

        public static IUserService CreateUserService(IAuthService authService)
        {
            var dbContext = GetDbContext();
            return new UserService(new UserRepository(dbContext), authService);
        }
    }
}

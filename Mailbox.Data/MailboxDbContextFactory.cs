using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Mailbox.Data
{
    public class MailboxDbContextFactory : IDesignTimeDbContextFactory<MailboxDbContext>
    {
        public MailboxDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Mailbox.Presentation"))
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("Database");
            var options = new DbContextOptionsBuilder<MailboxDbContext>().UseNpgsql(connectionString).Options;

            return new MailboxDbContext(options);
        }
    }
}

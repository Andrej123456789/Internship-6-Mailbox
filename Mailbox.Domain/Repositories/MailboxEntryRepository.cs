using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal sealed class MailboxEntryRepository(MailboxDbContext dbContext) : BaseRepository<MailboxEntry>(dbContext), IMailboxEntryRepository
    {
        public IEnumerable<MailboxEntry> GetByFolder(int folderId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<MailboxEntry> GetStarred(int userId)
        {
            throw new NotImplementedException();
        }

        public MailboxEntry? GetByIdWithDetails(int id, int userId)
        {
            throw new NotImplementedException();
        }
    }
}

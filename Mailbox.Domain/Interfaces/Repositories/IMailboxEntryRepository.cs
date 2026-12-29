using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IMailboxEntryRepository : IBaseRepository<MailboxEntry>
    {
        IEnumerable<MailboxEntry> GetByFolder(int folderId);
        IEnumerable<MailboxEntry> GetStarred(int userId);
        MailboxEntry? GetByIdWithDetails(int id, int userId);
    }
}

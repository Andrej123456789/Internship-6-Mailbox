using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal sealed class FolderRepository(MailboxDbContext dbContext) : BaseRepository<Folder>(dbContext), IFolderRepository
    {
        public IEnumerable<Folder> GetByUserSortedByName(int userId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Folder> GetByUserSortedByCreation(int userId)
        {
            throw new NotImplementedException();
        }

        public Folder? GetByType(int userId, FolderType type)
        {
            throw new NotImplementedException();
        }

        public Folder? GetByNameWithEntries(int userId, string name)
        {
            throw new NotImplementedException();
        }

        public bool NameExists(int userId, string name)
        {
            throw new NotImplementedException();
        }
    }
}

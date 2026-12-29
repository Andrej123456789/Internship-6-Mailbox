using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Data.Enums;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IFolderRepository : IBaseRepository<Folder>
    {
        IEnumerable<Folder> GetByUserSortedByName(int userId);
        IEnumerable<Folder> GetByUserSortedByCreation(int userId);
        Folder? GetByType(int userId, FolderType type);
        Folder? GetByNameWithEntries(int userId, string name);
        bool NameExists(int userId, string name);
    }
}

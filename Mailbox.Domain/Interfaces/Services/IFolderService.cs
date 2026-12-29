using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services
{
    public interface IFolderService
    {
        IEnumerable<Folder> GetFolders();
        IEnumerable<Folder> GetFoldersForMove();
        ResponseResult CreateFolder(string name);
        ResponseResult DeleteFolder(string name);
    }
}

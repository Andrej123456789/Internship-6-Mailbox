using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    internal sealed class FolderService : IFolderService
    {
        private readonly IFolderRepository _folderRepository;
        private readonly IAuthService _authService;

        public FolderService(IFolderRepository folderRepository, IAuthService authService)
        {
            _folderRepository = folderRepository;
            _authService = authService;
        }

        public IEnumerable<Folder> GetFolders()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Folder> GetFoldersForMove()
        {
            throw new NotImplementedException();
        }

        public ResponseResult CreateFolder(string name)
        {
            throw new NotImplementedException();
        }

        public ResponseResult DeleteFolder(string name)
        {
            throw new NotImplementedException();
        }
    }
}

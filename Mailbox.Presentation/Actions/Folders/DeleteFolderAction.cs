using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class DeleteFolderAction : IMenuAction
    {
        private readonly IFolderService _folderService;

        public DeleteFolderAction(IFolderService folderService)
        {
            _folderService = folderService;
        }

        public string Description => "Delete folder";

        public bool Execute()
        {
            return false;
        }
    }
}

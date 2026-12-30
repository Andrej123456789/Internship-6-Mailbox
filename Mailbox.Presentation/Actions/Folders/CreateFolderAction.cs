using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class CreateFolderAction : IMenuAction
    {
        private readonly IFolderService _folderService;

        public CreateFolderAction(IFolderService folderService)
        {
            _folderService = folderService;
        }

        public string Description => "Create folder";

        public bool Execute()
        {
            return false;
        }
    }
}

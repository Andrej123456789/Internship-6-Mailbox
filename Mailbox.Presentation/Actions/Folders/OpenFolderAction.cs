using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class OpenFolderAction : IMenuAction
    {
        private readonly IFolderService _folderService;

        public OpenFolderAction(IFolderService folderService)
        {
            _folderService = folderService;
        }

        public string Description => "Open folder";

        public bool Execute()
        {
            return false;
        }
    }
}

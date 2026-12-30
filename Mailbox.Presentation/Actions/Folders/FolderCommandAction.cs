using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class FolderCommandAction : IMenuAction
    {
        private readonly IFolderService _folderService;

        public FolderCommandAction(IFolderService folderService)
        {
            _folderService = folderService;
        }

        public string Description => "Enter command (stvori mapu 'ime mape' / izbriši mapu 'ime mape')";

        public bool Execute()
        {
            return false;
        }
    }
}

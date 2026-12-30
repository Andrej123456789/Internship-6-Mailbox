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
        private readonly string _folderName;

        public DeleteFolderAction(IFolderService folderService, string folderName)
        {
            _folderService = folderService;
            _folderName = folderName;
        }

        public string Description => "Delete folder";

        public bool Execute()
        {
            return false;
        }
    }
}

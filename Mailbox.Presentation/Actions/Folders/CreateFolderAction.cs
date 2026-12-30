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
        private readonly string _folderName;

        public CreateFolderAction(IFolderService folderService, string folderName)
        {
            _folderService = folderService;
            _folderName = folderName;
        }

        public string Description => "Create folder";

        public bool Execute()
        {
            return false;
        }
    }
}

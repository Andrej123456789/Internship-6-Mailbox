using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class MyMailsAction : IMenuAction
    {
        private readonly IFolderService _folderService;

        public MyMailsAction(IFolderService folderService)
        {
            _folderService = folderService;
        }

        public string Description => "My mails";

        public bool Execute()
        {
            return false;
        }
    }
}

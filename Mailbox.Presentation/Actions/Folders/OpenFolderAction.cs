using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class OpenFolderAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public OpenFolderAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Open folder";

        public bool Execute()
        {
            return false;
        }
    }
}

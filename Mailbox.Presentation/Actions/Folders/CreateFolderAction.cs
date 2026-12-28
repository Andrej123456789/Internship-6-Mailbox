using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class CreateFolderAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public CreateFolderAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Create folder";

        public bool Execute()
        {
            return false;
        }
    }
}

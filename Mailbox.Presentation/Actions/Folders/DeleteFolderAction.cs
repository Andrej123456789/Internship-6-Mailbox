using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Folders
{
    public class DeleteFolderAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public DeleteFolderAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Delete folder";

        public bool Execute()
        {
            return false;
        }
    }
}

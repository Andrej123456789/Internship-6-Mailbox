using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class OpenMailAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;
        private readonly int _folderId;

        public OpenMailAction(IMailboxService mailboxService, int folderId)
        {
            _mailboxService = mailboxService;
            _folderId = folderId;
        }

        public string Description => "Open mail";

        public bool Execute()
        {
            return false;
        }
    }
}

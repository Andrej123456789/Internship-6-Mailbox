using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class ToggleMarkAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;
        private readonly int _mailId;

        public ToggleMarkAction(IMailboxService mailboxService, int mailId)
        {
            _mailboxService = mailboxService;
            _mailId = mailId;
        }

        public string Description => "Mark / unmark";

        public bool Execute()
        {
            return false;
        }
    }
}

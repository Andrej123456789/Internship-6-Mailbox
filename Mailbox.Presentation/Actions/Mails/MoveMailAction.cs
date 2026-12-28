using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class MoveMailAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;
        private readonly int _mailId;

        public MoveMailAction(IMailboxService mailboxService, int mailId)
        {
            _mailboxService = mailboxService;
            _mailId = mailId;
        }

        public string Description => "Move to folder";

        public bool Execute()
        {
            return false;
        }
    }
}

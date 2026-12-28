using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class ReplyAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;
        private readonly int _mailId;

        public ReplyAction(IMailboxService mailboxService, int mailId)
        {
            _mailboxService = mailboxService;
            _mailId = mailId;
        }

        public string Description => "Reply";

        public bool Execute()
        {
            return false;
        }
    }
}

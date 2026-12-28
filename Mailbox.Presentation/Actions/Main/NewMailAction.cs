using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class NewMailAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public NewMailAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "New mail";

        public bool Execute()
        {
            return false;
        }
    }
}

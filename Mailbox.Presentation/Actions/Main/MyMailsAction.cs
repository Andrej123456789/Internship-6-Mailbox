using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class MyMailsAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public MyMailsAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "My mails";

        public bool Execute()
        {
            return false;
        }
    }
}

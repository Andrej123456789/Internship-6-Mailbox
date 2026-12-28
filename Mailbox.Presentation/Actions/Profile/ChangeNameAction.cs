using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Profile
{
    public class ChangeNameAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public ChangeNameAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Change name";

        public bool Execute()
        {
            return false;
        }
    }
}

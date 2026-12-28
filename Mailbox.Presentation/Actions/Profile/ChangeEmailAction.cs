using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Profile
{
    public class ChangeEmailAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public ChangeEmailAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Change email";

        public bool Execute()
        {
            return false;
        }
    }
}

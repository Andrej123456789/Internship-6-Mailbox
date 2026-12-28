using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Profile
{
    public class ChangePasswordAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public ChangePasswordAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Change password";

        public bool Execute()
        {
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Users
{
    public class EditUserEmailAction : IMenuAction
    {
        private readonly IMailboxAuthService _mailboxAuthService;
        private readonly IMailboxService _mailboxService;

        public EditUserEmailAction(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        public string Description => "Edit user email";

        public bool Execute()
        {
            return false;
        }
    }
}

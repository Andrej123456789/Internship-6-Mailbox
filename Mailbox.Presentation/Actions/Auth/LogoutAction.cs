using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class LogoutAction : IMenuAction
    {
        private readonly IMailboxAuthService _mailboxAuthService;

        public LogoutAction(IMailboxAuthService mailboxAuthService)
        {
            _mailboxAuthService = mailboxAuthService;
        }

        public string Description => "Logout";

        public bool Execute()
        {
            return false;
        }
    }
}

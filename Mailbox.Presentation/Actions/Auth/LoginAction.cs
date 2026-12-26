using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class LoginAction : IMenuAction
    {
        private readonly IMailboxAuthService _mailboxAuthService;

        public LoginAction(IMailboxAuthService mailboxAuthService)
        {
            _mailboxAuthService = mailboxAuthService;
        }

        public string Description => "Login";

        public bool Execute()
        {
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class SignupAction : IMenuAction
    {
        private readonly IMailboxAuthService _mailboxAuthService;

        public SignupAction(IMailboxAuthService mailboxAuthService)
        {
            _mailboxAuthService = mailboxAuthService;
        }

        public string Description => "Signup";

        public bool Execute()
        {
            return false;
        }
    }
}

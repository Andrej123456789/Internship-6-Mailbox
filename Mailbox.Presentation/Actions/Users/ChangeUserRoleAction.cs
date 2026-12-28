using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Users
{
    public class ChangeUserRoleAction : IMenuAction
    {
        private readonly IMailboxAuthService _mailboxAuthService;
        private readonly IMailboxService _mailboxService;

        public ChangeUserRoleAction(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        public string Description => "Change user role";

        public bool Execute()
        {
            return false;
        }
    }
}

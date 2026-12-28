using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class ManageUsersAction : IMenuAction
    {
        private readonly IMailboxAuthService _mailboxAuthService;
        private readonly IMailboxService _mailboxService;

        public ManageUsersAction(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        public string Description => "Manage users";

        public bool Execute()
        {
            return false;
        }
    }
}

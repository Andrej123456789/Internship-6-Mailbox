using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class UsersMenu : BaseMenu
    {
        private readonly IMailboxAuthService _mailboxAuthService;
        private readonly IMailboxService _mailboxService;

        public UsersMenu(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        protected override string Title => "Manage users";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            UsersActionsFactory.Create(_mailboxAuthService, _mailboxService);
    }
}

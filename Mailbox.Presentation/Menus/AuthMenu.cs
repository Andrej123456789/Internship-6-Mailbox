using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class AuthMenu : BaseMenu
    {
        private readonly IMailboxAuthService _mailboxAuthService;

        public AuthMenu(IMailboxAuthService mailboxAuthService)
        {
            _mailboxAuthService = mailboxAuthService;
        }

        protected override string Title => "Mailbox - Auth";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            MailboxAuthActionsFactory.Create(_mailboxAuthService);
    }
}

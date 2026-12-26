using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Presentation.Menus
{
    public class MainMenu : BaseMenu
    {
        private readonly IMailboxAuthService _mailboxAuthService;
        private readonly IMailboxService _mailboxService;

        public MainMenu(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        protected override string Title => "Mailbox";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            MailboxActionsFactory.Create(_mailboxAuthService, _mailboxService);
    }
}

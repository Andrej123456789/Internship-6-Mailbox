using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class ProfileMenu : BaseMenu
    {
        private readonly IMailboxService _mailboxService;

        public ProfileMenu(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        protected override string Title => "Profile settings";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            ProfileActionsFactory.Create(_mailboxService);
    }
}

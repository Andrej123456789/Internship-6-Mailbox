using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class FoldersMenu : BaseMenu
    {
        private readonly IMailboxService _mailboxService;

        public FoldersMenu(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        protected override string Title => "My mails";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            FoldersActionsFactory.Create(_mailboxService);
    }
}

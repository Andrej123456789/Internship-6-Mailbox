using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class MailMenu : BaseMenu
    {
        private readonly IMailboxService _mailboxService;
        private readonly int _mailId;

        public MailMenu(IMailboxService mailboxService, int mailId)
        {
            _mailboxService = mailboxService;
            _mailId = mailId;
        }

        protected override string Title => "Mail";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            MailActionsFactory.Create(_mailboxService, _mailId);
    }
}

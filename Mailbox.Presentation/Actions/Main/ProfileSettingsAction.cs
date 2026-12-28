using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class ProfileSettingsAction : IMenuAction
    {
        private readonly IMailboxService _mailboxService;

        public ProfileSettingsAction(IMailboxService mailboxService)
        {
            _mailboxService = mailboxService;
        }

        public string Description => "Profile settings";

        public bool Execute()
        {
            return false;
        }
    }
}

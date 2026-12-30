using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Main
{
    public class NewMailAction : IMenuAction
    {
        private readonly IMailService _mailService;

        public NewMailAction(IMailService mailService)
        {
            _mailService = mailService;
        }

        public string Description => "New mail";

        public bool Execute()
        {
            return false;
        }
    }
}

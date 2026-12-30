using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class ReplyAction : IMenuAction
    {
        private readonly IMailService _mailService;
        private readonly int _mailId;

        public ReplyAction(IMailService mailService, int mailId)
        {
            _mailService = mailService;
            _mailId = mailId;
        }

        public string Description => "Reply";

        public bool Execute()
        {
            return false;
        }
    }
}

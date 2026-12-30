using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails
{
    public class OpenMailAction : IMenuAction
    {
        private readonly IMailService _mailService;
        private readonly int _folderId;

        public OpenMailAction(IMailService mailService, int folderId)
        {
            _mailService = mailService;
            _folderId = folderId;
        }

        public string Description => "Open mail";

        public bool Execute()
        {
            return false;
        }
    }
}

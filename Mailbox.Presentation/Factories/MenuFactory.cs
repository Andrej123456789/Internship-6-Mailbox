using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class MenuFactory
    {
        private static IMailboxAuthService _mailboxAuthService = null!;
        private static IMailboxService _mailboxService = null!;

        public static void Initliaze(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        public static BaseMenu CreateAuthMenu() =>
            new AuthMenu(_mailboxAuthService);

        public static BaseMenu CreateMainMenu() =>
            new MainMenu(_mailboxService);

        public static BaseMenu CreateMailMenu(int mailId) =>
            new MailMenu(_mailboxService, mailId);
    }
}

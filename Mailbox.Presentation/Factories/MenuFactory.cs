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

        public static void Initialize(IMailboxAuthService mailboxAuthService, IMailboxService mailboxService)
        {
            _mailboxAuthService = mailboxAuthService;
            _mailboxService = mailboxService;
        }

        public static BaseMenu CreateAuthMenu() =>
            new AuthMenu(_mailboxAuthService);

        public static BaseMenu CreateMainMenu() =>
            new MainMenu(_mailboxAuthService, _mailboxService);

        public static BaseMenu CreateFoldersMenu() =>
            new FoldersMenu(_mailboxService);

        public static BaseMenu CreateFolderMenu(int folderId) =>
            new FolderMenu(_mailboxService, folderId);

        public static BaseMenu CreateMailMenu(int mailId) =>
            new MailMenu(_mailboxService, mailId);

        public static BaseMenu CreateProfileMenu() =>
            new ProfileMenu(_mailboxService);

        public static BaseMenu CreateUsersMenu() =>
            new UsersMenu(_mailboxAuthService, _mailboxService);
    }
}

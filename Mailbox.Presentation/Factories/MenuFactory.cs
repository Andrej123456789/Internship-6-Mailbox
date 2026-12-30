using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class MenuFactory
    {
        private static IAuthService _authService = null!;
        private static IFolderService _folderService = null!;
        private static IMailService _mailService = null!;
        private static IUserService _userService = null!;

        public static void Initialize(IAuthService authService, IFolderService folderService, IMailService mailService, IUserService userService)
        {
            _authService = authService;
            _folderService = folderService;
            _mailService = mailService;
            _userService = userService;
        }

        public static BaseMenu CreateAuthMenu() =>
            new AuthMenu(_authService);

        public static BaseMenu CreateMainMenu() =>
            new MainMenu(_authService, _folderService, _mailService, _userService);

        public static BaseMenu CreateFoldersMenu() =>
            new FoldersMenu(_folderService);

        public static BaseMenu CreateFolderMenu(int folderId) =>
            new FolderMenu(_mailService, folderId);

        public static BaseMenu CreateMailMenu(int entryId) =>
            new MailMenu(_mailService, _folderService, entryId);

        public static BaseMenu CreateProfileMenu() =>
            new ProfileMenu(_userService);

        public static BaseMenu CreateUsersMenu() =>
            new UsersMenu(_userService);
    }
}

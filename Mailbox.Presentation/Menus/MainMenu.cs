using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class MainMenu : BaseMenu
    {
        private readonly IAuthService _authService;
        private readonly IFolderService _folderService;
        private readonly IMailService _mailService;
        private readonly IUserService _userService;

        public MainMenu(IAuthService authService, IFolderService folderService, IMailService mailService, IUserService userService)
        {
            _authService = authService;
            _folderService = folderService;
            _mailService = mailService;
            _userService = userService;
        }

        protected override string Title => "Mailbox";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            MainActionsFactory.Create(_authService, _folderService, _mailService, _userService);
    }
}

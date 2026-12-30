using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Enums;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Actions.Main;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class MainActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IAuthService authService, IFolderService folderService, IMailService mailService, IUserService userService)
        {
            var options = new MenuOptions()
                .AddOption("1", new MyMailsAction(folderService))
                .AddOption("2", new NewMailAction(mailService))
                .AddOption("3", new ProfileSettingsAction(userService));

            if (authService.CurrentUser?.Role == UserRole.Admin)
            {
                options.AddOption("4", new ManageUsersAction(userService));
            }

            return options
                .AddOption("0", new LogoutAction(authService))
                .Build();
        }
    }
}

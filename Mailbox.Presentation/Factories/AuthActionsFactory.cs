using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories
{
    public static class AuthActionsFactory
    {
        public static Dictionary<string, IMenuAction> Create(IAuthService authService)
        {
            return new MenuOptions()
                .AddOption("1", new LoginAction(authService))
                .AddOption("2", new SignupAction(authService))
                .AddOption("0", new ExitAction())
                .Build();
        }
    }
}

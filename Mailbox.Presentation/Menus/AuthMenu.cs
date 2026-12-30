using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    public class AuthMenu : BaseMenu
    {
        private readonly IAuthService _authService;

        public AuthMenu(IAuthService authService)
        {
            _authService = authService;
        }

        protected override string Title => "Mailbox - Auth";

        protected override Dictionary<string, IMenuAction> BuildOptions() =>
            AuthActionsFactory.Create(_authService);
    }
}

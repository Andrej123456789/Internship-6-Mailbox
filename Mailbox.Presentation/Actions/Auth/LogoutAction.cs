using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class LogoutAction : IMenuAction
    {
        private readonly IAuthService _authService;

        public LogoutAction(IAuthService authService)
        {
            _authService = authService;
        }

        public string Description => "Logout";

        public bool Execute()
        {
            return false;
        }
    }
}

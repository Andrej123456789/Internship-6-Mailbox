using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class LoginAction : IMenuAction
    {
        private readonly IAuthService _authService;

        public LoginAction(IAuthService authService)
        {
            _authService = authService;
        }

        public string Description => "Login";

        public bool Execute()
        {
            return false;
        }
    }
}

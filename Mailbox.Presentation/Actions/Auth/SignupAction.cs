using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class SignupAction : IMenuAction
    {
        private readonly IAuthService _authService;

        public SignupAction(IAuthService authService)
        {
            _authService = authService;
        }

        public string Description => "Signup";

        public bool Execute()
        {
            return false;
        }
    }
}

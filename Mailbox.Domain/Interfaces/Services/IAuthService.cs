using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services
{
    public interface IAuthService
    {
        User? CurrentUser { get; }

        ResponseResult Login(string email, string password);
        ResponseResult Signup(string fullName, string email, string password, string confirmPassword);
        void Logout();
    }
}

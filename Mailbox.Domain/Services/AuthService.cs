using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    internal sealed class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public User? CurrentUser { get; private set; }

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public ResponseResult ValidateEmail(string email)
        {
            throw new NotImplementedException();
        }

        public ResponseResult Login(string email, string password)
        {
            throw new NotImplementedException();
        }

        public ResponseResult Signup(string fullName, string email, string password, string confirmPassword)
        {
            throw new NotImplementedException();
        }

        public void Logout()
        {
            throw new NotImplementedException();
        }
    }
}

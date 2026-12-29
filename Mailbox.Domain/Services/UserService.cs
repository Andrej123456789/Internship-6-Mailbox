using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    internal sealed class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;

        public UserService(IUserRepository userRepository, IAuthService authService)
        {
            _userRepository = userRepository;
            _authService = authService;
        }

        public IEnumerable<User> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public ResponseResult ChangeName(string fullName)
        {
            throw new NotImplementedException();
        }

        public ResponseResult ChangePassword(string password, string confirmPassword)
        {
            throw new NotImplementedException();
        }

        public ResponseResult ChangeEmail(string email)
        {
            throw new NotImplementedException();
        }

        public ResponseResult DeleteUser(int userId)
        {
            throw new NotImplementedException();
        }

        public ResponseResult ChangeUserEmail(int userId, string email)
        {
            throw new NotImplementedException();
        }

        public ResponseResult ChangeUserRole(int userId, UserRole role)
        {
            throw new NotImplementedException();
        }
    }
}

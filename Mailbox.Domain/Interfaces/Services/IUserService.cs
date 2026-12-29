using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAllUsers();
        ResponseResult ChangeName(string fullName);
        ResponseResult ChangePassword(string password, string confirmPassword);
        ResponseResult ChangeEmail(string email);
        ResponseResult DeleteUser(int userId);
        ResponseResult ChangeUserEmail(int userId, string email);
        ResponseResult ChangeUserRole(int userId, UserRole role);
    }
}

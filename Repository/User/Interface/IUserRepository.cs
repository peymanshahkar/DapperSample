using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DarianTablet.Shared.Dto;

namespace DarianTablet.Shared.Repository.User.Interface
{
    public interface IUserRepository
    {
        Task<UserDto> GetUserByUserNameAsync(string username);
        Task<UserDto> GetUserByIdAsync(int UserId);
    }
}

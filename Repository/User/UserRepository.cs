using Dapper;
using DarianTablet.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.User
{
    public class UserRepository : Interface.IUserRepository
    {
        private readonly IDbConnection _dbConnection;

        public UserRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<UserDto> GetUserByIdAsync(int userId)
        {
            return await _dbConnection.QuerySingleOrDefaultAsync<UserDto>(
               @"Select UserID,UserName,FirstName+' '+LastName AS FullName,' ' AS [Password]
                    From Prf.Users
                Where IsActive=1 And UserID=@UserId ",
               new { UserId = userId });
        }

        public async Task<UserDto> GetUserByUserNameAsync(string username)
        {
            return await _dbConnection.QuerySingleOrDefaultAsync<UserDto>(
                @"Select UserID,UserName,FirstName+' '+LastName AS FullName,[Password]
                    From Prf.Users
                Where IsActive=1 And UserName=@UserName ",
                new { UserName = username });
        }
    }
}

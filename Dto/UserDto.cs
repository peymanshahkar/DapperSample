using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Dto
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Password { get; set; }
        
    }


    public class LoginViewModel
    {
        public string Password { get; set; }
        public string UserName { get; set; }
    }


    public class AuthResponseDto
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string FullName { get; set; }
        public int UserId { get; set; }
        public bool IsSucces {
            get
            {
                return !string.IsNullOrEmpty(access_token);
            }
        }
    }

}

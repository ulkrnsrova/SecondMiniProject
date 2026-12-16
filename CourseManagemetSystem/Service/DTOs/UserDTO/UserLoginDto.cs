using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs.UserDTO
{
    public class UserLoginDto
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}

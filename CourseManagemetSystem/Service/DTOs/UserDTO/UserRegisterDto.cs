using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs.UserDTO
{
     public class UserRegisterDto
    {
        public string? FullName { get; set; } 
        public string? Username { get; set; } 
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; } 
    }
}

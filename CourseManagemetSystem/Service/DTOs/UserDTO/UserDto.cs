using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs.UserDTO
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

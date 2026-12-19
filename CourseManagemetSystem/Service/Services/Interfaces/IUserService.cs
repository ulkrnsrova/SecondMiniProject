using Service.DTOs.UserDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.Interfaces
{
    public interface IUserService
    {
        Task RegisterAsync(UserRegisterDto dto);
        Task<UserDto> LoginAsync(UserLoginDto dto);
    }
}

using Domain.Entities;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories.Interfaces
{
    public interface IUserRepository:IBaseRepository<User>
    {
        public Task<User> LoginAsnyc(string emailOrUserName, string password);
    }
}

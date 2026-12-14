using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories.Interfaces;
using Repository.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    internal class UserRepository : BaseRepository<User>, IUserRepository
    {
        public async Task<User> LoginAsnyc(string emailOrUserName, string password)
        {
            return await _dbset.FirstOrDefaultAsync(x => x.Email.ToLower() == emailOrUserName.ToLower() || x.UserName.ToLower() == emailOrUserName.ToLower() && x.UserName.ToLower() == emailOrUserName.ToLower() && x.Password == password);
        }
    }
}

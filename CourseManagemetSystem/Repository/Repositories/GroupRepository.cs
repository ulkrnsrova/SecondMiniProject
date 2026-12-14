using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Repository.Repositories.Interfaces;
using Repository.Services;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;



namespace Repository.Repositories
{
    public class GroupRepository : BaseRepository<Group>, IGroupRepository
    {
        public async Task<List<Group>> FilterByEducationName(string educationName)
        {
            return await _dbset.Include(x => x.Education).Where(x => x.Education.Name.ToLower().Contains(educationName.ToLower())).ToListAsync();
        }

        public Task<List<Group>> GetAllWithEducationId(int educationId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Group>> SearchAsnyc(string entity)
        {
            throw new NotImplementedException();
        }

        public Task<List<Group>> SortWithCapacity(string text)
        {
            throw new NotImplementedException();
        }
    }
}

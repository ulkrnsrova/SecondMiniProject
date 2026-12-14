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

        public async Task<List<Group>> GetAllWithEducationId(int educationId)
        {
            return await _dbset.Include(x => x.Education).Where(x => x.EducationId == educationId).ToListAsync();
        }

        public async Task<List<Group>> SearchAsnyc(string entity)
        {
            return await _dbset.Include(x => x.Education).Where(x => x.Name.Contains(entity)).ToListAsync();
        }

        public async Task<List<Group>> SortWithCapacity(string text)
        {
            if (text.Trim().ToLower() == "asc")
            {
                return await _dbset.OrderBy(x => x.Capacity).ToListAsync();
            }
            return await _dbset.OrderByDescending(x => x.Capacity).ToListAsync();

        }
    }
}

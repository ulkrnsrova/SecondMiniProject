using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories.Interfaces;
using Repository.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class EducationRepository : BaseRepository<Education>, IEducationRepository
    {
        public async Task<List<Education>> GetAllWithGroups()
        {
            return await _dbset.Include(x=>x.Group).ToListAsync();
        }

        public async Task<List<Education>> SearchAsnyc(string entity)
        {
            return await _dbset.Where(x => x.Name.Contains(entity)).ToListAsync();
        }

        public async Task<List<Education>> SortWithCreateDate(string text)
        {
            if (text.Trim().ToLower() == "asc")
            {
                return await _dbset.OrderBy(x => x.CreatedDate).ToListAsync();
            }
            return await _dbset.OrderByDescending(x => x.CreatedDate).ToListAsync();
            
        }
    }
}

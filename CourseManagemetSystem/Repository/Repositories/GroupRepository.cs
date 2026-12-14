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
        public async Task<List<Education>> FilterByEducationName(string educationName)
        {
            throw new NotImplementedException();
        }

        public Task<List<Education>> GetAllWithEducationId(int educationId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Education>> SearchAsnyc(string entity)
        {
            throw new NotImplementedException();
        }

        public Task<List<Education>> SortWithCapacity(string text)
        {
            throw new NotImplementedException();
        }
    }
}

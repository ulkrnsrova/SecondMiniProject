using Domain.Entities;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories.Interfaces
{
    public interface IGroupRepository : IBaseRepository<Group>
    {
        public Task<List<Education>> SearchAsnyc(string entity);
        public Task<List<Education>> FilterByEducationName(string educationName);
        public Task<List<Education>> GetAllWithEducationId(int educationId);
        public Task<List<Education>> SortWithCapacity(string text);
    }
}

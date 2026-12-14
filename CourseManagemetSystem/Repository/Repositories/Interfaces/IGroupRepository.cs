using Domain.Entities;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories.Interfaces
{
    public interface IGroupRepository : IBaseRepository<Group>
    {
        public Task<List<Group>> SearchAsnyc(string entity);
        public Task<List<Group>> FilterByEducationName(string educationName);
        public Task<List<Group>> GetAllWithEducationId(int educationId);
        public Task<List<Group>> SortWithCapacity(string text);
    }
}

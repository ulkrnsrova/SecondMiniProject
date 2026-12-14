using Domain.Entities;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Repository.Repositories.Interfaces
{
    public interface IEducationRepository:IBaseRepository<Education>
    {
        public Task<List<Education>> SearchAsnyc(string entity);
        public Task<List<Education>> GetAllWithGroups();
        public Task<List<Education>> SortWithCreateDate(string entity);

    }
}

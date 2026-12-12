using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Repository.Services.Interfaces
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        public Task CreateAsnyc(T entity);
        public Task DeleteAsnyc(T entity);
        public Task UpdateAsnyc(T entity);
        public Task<IEnumerable<T>> GetAllAsnyc();
        public Task<T> GetByIdAsnyc(int id);
        public Task<List<T>> GetAllByConditionAsnyc(Expression<Func<T, bool>> predicate);

    }
}

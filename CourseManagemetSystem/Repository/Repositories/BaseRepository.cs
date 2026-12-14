using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Repository.Services
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        public readonly AppDbContext _context;
        public DbSet<T> _dbset;
        public BaseRepository()
        {
            _context = new AppDbContext();
            _dbset = _context.Set<T>();
        }

        public async Task CreateAsnyc(T entity)
        {
            await _dbset.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsnyc(T entity)
        {
             _dbset.Remove(entity);
            await _context.SaveChangesAsync();
        }
           
        public async Task<IEnumerable<T>> GetAllAsnyc()
        {
            return await _dbset.ToListAsync();
        }

        public async Task<List<T>> GetAllByConditionAsnyc(Expression<Func<T, bool>> predicate)
        {
            return await _dbset.Where(predicate).ToListAsync();
        }

        public async Task<T> GetByIdAsnyc(int id)
        {
            return await _dbset.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsnyc(T entity)
        {
             _dbset.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}





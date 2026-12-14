using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories.Interfaces;
using Repository.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    internal class StudentRepository : BaseRepository<Student>, IStudentRepository
    {
        public async Task AddExistStudentToGroup(int studentId, int groupId)
        {
            var studentGroup = new StudentGroup
            {
                StudentId=studentId,
                GroupId=groupId

            };
            await _context.StudentGroups.AddAsync(studentGroup);
            await _context.SaveChangesAsync();

        }

        public async Task<List<Student>> GetAllWithGroupsAndEducations()
        {
            return await _dbset.Include(s => s.StudentGroups).ThenInclude(g => g.Group).ThenInclude(g=> g.Education).ToListAsync();
        }
        

        public async Task<List<Student>> SearchAsnyc(string entity)
        {

            return await _dbset.Where(x => x.FullName.Contains(entity)|| x.Email.ToLower().Contains(entity)).ToListAsync();
        }
    }
}

using Domain.Entities;
using Repository.Services;
using Repository.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories.Interfaces
{
    public interface IStudentRepository :IBaseRepository<Student>
    {
        public Task<List<Student>> SearchAsnyc(string entity);
        public Task<List<Student>> GetAllWithGroupsAndEducations();
        public Task AddExistStudentToGroup(int studentId, int groupId);

    }
}

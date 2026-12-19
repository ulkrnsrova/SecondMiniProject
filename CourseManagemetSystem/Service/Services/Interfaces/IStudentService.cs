using Domain.Entities;
using Service.DTOs.EducationDTO;
using Service.DTOs.StudentDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.Interfaces
{
    public  interface IStudentService
    {
        Task CreateAsync(StudentCreateDto dto);
        Task UpdateAsync(int id, StudentUpdateDto dto);
        Task DeleteAsync(int id);
        Task<StudentDto> GetByIdAsync(int id);
        Task<List<StudentDto>> GetAllAsync();
        Task<List<StudentDto>> SearchAsync(string searchText);
        Task<List<StudentDto>> GetAllWithGroupsAndEducations();
        Task AddExistStudentToGroup(int studentId, int groupId);
    }
}
 
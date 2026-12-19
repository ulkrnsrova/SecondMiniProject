using Service.DTOs.EducationDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.Interfaces
{
    public interface IEducationService
    {
        Task CreateAsync(EducationCreateDto dto);
        Task UpdateAsync(int id, EducationUpdateDto dto);
        Task DeleteAsync(int id);
        Task<EducationDto> GetByIdAsync(int id);
        Task<List<EducationDto>> GetAllAsync();
        Task<List<EducationDto>> SearchAsync(string searchText);
        Task<List<EducationDto>> GetAllWithGroupsAsync();
        Task<List<EducationDto>> SortWithCreatedDateAsync(string text);
    }
}

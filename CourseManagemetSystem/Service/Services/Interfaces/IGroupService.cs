using Service.DTOs.EducationDTO;
using Service.DTOs.GroupDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.Interfaces
{
    public interface IGroupService
    {
        Task CreateAsync(GroupCreateDto dto);
        Task UpdateAsync(int id, GroupUpdateDto dto);
        Task DeleteAsync(int id);
        Task<GroupDto> GetByIdAsync(int id);
        Task<List<GroupDto>> GetAllAsync();
        Task<List<GroupDto>> SearchAsync(string searchText);
        Task<List<GroupDto>> FilterByEducationNameAsnyc(string educationName);
        Task<List<GroupDto>> GetAllWithEducationIdAsnyc(int educationId);
        Task<List<GroupDto>> SortWithCapacityAsnyc(string text);
    }
}

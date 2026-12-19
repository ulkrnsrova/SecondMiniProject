using Repository.Repositories.Interfaces;
using Service.DTOs.EducationDTO;
using Service.Helpers.Exceptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services
{
    public class EducationService : IEducationService
    {
        public readonly IEducationRepository _educationRepository;
        public EducationService(IEducationRepository educationRepository)
        {
            _educationRepository = educationRepository;
        }
        public async Task CreateAsync(EducationCreateDto dto)
        {
            if (dto is null|| string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidInputException("Education name cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(dto.Color))
            {
                throw new InvalidInputException("Education color cannot be empty.");
            }
            if(dto.Color.Any(c => c >= '0' && c <= '9'))
            {
                throw new InvalidInputException("Education color cannot contain digits.");
            }

            var normalizedName = dto.Name.Trim();

       
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<EducationDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<EducationDto>> GetAllWithGroupsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<EducationDto> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<EducationDto>> SearchAsync(string searchText)
        {
            throw new NotImplementedException();
        }

        public Task<List<EducationDto>> SortWithCreatedDateAsync(string text)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(int id, EducationUpdateDto dto)
        {
            throw new NotImplementedException();
        }
    }
}

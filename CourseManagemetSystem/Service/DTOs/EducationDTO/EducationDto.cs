using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs.EducationDTO
{
    public  class EducationDto
    {
        public string? Name { get; set; }
        public string? Color { get; set; }
        public DateTime CreatedDate { get; set; } 
        public ICollection<string>? Group { get; set; } 
    }
}

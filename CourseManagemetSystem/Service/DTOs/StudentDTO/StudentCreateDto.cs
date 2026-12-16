using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs.StudentDTO
{
    public class StudentCreateDto
    {
        public string? FullName { get; set; }
        public int? Age { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

}
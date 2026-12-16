using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs.GroupDTO
{
    public  class GroupDto
    {

        public string? Name { get; set; }
        public int? Capacity { get; set; }
        public int? EducationId { get; set; }
        public string? Education { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}

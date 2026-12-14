using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Education:BaseEntity
    {
        public string Name  { get; set; }
        public string Color  { get; set; }
        public ICollection<Group> Group { get; set; } = new List<Group>();

    }
}

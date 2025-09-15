using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Domain.Entities.General
{
    public class Project : BaseEntity
    {
        public required string Title { get; set; }  
        public string? Description { get; set; }
        public long UserId { get; set; }
        public User User { get; set; }
        public ICollection<Category> Categories { get; set; } = new List<Category>();

    }
}

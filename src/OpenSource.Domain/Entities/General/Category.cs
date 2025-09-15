using OpenSource.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Domain.Entities.General
{
    public class Category:BaseEntity
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<ForumTopic> ForumTopics { get; set; } = new List<ForumTopic>(); 

    }
}

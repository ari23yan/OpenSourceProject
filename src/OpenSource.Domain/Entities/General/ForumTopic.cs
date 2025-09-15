using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Domain.Entities.General
{
    public class ForumTopic:BaseEntity
    {
        public required string Title { get; set; }

        public long CategoryId { get; set; }   
        public Category Category { get; set; } 

        public long UserId { get; set; }
        public User User { get; set; }
        public ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();
    }
}

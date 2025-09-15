using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Domain.Entities.General
{
    public class ForumPost:BaseEntity
    {
        public  long TopicId { get; set; }
        public  long UserId { get; set; }
        public required string Content { get; set; }
        public User User { get; set; }
        public ForumTopic ForumTopic { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.General.Base;
using OpenSource.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Data.Configurations.General
{
    public class ForumTopicConfiguration : IEntityTypeConfiguration<ForumTopic>
    {
        public void Configure(EntityTypeBuilder<ForumTopic> builder)
        {
            builder.ToTable("ForumTopics", GeneralSchema.Name);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired();

            builder.HasOne(x => x.User)
                   .WithMany(u => u.ForumTopics) 
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasMany(x => x.ForumPosts)
                   .WithOne(p => p.ForumTopic)
                   .HasForeignKey(p => p.TopicId)
                   .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.General.Base;
using OpenSource.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Data.Configurations.General
{
    public class ForumPostConfiguration : IEntityTypeConfiguration<ForumPost>
    {
        public void Configure(EntityTypeBuilder<ForumPost> builder)
        {
            builder.ToTable("ForumPosts", GeneralSchema.Name);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Content).IsRequired();
            builder.HasOne(x => x.User)
            .WithMany()  
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ForumTopic)
                   .WithMany(t => t.ForumPosts) 
                   .HasForeignKey(x => x.TopicId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.General.Base;
using OpenSource.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Data.Configurations.General
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Categories", GeneralSchema.Name);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired();
            builder.Property(x => x.Description).IsRequired(false);
            builder
                .HasMany(c => c.Categories)
                .WithMany(p => p.Projects)
                .UsingEntity(j => j.ToTable("ProjectCategories"));
        }
    }
}

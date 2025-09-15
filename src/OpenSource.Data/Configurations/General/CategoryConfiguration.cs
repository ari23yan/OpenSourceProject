using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.Account.Base;
using OpenSource.Data.Configurations.General.Base;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Data.Configurations.General
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories", GeneralSchema.Name);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired();
            builder.Property(x => x.Description).IsRequired(false);


        }
    }
}

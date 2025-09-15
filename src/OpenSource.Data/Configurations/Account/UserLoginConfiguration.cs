using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.Account.Base;
using OpenSource.Domain.Entities.Account;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenSource.Data.Configurations.Account
{
    public class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
    {
        public void Configure(EntityTypeBuilder<UserLogin> builder)
        {
            builder.ToTable("RefreshTokens", AccountSchema.Name);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.IpAddress).IsRequired();
            builder.Property(x => x.DeviceInfo).IsRequired(false);
            builder.Property(x => x.BrowserInfo).IsRequired(false);
            builder
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);
        }
    }
}

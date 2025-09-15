using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.Account.Base;
using OpenSource.Data.Configurations.Common;
using OpenSource.Domain.Entities.Account;

namespace OpenSource.Data.Configurations.Account;

public class UserConfiguration : EntityTypeConfiguration<User>
{
    protected override void AppendConfig(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", AccountSchema.Name);
        builder.Property(x => x.FirstName).IsRequired(false).HasMaxLength(64);
        builder.Property(x => x.LastName).IsRequired(false).HasMaxLength(64);
        builder.Property(x => x.Username).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Password).IsRequired().HasMaxLength(128);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(64);
        builder.Property(x => x.LastLoginDate).IsRequired(false);
    }
}

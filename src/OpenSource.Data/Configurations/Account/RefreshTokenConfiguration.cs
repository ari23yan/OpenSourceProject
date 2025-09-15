using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.Account.Base;
using OpenSource.Domain.Entities.Account;

namespace OpenSource.Data.Configurations.Account;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", AccountSchema.Name);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Token).IsRequired(false);
        builder.Property(x => x.RefreshTokenExpiryTime).IsRequired();
        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Domain.Entities.Common;

namespace OpenSource.Data.Configurations.Common;

public abstract class EntityTypeConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CreatedDate).HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true).IsRequired();
        builder.Property(x => x.IsDeleted).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.DeletedDate).IsRequired(false);
        builder.Property(x => x.DeletedBy).IsRequired(false);
        builder.Property(x => x.IsModified).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.ModifiedDate).IsRequired(false);
        builder.Property(x => x.ModifiedBy).IsRequired(false);
        builder.Property(x => x.CreatedBy).IsRequired(false);

        AppendConfig(builder);
    }

    protected abstract void AppendConfig(EntityTypeBuilder<TEntity> builder);
}

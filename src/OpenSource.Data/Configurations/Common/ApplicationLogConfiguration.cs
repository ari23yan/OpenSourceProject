using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSource.Data.Configurations.Common.Base;
using OpenSource.Domain.Entities.Common;

namespace OpenSource.Data.Configurations.Common;

public class ApplicationLogConfiguration : IEntityTypeConfiguration<ApplicationLog>
{
    public void Configure(EntityTypeBuilder<ApplicationLog> builder)
    {
        builder.ToTable("ApplicationLogs", CommonSchema.Name);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Timestamp).IsRequired();
        builder.Property(x => x.ControllerName).IsRequired(false);
        builder.Property(x => x.ActionName).IsRequired(false);
        builder.Property(x => x.Request).IsRequired(false);
        builder.Property(x => x.Response).IsRequired(false);
        builder.Property(x => x.Exception).IsRequired(false);
        builder.Property(x => x.UserId).IsRequired(false);
        builder.Property(x => x.UserIp).IsRequired(false);
        builder.Property(x => x.UserAgent).IsRequired(false);
        builder.Property(x => x.Source).IsRequired(false);
        builder.Property(x => x.InnerException).IsRequired(false);
    }
}

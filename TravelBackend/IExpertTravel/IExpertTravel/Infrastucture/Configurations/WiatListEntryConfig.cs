using IExpertTravel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IExpertTravel.Infrastucture.Configurations
{
    public class WiatListEntryConfig : IEntityTypeConfiguration<WaitlistEntry>
    {
        public void Configure(EntityTypeBuilder<WaitlistEntry> builder)
        {
            builder.ToTable("WaitlistEntries");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Destination)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.GroupSize)
                .IsRequired();
        }
    }
}
   

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiyeGolfClubProject.Models;

namespace TiyeGolfClubProject.Configuration
{
    public class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.Property(l => l.Country).IsRequired().HasMaxLength(64);
            builder.Property(l => l.City).IsRequired().HasMaxLength(64);
        }
    }
}

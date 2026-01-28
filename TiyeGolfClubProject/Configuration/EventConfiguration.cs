using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiyeGolfClubProject.Models;

namespace TiyeGolfClubProject.Configuration
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.Property(e => e.Title).IsRequired().HasMaxLength(64);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(256);
            builder.Property(e => e.Price).HasPrecision(10, 2);
            builder.Property(p => p.ImageUrl).IsRequired().HasMaxLength(2048);
            builder.ToTable(opt =>
            {
                opt.HasCheckConstraint("CK_Event_Price", "[Price]>0");
            });
            builder.Property(p => p.EventDate).IsRequired();
            builder.HasOne(e => e.Location).WithMany(e => e.Events).HasForeignKey(p => p.LocationId).HasPrincipalKey(l => l.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}

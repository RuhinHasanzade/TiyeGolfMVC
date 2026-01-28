using TiyeGolfClubProject.Models.Common;

namespace TiyeGolfClubProject.Models
{
    public class Location : BaseEntity
    {
        public string Country { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public ICollection<Event> Events { get; set; } = [];
    }
}

using TiyeGolfClubProject.Models.Common;

namespace TiyeGolfClubProject.Models
{
    public class Event : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public DateOnly EventDate { get; set; }

        public int LocationId { get; set; }

        public Location? Location { get; set; }


    }
}

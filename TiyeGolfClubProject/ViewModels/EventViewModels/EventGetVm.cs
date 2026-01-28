using TiyeGolfClubProject.Models;

namespace TiyeGolfClubProject.ViewModels.EventViewModels
{
    public class EventGetVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public DateOnly EventDate { get; set; }

        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

    }
}

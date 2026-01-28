using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TiyeGolfClubProject.ViewModels.EventViewModels
{
    public class EventUpdateVm
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(64)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(256)]
        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Precision(10, 2)]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        public IFormFile? Image { get; set; }

        [Required]
        public DateOnly EventDate { get; set; }

        [Required]
        public int LocationId { get; set; }

    }
}

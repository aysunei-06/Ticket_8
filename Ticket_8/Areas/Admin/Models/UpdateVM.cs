using System.ComponentModel.DataAnnotations;

namespace Ticket_8.Areas.Admin.Models
{
    public class UpdateVM
    {
        public string? ImageUrl { get; set; }
        public IFormFile? Photo { get; set; }
        [Required(ErrorMessage = "Required")]
        [MinLength(3, ErrorMessage = "simvol min 3 olmalidir.")]
        [MaxLength(20, ErrorMessage = "simvol max 20 olmalidir.")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Required")]
        [MinLength(3, ErrorMessage = "simvol min 3 olmalidir")]
        [MaxLength(20, ErrorMessage = "simvol max 20 olmalidir.")]
        public string Description { get; set; }
    }
}

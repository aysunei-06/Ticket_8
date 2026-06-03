using System.ComponentModel.DataAnnotations;

namespace Ticket_8.ViewModels.Account
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Required")]
        [MinLength(3, ErrorMessage = "simvol min 3 olmalidir.")]
        [MaxLength(20, ErrorMessage = "simvol max 20 olmalidir.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Required")]
        [MinLength(3, ErrorMessage = "simvol min 3 olmalidir.")]
        [MaxLength(20, ErrorMessage = "simvol max 20 olmalidir.")]
        public string SurName { get; set; }
        [Required(ErrorMessage = "Required")]
        [MinLength(10, ErrorMessage = "simvol min 10 olmalidir.")]
        [MaxLength(30, ErrorMessage = "simvol max 30 olmalidir.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required(ErrorMessage = "Required")]
        [MinLength(3, ErrorMessage = "simvol min 3 olmalidir.")]
        [MaxLength(20, ErrorMessage = "simvol max 20 olmalidir.")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Required")]
        [MinLength(6, ErrorMessage = "simvol min 6 olmalidir.")]
        [MaxLength(20, ErrorMessage = "simvol max 20 olmalidir.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}

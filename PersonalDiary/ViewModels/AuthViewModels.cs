using System.ComponentModel.DataAnnotations;

namespace PersonalDiary.ViewModels
{
    public sealed class LoginViewModel
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Lozinka ne smije imati više od 100 znakova.")]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    public sealed class RegisterViewModel
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        [StringLength(20, MinimumLength = 3,
            ErrorMessage = "Korisničko ime mora imati između 3 i 20 znakova.")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$",
            ErrorMessage = "Korisničko ime smije sadržavati samo slova, brojeve i podvlaku (_).")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Lozinka mora imati najmanje 8 znakova.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).+$",
            ErrorMessage = "Lozinka mora sadržavati malo slovo, veliko slovo, broj i poseban znak.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda lozinke je obavezna.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Lozinke se ne podudaraju.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

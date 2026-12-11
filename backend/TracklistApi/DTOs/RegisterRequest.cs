using System.ComponentModel.DataAnnotations;

namespace TracklistApi.DTOs;

public class RegisterRequest
{
    [Required(ErrorMessage = "A felhasználónév kötelező.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "A felhasználónév 3–30 karakter hosszú lehet.")]
    [RegularExpression(@"^[a-zA-Z0-9_.]+$", ErrorMessage = "A felhasználónév csak betűt, számot, pontot és alulvonást tartalmazhat.")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Az e-mail cím kötelező.")]
    [EmailAddress(ErrorMessage = "Érvénytelen e-mail cím.")]
    [StringLength(255)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "A jelszó kötelező.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A jelszó legalább 8 karakter legyen.")]
    public string Password { get; set; } = null!;
}

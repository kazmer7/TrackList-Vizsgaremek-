using System.ComponentModel.DataAnnotations;

namespace TracklistApi.DTOs;

public class LoginRequest
{
    /// <summary>Username or e-mail address.</summary>
    [Required(ErrorMessage = "A felhasználónév vagy e-mail cím kötelező.")]
    public string UsernameOrEmail { get; set; } = null!;

    [Required(ErrorMessage = "A jelszó kötelező.")]
    public string Password { get; set; } = null!;
}

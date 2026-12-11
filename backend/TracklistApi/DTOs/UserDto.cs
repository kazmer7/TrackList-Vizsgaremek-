namespace TracklistApi.DTOs;

public class UserDto
{
    public uint Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Bio { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string Role { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

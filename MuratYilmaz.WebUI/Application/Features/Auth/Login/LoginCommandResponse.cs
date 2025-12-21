namespace MuratYilmaz.Application.Features.Auth.Login;

public sealed record LoginCommandResponse(
    string? Token = null,
    string? RefreshToken = null,
    DateTime? RefreshTokenExpires = null)
{
    public bool IsSuccessful { get; set; }
}
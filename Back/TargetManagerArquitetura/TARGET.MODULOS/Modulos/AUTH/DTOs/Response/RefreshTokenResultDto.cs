namespace TARGET.MODULOS.Modulos.AUTH.DTOs.Response
{
    public record RefreshTokenResultDto(
    bool Succeeded,
    string? NewAccessToken = null,
    string? NewRefreshToken = null,
    string ErrorMessage = ""
);
}

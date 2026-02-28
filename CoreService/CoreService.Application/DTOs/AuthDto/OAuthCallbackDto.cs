namespace CoreService.Application.DTOs.AuthDto
{
    public class OAuthCallbackDto
    {
        public string Code { get; set; } = default!;   // code from Google redirect
    }

    public class GoogleUserInfoDto
    {
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Sub { get; set; } = default!;    // Google's unique user ID
    }
}
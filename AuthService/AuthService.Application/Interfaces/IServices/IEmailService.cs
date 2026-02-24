namespace AuthService.Application.Interfaces.IServices
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string htmlBody);
    }
}
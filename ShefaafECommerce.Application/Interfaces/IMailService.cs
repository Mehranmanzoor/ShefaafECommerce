namespace ShefaafECommerce.Application.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
        Task SendOrderConfirmationEmailAsync(string to, string orderNumber, decimal total);
        Task SendWelcomeEmailAsync(string to, string firstName);
    }
}

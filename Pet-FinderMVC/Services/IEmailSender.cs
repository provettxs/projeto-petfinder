using System.Threading.Tasks;

namespace petfinder.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
    }
}
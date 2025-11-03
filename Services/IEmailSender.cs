using System.Threading.Tasks;

namespace AfyaEats.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
    }
}
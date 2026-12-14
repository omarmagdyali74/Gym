using Gym.EmailHelper;

namespace Gym.Servicies.Interfaces
{
    public interface IEmailService
    {
         Task SendEmailAsync(Email email);
    }
}

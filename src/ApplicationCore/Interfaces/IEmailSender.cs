using System.Threading.Tasks;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string message);
}

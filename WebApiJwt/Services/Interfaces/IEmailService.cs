using Domain.Dtos;
using MimeKit.Text;

namespace WebApiJwt.Services;

public interface IEmailService
{
    void SendEmail(MessageDto model,TextFormat format);
}
using TechnoCurveCore.DTOs;

namespace TechnoCurveCore.Services {
    public interface IEmailService{
        public Task SendEmail(EmailDTO emailDto);
    }
}

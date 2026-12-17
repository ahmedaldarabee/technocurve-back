using TechnoCurveCore.DTOs;

namespace TechnoCurveCore.Interfaces {
    public interface IAuth {
        public Task<string> Login(LoginDto login);
        public Task<bool> Register(RegisterDTO register);
        public Task SendEmailHandler(SendEmailDTO send);
        public Task<bool> SendResetPasswordEmail(string email);
        public Task<string> ResetPassword(ResetPasswordDto reset);
        public Task<bool> ActivateAccount(ActiveAccountDto account);
    }
}

using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Interfaces {
    public interface IAuth {
        public Task<string> Login(LoginDto login);
        public Task<bool> Register(RegisterDTO register);
        public Task SendEmailHandler(SendEmailDTO send);
        public Task<bool> SendResetPasswordEmail(string email);
        public Task<bool> ResetPassword(ResetPasswordDto reset);
        public Task<bool> ActivateAccount(ActiveAccountDto account);
        public Task<bool> UpdateAddress(string email,Address address);
        public Task<Address> GetUserAddress(string email);
    }
}

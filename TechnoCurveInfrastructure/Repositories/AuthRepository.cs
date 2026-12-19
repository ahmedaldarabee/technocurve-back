using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveCore.Sharing;

namespace TechnoCurveInfrastructure.Repositories {
    public class AuthRepository: IAuth {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IGenerateToken _token;

        public AuthRepository(UserManager<AppUser> userManager,IEmailService emailService,SignInManager<AppUser> signInManager,IGenerateToken token){

            this._userManager = userManager;
            this._signInManager = signInManager;
            this._emailService = emailService;
            this._token = token;
        }

        public async Task<string> Login(LoginDto login){
            var user = await this._userManager.FindByEmailAsync(login.Email);

            if (user == null){
                return null;
            }

            if (!user.EmailConfirmed){
                var verificationCode = await this._userManager.GenerateEmailConfirmationTokenAsync(user);
                
                //this part is true about preparing data !
                var send = new SendEmailDTO(){
                    email = user.Email!,
                    code = verificationCode,
                    component = "active",
                    message = $"Hello {user.UserName}, Please click to verify your email!",
                    subject = "Email Verification"
                };
                //also this part !
                await SendEmailHandler(send);
                return null;
            }

            //here, it will check if entered password as a comparing with hashed password in db if be corrected or not !
            var loginResult = await this._signInManager.CheckPasswordSignInAsync(user, login.Password, true);

            if (!loginResult.Succeeded){
                return null;
            }

            var JWTToken = this._token.GetAndCreateToken(user);
            return JWTToken;
        }
        public async Task<bool> Register(RegisterDTO register){

            var isUserExist = await this._userManager.FindByEmailAsync(register.Email);

            if (isUserExist != null) //that mean sending user is exist!
                return false;

            //why here that return null?
            AppUser user = new(){
                Email = register.Email,
                UserName = register.UserName,
                DisplayName = register.DisplayName
            };
            //also here that return null?
            var createdUser = await this._userManager.CreateAsync(user, register.Password);

            if (!createdUser.Succeeded){
                
                return false;
            }

            var verificationCode = await this._userManager.GenerateEmailConfirmationTokenAsync(user);

            var send = new SendEmailDTO(){
                email = user.Email,
                code = verificationCode,
                component = "active",
                message = $"Hello {user.UserName}, Please click to verify your email!",
                subject = "Email Verification"
            };
            
            await SendEmailHandler(send);
            return true;
        }
        public async Task SendEmailHandler(SendEmailDTO send){
            var emailContent = EmailBody.SendEmail(send.email, send.code, send.component, send.message);//Handling HTML Email Format
            var email = new EmailDTO( send.email,send.subject, emailContent);

            await this._emailService.SendEmail(email);
        }
        public async Task<bool> SendResetPasswordEmail(string email){
            var user = await this._userManager.FindByEmailAsync(email!);

            if (user is null) 
                return false;

            var verificationCode = await this._userManager.GenerateEmailConfirmationTokenAsync(user);

            var send = new SendEmailDTO(){
                email = user.Email!,
                code = verificationCode,
                component = "active",
                message = $"Hello {user.UserName}, click here to reset your password",
                subject = "Reset Password"
            };

            await SendEmailHandler(send);
            return true;
        }
        public async Task<string> ResetPassword(ResetPasswordDto reset) {

            var user = await this._userManager.FindByEmailAsync(reset.Email);

            if (user is null) return null;

            var resetResult = await this._userManager.ResetPasswordAsync(user, reset.Token, reset.Password);

            if (!resetResult.Succeeded){
                return "Oops, something went wrong about reset your password, please try again latter!";
            }

            return "password reset successfully!";

        }
        public async Task<bool> ActivateAccount(ActiveAccountDto account){

            var user = await this._userManager.FindByEmailAsync(account.Email!);
            if (user is null)
                return false;

            //if email that be confirmed so it will be activated!
            var active = await this._userManager.ConfirmEmailAsync(user,account.Email);

            if (!active.Succeeded) 
                return false;

            var verificationCode = await this._userManager.GenerateEmailConfirmationTokenAsync(user);

            var send = new SendEmailDTO(){
                email = user.Email!,
                code = verificationCode,
                component = "active",
                message = $"Hello {user.UserName}, click here to activate your account!",
                subject = "Account Activation"
            };
            
            await SendEmailHandler(send);
            return true;
        }
    }
}

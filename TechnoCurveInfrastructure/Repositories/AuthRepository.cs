using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveCore.Sharing;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories {
    public class AuthRepository: IAuth {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IGenerateToken _token;
        private readonly AppDbContext _context; 

        public AuthRepository(
            UserManager<AppUser> userManager,
            IEmailService emailService,
            SignInManager<AppUser> signInManager,
            IGenerateToken token, AppDbContext context){

            this._userManager = userManager;
            this._signInManager = signInManager;
            this._emailService = emailService;
            this._token = token;
            this._context = context;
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
                    subject = "Email Verification",
                    description = "verify email"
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

            var isEmailExist = await this._userManager.FindByEmailAsync(register.Email);
            var isUserNameExist = await this._userManager.FindByEmailAsync(register.Email);

            if (isEmailExist != null) //that mean sending email is exist!
                return false;

            if (isUserNameExist != null) //that mean sending username is exist!
                return false;

            //why here that return null?
            var user = new AppUser(){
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
                message = $"Hi {user.UserName}, Welcome in our technology gateway.",
                subject = "Email Verification",
                description = "verify email"
            };
            
            await SendEmailHandler(send);
            return true;
        }
        public async Task SendEmailHandler(SendEmailDTO send){
            var emailContent = EmailBody.SendEmail(send.email, send.code, send.component, send.message, send.description);//Handling HTML Email Format
            var email = new EmailDTO( send.email,send.subject, emailContent);

            await this._emailService.SendEmail(email);
        }
        public async Task<bool> SendResetPasswordEmail(string email){
            var user = await this._userManager.FindByEmailAsync(email!);

            if (user == null){
                return false;
            }

            var resetCode = await this._userManager.GeneratePasswordResetTokenAsync(user);

            var send = new SendEmailDTO(){
                email = user.Email!,
                code = resetCode,
                component = "reset-password",
                message = $"Hi {user.UserName}, click in the next button to reset your password",
                subject = "Reset Password",
                description = "Reset your password"
            };

            await SendEmailHandler(send);
            return true;
        }
        public async Task<bool> ResetPassword(ResetPasswordDto reset) {

            var user = await this._userManager.FindByEmailAsync(reset.Email);

            if (user is null) return false;

            var resetResult = await this._userManager.ResetPasswordAsync(user, reset.Token, reset.Password);

            if (resetResult.Succeeded == false){
                return false;
            }

            return true;

        }
        public async Task<bool> ActivateAccount(ActiveAccountDto account){

            var user = await this._userManager.FindByEmailAsync(account.Email!);
            
            if (user is null || user.EmailConfirmed){
                return false;
            }
            //that mean: if user that confirmed own email, stop and do not generate a new email! you can do login directly! [user]
            //also it will check if sender token is valid or expired [account.Token!] 
            var result = await _userManager.ConfirmEmailAsync(user, account.Token!);

            if (result.Succeeded)
                return true;
            
            var activationCode = await this._userManager.GenerateEmailConfirmationTokenAsync(user);            

            var send = new SendEmailDTO(){
                email = user.Email!,
                code = activationCode,
                component = "active",
                message = $"Hi {user.UserName}, please activate your account!",
                subject = "Account Activation",
                description = "active your account"
            };
            
            await SendEmailHandler(send);
            return true;
        }

        public async Task<bool> UpdateAddress(string email, Address address){

            var user = await this._userManager.FindByEmailAsync(email);

            if (user is null) 
                return false;

            var userAddressInfo =
            await this._context.Addresses.AsNoTracking().FirstOrDefaultAsync(info => info.AppUserId == user.Id);

            if(userAddressInfo is null){
                // if info does not exist, we want to create new address info to this user.
                address.AppUserId = user.Id;
                await this._context.Addresses.AddAsync(address);
            }
            else{
                //we want to update address info for this user.
                // Entry() accesses the entity's tracking state in EF Core.
                // Setting it to Detached stops tracking to avoid conflicts when two instances share the same key.
                this._context.Entry(userAddressInfo).State = EntityState.Detached;
                address.Id = userAddressInfo.Id;
                address.AppUserId = userAddressInfo.AppUserId;
                this._context.Addresses.Update(address);
            }
            await this._context.SaveChangesAsync();
            return true;
        }

        public async Task<Address> GetUserAddress(string email){
            var user = await this._userManager.FindByEmailAsync(email);

            if(user == null){
                return null;
            }

            var address = await this._context.Addresses.FirstOrDefaultAsync(info => info.AppUserId == user.Id);

            if(address == null){
                return null;
            }

            return address;
        }
    }
}

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers {

    public class AccountController : BaseController{
        private readonly ILogger<AccountController> _logger;
        public AccountController(IUnitOfWork work, ILogger<AccountController> logger, IMapper mapper) : base(work, logger, mapper){
             this._logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO register){
            try {

                if (register == null)
                    return BadRequest("Oops, please send corrected user data");

                if (string.IsNullOrWhiteSpace(register.Email))
                    return BadRequest("Oops, something went wrong about your email");

                if (string.IsNullOrWhiteSpace(register.UserName) || string.IsNullOrWhiteSpace(register.Password))
                    return BadRequest("Oops, something went wrong about your name or password");

                var IsRegistered = await this.Work.Auth.Register(register);

                if(!IsRegistered)
                    return BadRequest("Oops, something went wrong about register you data");

                return Ok(new {message= $"{register.Email} is registered successfully."});
            }
            catch (Exception ex){
                this._logger.LogError($"Register Operations Wrong {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login){
            try {

                if (login == null)
                    return BadRequest("Oops, please send corrected user data");

                if (string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
                    return BadRequest("Oops, something went wrong about your name or password");

                var Token = await this.Work.Auth.Login(login);

                if (Token == null)
                    return BadRequest("Oops, something went wrong about logged in.");

                //Why this part?
                Response.Cookies.Append("token", Token, new CookieOptions {
                    //what mean next properties?
                    Secure = true,
                    HttpOnly = true,
                    Domain = "localhost",
                    Expires = DateTime.UtcNow.AddMinutes(10),
                    IsEssential = true,
                    SameSite = SameSiteMode.Strict
                });

                return Ok(Token);
            }
            catch (Exception ex)
            {
                this._logger.LogError($"Logged In Operations Wrong {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("active-account")]
        public async Task<IActionResult> AccountActivation(ActiveAccountDto account){
            try {
                if(account == null)
                    return BadRequest("please send corrected data");

                if (string.IsNullOrWhiteSpace(account.Email) || string.IsNullOrWhiteSpace(account.Token)) 
                    return BadRequest("please send corrected data");

                var isActivated = await this.Work.Auth.ActivateAccount(account);

                if (!isActivated)
                    return BadRequest("Oops, something went wrong about account activation!");

                return Ok("account activated done, check your email!");
            }catch(Exception ex){
                this._logger.LogError($"Activation Account Error: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("password-reset")]
        public async Task<IActionResult> ResetPasswordEmail(string email) {
            try{

                if (string.IsNullOrWhiteSpace(email))
                    return BadRequest("please send corrected email");

                var isEmailSent = await this.Work.Auth.SendResetPasswordEmail(email);

                if (!isEmailSent)
                    return BadRequest("Oops, something went wrong about reset password!");

                return Ok("password reset done, check your email!");
            }
            catch (Exception ex) {
                this._logger.LogError($"Reset Password Error: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }
    }
}

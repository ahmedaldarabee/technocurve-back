using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using System.Security.Claims;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;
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
                    return BadRequest("Oops, try to check your email to verify it.");

                //to store JWT Token into cookies by default
                Response.Cookies.Append("token", Token, new CookieOptions{
                    Secure = true,
                    HttpOnly = true,
                    Domain = "localhost",
                    Expires = DateTime.UtcNow.AddMinutes(10),
                    IsEssential = true,
                    SameSite = SameSiteMode.Strict
                });

                return Ok(new { message = "logged in successfully" });
            }
            catch (Exception ex){
                this._logger.LogError($"Logged In Operations Wrong {ex.Message}");
                throw;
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

                if (isActivated == false)
                    return BadRequest("Oops, something went wrong about account activation!");

                return Ok(new { message = "Account is activated" });
            }
            catch(Exception ex){
                this._logger.LogError($"Activation Account Error: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("forget-password")]
        public async Task<IActionResult> ForgetPasswordEmail(ForgetPasswordDto forgetDto) {
            try{

                if (string.IsNullOrWhiteSpace(forgetDto.Email))
                    return BadRequest("please send corrected email");

                var isEmailSent = await this.Work.Auth.SendResetPasswordEmail(forgetDto.Email);

                if (isEmailSent == false)
                    return BadRequest("Oops, sender user does not exist!");

                return Ok(new {message= "password reset successfully, check your email!" });
            }
            catch (Exception ex) {
                this._logger.LogError($"Reset Password Error: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }
        
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPasswordEmail(ResetPasswordDto resetDto)
        {
            try {
                if (string.IsNullOrWhiteSpace(resetDto.Password))
                    return BadRequest("please send corrected password");
                
                if (string.IsNullOrWhiteSpace(resetDto.Token))
                    return BadRequest("please send corrected token");

                if (string.IsNullOrWhiteSpace(resetDto.Email))
                    return BadRequest("please send corrected email");

                var isEmailSent = await this.Work.Auth.ResetPassword(resetDto);

                if (isEmailSent == false)
                    return BadRequest("Oops, sender user does not exist!");

                return Ok(new {message= "password reset successfully, check your email!" });
            }
            catch (Exception ex)
            {
                this._logger.LogError($"Reset Password Error: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        [HttpPut("update-address")]
        public async Task<IActionResult> UpdateAddress(ShippingAddressDTO address)
        {

            if (!ModelState.IsValid){
                return BadRequest("Oops, send add required address data");
            }

            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(email)){
                return BadRequest("Oops, something wrong about user email info.");
            }

            var mappedAddress = this._mapper.Map<Address>(address);

            var isUpdated = await this.Work.Auth.UpdateAddress(email, mappedAddress);

            if(isUpdated == false){
                return BadRequest("Oops, something wrong about update address info.");
            }

            return Ok(new {message="updated / created address successfully"});
        }

        [HttpGet("user-address")]
        public async Task<IActionResult> GetUserAddressInfo(){

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(userEmail)){
                return BadRequest("Oops, you must send corrected email.");
            }

            var address = await this.Work.Auth.GetUserAddress(userEmail);

            if(address == null){
                return NotFound("Oops, user not found!");
            }

            var mappedAddress = this._mapper.Map<ShippingAddressDTO>(address); // actually mapping operation

            return Ok(mappedAddress);
        }

    }
}

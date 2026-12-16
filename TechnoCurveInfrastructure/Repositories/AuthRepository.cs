using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using Isopoh.Cryptography.Argon2;
using System.Text;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;

namespace TechnoCurveInfrastructure.Repositories {
    public class AuthRepository: IAuth {
        private readonly UserManager<AppUser> _userManager;
        public AuthRepository(UserManager<AppUser> userManager){
            this._userManager = userManager;
        }

        public async Task<string> Register(RegisterDTO register){

            if (register is null) return null;
            if (string.IsNullOrWhiteSpace(register.Password)) return null;

            var isUserExist = await this._userManager.FindByEmailAsync(register.Email);

            if (isUserExist is not null)
                return "Oops, this user already exist!";

            AppUser user = new(){
                Email = register.Email,
                UserName = register.UserName
            };

            var hashedPassword = PasswordHashing(register.Password);

            var createdUser = await this._userManager.CreateAsync(user, hashedPassword);

            if (!createdUser.Succeeded) 
                return "Oops, something went wrong about creating user!";

            return "created user successfully";
        }

        private static string PasswordHashing(string password){
            byte[] salt = new byte[16]; // 16 * 8 = 128 bit
            RandomNumberGenerator.Fill(salt);
            string hashedPassword = DoArgonHashing(password, salt);
            return hashedPassword;
        }
        public static string DoArgonHashing(string password, byte[] salt)
        {
            try
            {
                var config = new Argon2Config {
                    //HybridAddressing: is the best and most common way for better memory consuming
                    Type = Argon2Type.HybridAddressing,

                    //[ Nineteen ] stable argon algorithm version
                    Version = Argon2Version.Nineteen,

                    //iteration time of mixing password with exist salt to generate strong hashed result and difficulty suggest it 
                    TimeCost = 4,

                    //[ Strong Section ] memory size consuming to create hashed password, where here it will take 128 megabytes
                    MemoryCost = 128 * 1024,

                    //Parallelism Part both : [ Lanes and Threads ]
                    //Note: Must have same value 2 - 2 or 1 - 1 [ Recommended way ] for both Lanes and Threads and not difference!
                    //Lanes: as size or lines within the RAM
                    //Threads [ Executer ]: as number of threads that used by using CPU
                    Lanes = 1,
                    Threads = 1,

                    // here main password as bytes and main salt
                    Password = Encoding.UTF8.GetBytes(password),
                    Salt = salt,

                    HashLength = 32 // 256-bit hash output
                };
                string HashedPassword = Argon2.Hash(config);
                return HashedPassword;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}

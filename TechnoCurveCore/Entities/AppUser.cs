using Microsoft.AspNetCore.Identity;

namespace TechnoCurveCore.Entities {
    public class AppUser : IdentityUser {
        //also that have more property from IdentityUser !
        public string DisplayName { get; set; }
        public Address Address { get; set; }
    }
}


using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Services {
    public interface IGenerateToken {
        string GetAndCreateToken(AppUser user);
    }
}

using Microsoft.AspNetCore.Http;

namespace TechnoCurveCore.Services {
    public interface IImageManagementService {
        public Task<List<string>> AddImageAsync(IFormFileCollection files, string nameOFFolder);
        public void DeleteImage(string src);
    }
}

namespace TechnoCurveCore.Services {
    public interface IStoreService {
        public Task<string> GetStoreFAQInfoAsync(string query);

    }
}

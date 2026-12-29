namespace TechnoCurveCore.Interfaces {
    public interface IAIHandler{

        Task<string> UserQueryHandlingAsync(string userQuery);

    }
}

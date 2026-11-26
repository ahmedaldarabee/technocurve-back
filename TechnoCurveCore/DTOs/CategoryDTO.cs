namespace TechnoCurveCore.DTOs {
    public record CategoryDTO(string Name, string Description);
    public record CategoryUpdateDTO(int Id, string Name, string Description);

}

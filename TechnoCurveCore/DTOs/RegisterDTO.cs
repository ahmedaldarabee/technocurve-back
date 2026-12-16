namespace TechnoCurveCore.DTOs {
    public record RegisterDTO {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

    }
}

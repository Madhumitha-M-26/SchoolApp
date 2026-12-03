public class Course { public int Id { get; set; } public string Title { get; set; } = ""; public string? Description { get; set; } }
public class User { public int Id { get; set; } public string Name { get; set; } = ""; public DateTime Dob { get; set; }
  public string Designation { get; set; } = ""; public string Email { get; set; } = ""; public string PasswordHash { get; set; } = ""; }
public record RegisterDto(string Name, DateTime Dob, string Designation, string Email, string Password);
public record LoginDto(string Email, string Password);

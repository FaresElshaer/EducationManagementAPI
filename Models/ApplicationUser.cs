namespace ApiTutorials.Models
{
    public enum Roles
    {
        Admin = 1,
        Student = 2,
        Teacher = 3,
        None = 0
    }
    public class ApplicationUser
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int UserAge { get; set; }
        public Roles Role { get; set; }
    }
}

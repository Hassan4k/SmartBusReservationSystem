namespace UserService.DTOs
{
    public class UserDto
    {
        public string Name { get; set; }     // User’s Name
        public string Email { get; set; }    // User’s Email
        // We do NOT include PasswordHash here for security
    }
}
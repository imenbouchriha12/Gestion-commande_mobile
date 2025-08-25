using Microsoft.AspNetCore.Identity;


public class ApplicationUser : IdentityUser
{
    public string IdDevice { get; set; }
    public byte[]? ProfilePicture { get; set; }
}
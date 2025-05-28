using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

[Table("ViewUserData")]
public class UserData
{
    public string? UserName { get; set; }
    public string? Role { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Models;

[Index(nameof(UserName), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string? UserName { get; set; }

    [Required]
    [MaxLength(50)]
    public string? Role { get; set; }

    [Required]
    [MaxLength(150)]
    public string? Email { get; set; }

    [Required]
    [MaxLength(150)]
    public string? Password { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
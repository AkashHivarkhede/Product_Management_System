

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("User")]
public class User
{

    public int Id { get; set; }

    [StringLength(100)]
    [Required(ErrorMessage = "Please enter your name")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
    public string Name { get; set; }

    [StringLength(100)]
    [Required(ErrorMessage = "Please enter your email")]
    [DataType(DataType.EmailAddress)]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; }

    [StringLength(100)]
    [Required(ErrorMessage = "Please enter your password")]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character")]
    public string Password { get; set; }

   
    [Required(ErrorMessage = "Please enter your Date Of Birth")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(10)]
    [Required(ErrorMessage = "Please enter you gender")]
    public string Gender { get; set; }

    [Required(ErrorMessage = "Please enter your address")]
    [Range(1 , 120 , ErrorMessage = "Age must be between 1 to 120")]
    public int? Age { get; set; }

    ICollection<UserRole> UserRoles { get; set; }

    [NotMapped]

    public string RoleName { get; set; }

    // optional : block or unblock user 
    public bool IsActive { get; set; } = true;

}
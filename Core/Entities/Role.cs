

using System.ComponentModel.DataAnnotations.Schema;

[Table("Role")]
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; }

    ICollection<UserRole> UserRoles { get; set; }

}


using System.ComponentModel.DataAnnotations.Schema;

public class Order
{
    public int Id { get; set; }

    [ForeignKey("User")]
    public int UserId { get; set; } 

    public DateTime OrderDate { get; set; } = DateTime.Now;

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = "Pending";

    public User User { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
}
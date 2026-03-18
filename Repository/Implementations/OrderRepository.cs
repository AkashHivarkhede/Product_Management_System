

using Core;
using Microsoft.EntityFrameworkCore;

public class OrderRepository : IOrderRepository
{

    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Order> ManageOrder(string? search, int? pageNumber, int? pageSize, out int totalPages)
    {

        var query = _context.Orders
            .Include(o => o.User)
            .AsQueryable();
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(o => o.User.Name.Contains(search) || o.Status.Contains(search));
        }
        int totalRecords = query.Count();
        totalPages = (int)Math.Ceiling(totalRecords / (double)(pageSize ?? 10));
        return query
            .OrderByDescending(o => o.OrderDate)
            .Skip(((pageNumber ?? 1) - 1) * (pageSize ?? 10))
            .Take(pageSize ?? 10)
            .ToList();
    }
    public void CreateOrder(Order order)
    {
        throw new NotImplementedException();
    }

    public void DeleteOrder(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return _context.Orders.ToList();
    }

    public Order GetOrderById(int id)
    {
        throw new NotImplementedException();
    }

    public void UpdateOrder(Order order)
    {
        throw new NotImplementedException();
    }
}


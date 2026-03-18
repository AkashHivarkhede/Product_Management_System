

public interface IOrderRepository
{
    IEnumerable<Order> GetAllOrders();

    IEnumerable<Order> ManageOrder(string? search, int? pageNumber, int? pageSize, out int totalPages);
    Order GetOrderById(int id);

    void CreateOrder(Order order);

    void UpdateOrder(Order order);

    void DeleteOrder(int id);


}
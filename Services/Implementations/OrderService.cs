

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public void CreateOrder(Order order)
    {
        _orderRepository.CreateOrder(order);
    }

    public void DeleteOrder(int id)
    {
        _orderRepository.DeleteOrder(id);
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return _orderRepository.GetAllOrders();
    }

    public Order GetOrderById(int id)
    {
        return _orderRepository.GetOrderById(id);
    }

    public IEnumerable<Order> ManageOrder(string? search, int? pageNumber, int? pageSize, out int totalPages)
    {
        return _orderRepository.ManageOrder(search, pageNumber, pageSize, out totalPages);
    }

    public void UpdateOrder(Order order)
    {
        _orderRepository.UpdateOrder(order);
    }   
}

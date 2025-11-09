using PR8_Kamenskiy_Primer2.Contracts;

namespace PR8_Kamenskiy_Primer2;

/// <inheritdoc cref="IOrderStorage"/>
public class OrderStorage : IOrderStorage
{
    private readonly List<Order> orders = new();
    
    public void Add(Order order)
        => orders.Add(order);

    public void AddRange(IEnumerable<Order> ordersToAdd)
        => orders.AddRange(ordersToAdd);
    
    public IReadOnlyCollection<Order> GetAll()
        => orders.AsReadOnly();
}
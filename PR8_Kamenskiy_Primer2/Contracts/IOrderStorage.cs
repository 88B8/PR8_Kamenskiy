namespace PR8_Kamenskiy_Primer2.Contracts;

/// <summary>
/// Хранилище <see cref="Order"/>
/// </summary>
public interface IOrderStorage
{
    /// <summary>
    /// Добавить <see cref="Order"/>
    /// </summary>
    public void Add(Order order);

    /// <summary>
    /// Добавляет несколько <see cref="Order"/>
    /// </summary>
    public void AddRange(IEnumerable<Order> ordersToAdd);
    
    /// <summary>
    /// Получить список всех <see cref="Order"/>
    /// </summary>
    public IReadOnlyCollection<Order> GetAll();
}
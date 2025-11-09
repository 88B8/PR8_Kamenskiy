namespace PR8_Kamenskiy_Primer2;

/// <summary>
/// Модель сущности заказа
/// </summary>
public class Order
{
    /// <summary>
    /// Фамилия
    /// </summary>
    public string Surname { get; set; }
    
    /// <summary>
    /// Количество мест в номере
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Комфортность
    /// </summary>
    public string Comfort { get; set; }

    /// <summary>
    /// Конструктор без параметров
    /// </summary>
    public Order()
        : this(OrderConstants.Surname, OrderConstants.Size, OrderConstants.Comfort)
    {
    }

    /// <summary>
    /// Конструктор с одним параметром (фамилия)
    /// </summary>
    public Order(string surname)
        : this(surname, OrderConstants.Size, OrderConstants.Comfort)
    {
    }

    /// <summary>
    /// Конструктор с двумя параметрами (фамилия, количество мест)
    /// </summary>
    public Order(string surname, int size)
        : this(surname, size, OrderConstants.Comfort)
    {
    }

    /// <summary>
    /// Конструктор с тремя параметрами (фамилия, количество мест, комфорт)
    /// </summary>
    public Order(string surname, int size, string comfort)
    {
        Surname = string.IsNullOrWhiteSpace(surname) ? OrderConstants.Surname : surname;
        Size = size <= 0 ? OrderConstants.Size : size;
        Comfort = string.IsNullOrWhiteSpace(comfort) ? OrderConstants.Comfort : comfort;
    }
    
    /// <summary>
    /// Возвращает строковое представление объекта <see cref="Order"/>
    /// </summary>
    public override string ToString()
        => $"{Surname} забронировал {Size} местный номер класса {Comfort}";
}
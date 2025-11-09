namespace PR8_Kamenskiy_Task1_Var2;

/// <summary>
/// Модель сущности машины
/// </summary>
public class Car
{
    /// <summary>
    /// Марка
    /// </summary>
    public string Brand { get; set; } = string.Empty;
    
    /// <summary>
    /// Модель
    /// </summary>
    public string Model { get; set; } = string.Empty;
    
    /// <summary>
    /// Год выпуска
    /// </summary>
    public int Year { get; set; }
    
    /// <summary>
    /// Пробег
    /// </summary>
    public double Mileage { get; set; }
    
    /// <summary>
    /// Возвращает строковое представление объекта <see cref="Car"/>
    /// </summary>
    public override string ToString()
        => $"Марка: {Brand} Модель: {Model} Год выпуска: {Year} Пробег: {Mileage}";
    
    /// <summary>
    /// Возвращает возраст автомобиля
    /// </summary>
    public int GetAge()
        => DateTime.Now.Year - Year;
}
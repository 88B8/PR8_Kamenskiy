namespace PR8_Kamenskiy_Task2_Var2;

/// <summary>
/// Модель сущности тура
/// </summary>
public class Tour
{
    /// <summary>
    /// Страна
    /// </summary>
    public string Country { get; set; } = string.Empty;
    
    /// <summary>
    /// Цена
    /// </summary>
    public decimal Cost { get; set; }
    
    /// <summary>
    /// Количество дней
    /// </summary>
    public int Days { get; set; }
    
    /// <summary>
    /// Метод TourCalc без параметров
    /// Минское море, бесплатно.
    /// </summary>
    public void TourCalc()
    {
        Country = "Минское море";
        Days = 0;
        Cost = 0;
    }

    /// <summary>
    /// Метод TourCalc с одним параметром (страна)
    /// Один день, 900 руб.
    /// </summary>
    public void TourCalc(string country)
    {
        Country = country;
        Days = 1;
        Cost = 900;
    }

    /// <summary>
    /// Метод TourCalc с двумя параметрами (страна, количество дней)
    /// Стоимость = 900 * n.
    /// </summary>
    public void TourCalc(string country, int days)
    {
        Country = country;
        Days = days;
        Cost = 900 * days;
    }
    
    /// <summary>
    /// Возвращает строковое представление объекта <see cref="Tour"/>
    /// </summary>
    public override string ToString()
        => $"Тур: {Country}, продолжительность: {Days} дн., стоимость: {Cost} руб.";
}
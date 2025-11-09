namespace PR8_Kamenskiy_Primer1;

/// <summary>
/// Модель сущности строения
/// </summary>
public class Build
{
    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Площадь
    /// </summary>
    public double Area { get; set; }
    
    /// <summary>
    /// Количество жильцов
    /// </summary>
    public int Kvo { get; set; }
    
    /// <summary>
    /// Этаж
    /// </summary>
    public int Floor { get; set; }

    /// <summary>
    /// ctor
    /// </summary>
    public Build()
    {
        
    }
    
    /// <summary>
    /// ctor
    /// </summary>
    public Build(string name, double area, int kvo, int floor)
    {
        Name = name;
        Area = area;
        Kvo = kvo;
        Floor = floor;
    }

    /// <summary>
    /// Возвращает строковое представление объекта <see cref="Build"/>
    /// </summary>
    public override string ToString()
        => $"В {Floor} этажном доме {Name} с площадью {Area} живет {Kvo} чел, на человека {CalculateAreaForPerson():f2}";
    
    private double CalculateAreaForPerson()
        => Area / Kvo;
}
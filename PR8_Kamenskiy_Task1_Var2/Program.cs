namespace PR8_Kamenskiy_Task1_Var2;

public static class Program
{
    public static void Main()
    {
        var car = new Car
        {
            Brand = "Audi",
            Model = "A3",
            Year = DateTime.Now.AddYears(-3).Year,
            Mileage = 100,
        };

        Console.WriteLine(car);
        Console.WriteLine($"Возраст: {car.GetAge()} года");
    }
}
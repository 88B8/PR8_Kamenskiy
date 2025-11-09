namespace PR8_Kamenskiy_Task2_Var2;

public static class Program
{
    public static void Main()
    {
        var tour = new Tour();

        tour.TourCalc();
        Console.WriteLine(tour);

        tour.TourCalc("Беларусь");
        Console.WriteLine(tour);

        tour.TourCalc("Египет", 7);
        Console.WriteLine(tour);
    }
}
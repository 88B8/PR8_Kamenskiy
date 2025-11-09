using PR8_Kamenskiy_Primer1;

public static class Program
{
    public static void Main()
    {
        var build1 = new Build("Коттедж", 80, 6, 2);
        var build2 = new Build("Пентхаус", 90, 10, 1);

        Console.WriteLine(build1);
        Console.WriteLine(build2);
    }
}
using PR8_Kamenskiy_Primer2.Contracts;

namespace PR8_Kamenskiy_Primer2;

public static class Program
{
    public static void Main()
    {
        var orderStorage = new OrderStorage();
        AddDefaultOrders(orderStorage);
        
        while (true)
        {
            PrintAllOrders(orderStorage);

            Console.Write("Введите фамилию (или Q для выхода): ");
            var surname = Console.ReadLine();

            if (string.Equals(surname, "Q", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Выход из программы...");
                break;
            }

            Console.Write("Введите количество мест: ");
            if (!int.TryParse(Console.ReadLine(), out var size))
            {
                Console.WriteLine("Ошибка: введите число для количества мест.");
                continue;
            }

            Console.Write("Введите комфортность: ");
            var comfort = Console.ReadLine();

            var orderToAdd = new Order(surname!, size, comfort!);
            orderStorage.Add(orderToAdd);

            Console.WriteLine("Новый заказ добавлен.");
            Console.ReadKey();
            Console.Clear();
        }
    }

    private static void PrintAllOrders(IOrderStorage orderStorage)
    {
        var orders = orderStorage.GetAll();

        Console.WriteLine("Заказы:");

        if (orders.Count == 0)
        {
            Console.WriteLine("Заказов нет.");
            return;
        }

        foreach (var order in orders)
        {
            Console.WriteLine(order);
        }
    }

    private static void AddDefaultOrders(IOrderStorage orderStorage)
    {
        orderStorage.AddRange([
            new Order(),
            new Order("Иванов"),
            new Order("Петров", 2),
            new Order("Сидоров", 5, "Люкс")
        ]);
    }
}
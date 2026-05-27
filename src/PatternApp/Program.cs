using PatternApp;

class Program
{
    static void Main()
    {
        // ==================== Задание 1 ====================
        Task1();
        
        // ==================== Задание 2 ====================
        Task2();
        
        // ==================== Задание 3 ====================
        Task3();
        
        // ==================== Задание 4 ====================
        Task4();
    }
    
    // ==================== Задание 1: Паттерн типов ====================
    static void Task1()
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("=== Задание 1: Паттерн типов ===");
        Console.WriteLine(new string('=', 50) + "\n");
        
        Animal[] animals = [
            new Dog { Name = "Шарик", Breed = "Овчарка" },
            new Dog { Name = "Бобик", Breed = "Дворняжка" },
            new Cat { Name = "Мурка", IsIndoor = true },
            new Cat { Name = "Барсик", IsIndoor = false },
            null
        ];
        
        foreach (var animal in animals)
        {
            DescribeAnimal(animal);
        }
    }
    
    static void DescribeAnimal(Animal animal)
    {
        switch (animal)
        {
            case Dog dog:
                Console.WriteLine($"Собака: {dog.Name}, Порода: {dog.Breed}");
                break;
            case Cat cat:
                string type = cat.IsIndoor ? "домашняя" : "уличная";
                Console.WriteLine($"Кошка: {cat.Name}, Тип: {type}");
                break;
            case null:
                Console.WriteLine("Животное не указано (null)");
                break;
            default:
                Console.WriteLine("Неизвестное животное");
                break;
        }
    }
    
    // ==================== Задание 2: Паттерн свойств ====================
    static void Task2()
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("=== Задание 2: Паттерн свойств ===");
        Console.WriteLine(new string('=', 50) + "\n");
        
        Product[] products = [
            new Product { Category = "electronics", Country = "USA", Price = 500 },
            new Product { Category = "electronics", Country = "China", Price = 300 },
            new Product { Category = "food", Country = "Russia", Price = 100 },
            new Product { Category = "clothes", Country = "Italy", Price = 200 },
            null
        ];
        
        foreach (var product in products)
        {
            Console.WriteLine($"Товар: {product?.Category}, {product?.Country}, {product?.Price} руб.");
            Console.WriteLine($"Скидка: {GetDiscount(product)}");
            Console.WriteLine();
        }
    }
    
    static string GetDiscount(Product p) => p switch
    {
        { Category: "electronics", Country: "USA" } => "10% discount",
        { Category: "food", Price: var price } => $"5% discount (скидка {price * 0.05} руб.)",
        { Category: "electronics" } => "7% discount",
        { } => "no discount",
        null => "invalid product"
    };
    
    // ==================== Задание 3: Паттерн кортежей ====================
    static void Task3()
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("=== Задание 3: Паттерн кортежей ===");
        Console.WriteLine(new string('=', 50) + "\n");
        
        var trips = new[]
        {
            ("Москва", "дождь", "утро"),
            ("Москва", "солнечно", "ночь"),
            ("Москва", "солнечно", "день"),
            ("СПб", "снег", "утро"),
            ("Казань", "солнечно", "вечер"),
            ("Новгород", "снег", "ночь")
        };
        
        foreach (var (city, weather, time) in trips)
        {
            Console.WriteLine($"Город: {city}, Погода: {weather}, Время: {time}");
            Console.WriteLine($"Совет: {GetTransport(city, weather, time)}");
            Console.WriteLine();
        }
    }
    
    static string GetTransport(string city, string weather, string time) => (city, weather, time) switch
    {
        ("Москва", "дождь", _) => "Берите такси",
        ("Москва", _, "ночь") => "Метро закрыто, берите такси",
        ("Москва", _, _) => "Можно на метро",
        (_, "снег", _) => "Сложная ситуация, лучше остаться дома",
        _ => "Идите пешком"
    };
    
    // ==================== Задание 4: Паттерны списков ====================
    static void Task4()
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("=== Задание 4: Паттерны списков ===");
        Console.WriteLine(new string('=', 50) + "\n");
        
        int[][] arrays = [
            [1, 2, 3],
            [1, 4, 5],
            [1, 2, 3, 4, 5, 6, 7, 8, 9],
            [5, 6, 7],
            [1, 2, 3, 4],
            [10, 20, 30, 40],
            [1, 2]
        ];
        
        foreach (var arr in arrays)
        {
            Console.Write($"Массив [{string.Join(", ", arr)}] -> ");
            Console.WriteLine(AnalyzeList(arr));
        }
        
        Console.WriteLine("\n=== Проверка массива из 4 элементов ===");
        int[] fourElements = [10, 20, 30, 40];
        if (fourElements is { Length: 4 } && fourElements is [var a, var b, var c, var d])
        {
            Console.WriteLine($"Массив из 4 элементов: {a}, {b}, {c}, {d}");
        }
    }
    
    static string AnalyzeList(int[] numbers) => numbers switch
    {
        [1, 2, 3] => "exact [1,2,3]",
        [1, _, _] when numbers.Length == 3 => "starts with 1 (ровно 3 элемента)",
        [1, .., 9] => "starts with 1 and ends with 9",
        [var first, var second, .., var last] when numbers.Length >= 3 
            => $"first={first}, second={second}, last={last}",
        [var first, var second] => $"two elements: {first}, {second}",
        [] => "empty array",
        _ => "other"
    };
}
class Program
{
    static void Main()
    {
        // Вызов метода
        TuplePatternDemo();
    }
    
    static void TuplePatternDemo()
    {
        Console.WriteLine("=== Паттерны кортежей (Tuple Pattern) ===\n");
        
        Console.WriteLine(GetWelcome("english", "morning"));
        Console.WriteLine(GetWelcome("english", "evening"));
        Console.WriteLine(GetWelcome("german", "morning"));
        Console.WriteLine(GetWelcome("german", "evening"));
        Console.WriteLine(GetWelcome("french", "morning"));
        Console.WriteLine(GetWelcome("french", "evening"));
        Console.WriteLine(GetWelcome("russian", "morning"));
        Console.WriteLine(GetWelcome("russian", "afternoon"));
    }
    
    static string GetWelcome(string lang, string daytime) => (lang, daytime) switch
    {
        ("english", "morning") => "Good morning!",
        ("english", "evening") => "Good evening!",
        ("german", "morning") => "Guten Morgen!",
        ("german", "evening") => "Guten Abend!",
        ("french", "morning") => "Bonjour!",
        ("french", "evening") => "Bonsoir!",
        (_, "morning") => "Доброе утро!",
        (_, "evening") => "Добрый вечер!",
        _ => "Добрый день!"
    };
}
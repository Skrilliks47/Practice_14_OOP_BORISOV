using PatternApp;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Паттерн свойств (Property Pattern) ===\n");
        
        Person user1 = new Person { Name = "John", Language = "english", Status = "user" };
        Person user2 = new Person { Name = "Hans", Language = "german", Status = "admin" };
        Person user3 = new Person { Name = "Pierre", Language = "french", Status = "user" };
        Person user4 = new Person { Name = "Pablo", Language = "spanish", Status = "user" };
        
        Console.WriteLine(SayHello(user1));
        Console.WriteLine(SayHello(user2));
        Console.WriteLine(SayHello(user3));
        Console.WriteLine(SayHello(user4));
        Console.WriteLine(SayHello(null));
        
        Console.WriteLine("\n=== Switch expression ===");
        Console.WriteLine(GetMessage(user1));
        Console.WriteLine(GetMessage(user2));
        Console.WriteLine(GetMessage(user3));
        Console.WriteLine(GetMessage(user4));
        Console.WriteLine(GetMessage(null));
    }
    
    static string SayHello(Person p)
    {
        if (p is Person { Language: "english" })
            return $"Hello, {p.Name}!";
        else if (p is Person { Language: "german", Status: "admin" })
            return $"Hallo, admin {p.Name}!";
        else if (p is Person { Language: "french" })
            return $"Salut, {p.Name}!";
        else if (p is not null)
            return $"Привет, {p.Name}! (язык не определён)";
        else
            return "Объект null";
    }
    
    static string GetMessage(Person p) => p switch
    {
        { Language: "english" } => $"Hello, {p?.Name}!",
        { Language: "german", Status: "admin" } => $"Hallo, admin {p?.Name}!",
        { Language: "french" } => $"Salut, {p?.Name}!",
        { } => $"Привет, {p?.Name}!",
        null => "null"
    };
}
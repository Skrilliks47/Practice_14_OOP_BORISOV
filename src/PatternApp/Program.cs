using PatternApp;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Паттерн типов (Type Pattern) ===\n");
        
        Employee emp1 = new Employee { Name = "Иван" };
        Employee emp2 = new Manager { Name = "Анна", IsOnVacation = false };
        Employee emp3 = new Manager { Name = "Ольга", IsOnVacation = true };
        
        UseEmployee(emp1);
        UseEmployee(emp2);
        UseEmployee(emp3);
        
        // Constant pattern
        Console.WriteLine("\n=== Constant pattern ===");
        CheckNumber(5);
        CheckNumber(0);
        CheckNumber(-3);
        
        // Null check
        Console.WriteLine("\n=== Null check ===");
        Employee emp4 = null;
        UseEmployee(emp4);
        
        // Switch with when
        Console.WriteLine("\n=== Switch with when ===");
        ProcessManager(emp2);
        ProcessManager(emp3);
    }
    
    static void UseEmployee(Employee emp)
    {
        // type pattern
        if (emp is Manager manager && !manager.IsOnVacation)
        {
            Console.WriteLine($"{manager.Name} - менеджер, не в отпуске");
            manager.HoldMeeting();
        }
        else if (emp is Employee employee)
        {
            Console.WriteLine($"{employee.Name} - обычный сотрудник");
            employee.Work();
        }
        else
        {
            Console.WriteLine("Объект null");
        }
    }
    
    static void CheckNumber(int number)
    {
        // constant pattern
        if (number is 0)
        {
            Console.WriteLine("Число равно нулю");
        }
        else if (number > 0)
        {
            Console.WriteLine($"Число {number} положительное");
        }
        else
        {
            Console.WriteLine($"Число {number} отрицательное");
        }
    }
    
    static void ProcessManager(Employee emp)
    {
        switch (emp)
        {
            case Manager m when !m.IsOnVacation:
                Console.WriteLine($"{m.Name} работает");
                m.HoldMeeting();
                break;
            case Manager m when m.IsOnVacation:
                Console.WriteLine($"{m.Name} в отпуске");
                break;
            default:
                Console.WriteLine("Не менеджер");
                break;
        }
    }
}
namespace PatternApp
{
    public class Employee
    {
        public string Name { get; set; }
        public virtual void Work()
        {
            Console.WriteLine($"{Name} работает");
        }
    }

    public class Manager : Employee
    {
        public bool IsOnVacation { get; set; }
        
        public override void Work()
        {
            Console.WriteLine($"{Name} управляет командой");
        }
        
        public void HoldMeeting()
        {
            Console.WriteLine($"{Name} проводит собрание");
        }
    }
}
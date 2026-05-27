class Program
{
    static void Main()
    {
        Console.WriteLine("=== Паттерны списков (List Pattern) ===\n");
        
        int[] arr1 = [1, 2, 3, 4, 5];
        int[] arr2 = [1, 2, 3];
        int[] arr3 = [1, 2];
        int[] arr4 = [2, 3, 5];
        int[] arr5 = [2, 4, 6];
        int[] arr6 = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        int[] arr7 = [];
        
        Console.WriteLine($"Array [1,2,3,4,5] -> {GetNumber(arr1)}");
        Console.WriteLine($"Array [1,2,3] -> {GetNumber(arr2)}");
        Console.WriteLine($"Array [1,2] -> {GetNumber(arr3)}");
        Console.WriteLine($"Array [2,3,5] -> {GetNumber(arr4)}");
        Console.WriteLine($"Array [2,4,6] -> {GetNumber(arr5)}");
        Console.WriteLine($"Array [1,2,3,4,5,6,7,8,9] -> {GetNumber(arr6)}");
        Console.WriteLine($"Array [] -> {GetNumber(arr7)}");
        
        Console.WriteLine("\n=== Получение элементов в переменные ===");
        Console.WriteLine(GetData([1, 2, 3]));
        Console.WriteLine(GetData([2, 4, 6, 8]));
        Console.WriteLine(GetData([1, 2]));
    }
    
    static int GetNumber(int[] values) => values switch
    {
        [1, 2, 3, 4, 5] => 1,
        [1, 2, 3] => 2,
        [1, 2] => 3,
        [2, _, 5] => 4,
        [2, _, _] => 5,
        [_, _, 5] => 6,
        [1, .., 9] => 7,
        [_, .., _] => 8,
        [] => 9,
        _ => 10
    };
    
    static string GetData(int[] values) => values switch
    {
        [var first, var second, .., var last] when values.Length >= 3 
            => $"First: {first}, Second: {second}, Last: {last}",
        [var first, var second] => $"Only two elements: {first}, {second}",
        _ => "Array has less than 2 elements"
    };
}
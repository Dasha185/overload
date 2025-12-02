using System;

partial class Program
{
    static int[] CreateArray(int start, int count)
    {
        int[] arr = new int[count];
        arr[0] = start;
        
        for (int i = 1; i < count; i++)
            arr[i] = arr[i - 1] * 2;
            
        return arr;
    }

    static char[] CreateArray(char symbol, int count)
    {
        char[] arr = new char[count];
        
        for (int i = 0; i < count; i++)
            arr[i] = symbol;
            
        return arr;
    }

    static void Main()
    {
        Console.Write("Введите данные: ");
        string input = Console.ReadLine();
        
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        if (parts.Length != 2)
        {
            Console.WriteLine("Ошибка: нужно ввести два значения");
            return;
        }
        
        // Пробуем разобрать как два числа
        if (int.TryParse(parts[0], out int num1) && int.TryParse(parts[1], out int num2))
        {
            int[] result = CreateArray(num1, num2);
            Console.WriteLine("Целочисленный массив: " + string.Join(",", result));
        }
        // Пробуем разобрать как символ и число
        else if (parts[0].Length == 1 && int.TryParse(parts[1], out int count))
        {
            char[] result = CreateArray(parts[0][0], count);
            Console.WriteLine("Символьный массив: " + string.Join(",", result));
        }
        else
        {
            Console.WriteLine("Ошибка: неверный формат ввода");
        }
    }
}
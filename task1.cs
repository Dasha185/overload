using System;

partial class Program
{
 
    public static int[] GetSequence(int a, int b)
    {
        int length = Math.Abs(a - b) + 1;
        int[] result = new int[length];
        
        int min = Math.Min(a , b) ;
        
        for (int i = 0; i < length; i++)
        {
            result[i] = min + i;
        }
        
        return result;
    }

   
    public static char[] GetSequence(char start, char end)
    {
        int length = Math.Abs(end - start) + 1;
        char[] result = new char[length];
        
       int min = Math.Min(start , end) ;
        
        for (int i = 0; i < length; i++)
        {
            result[i] = (char)(min + i);
        }
        
        return result;
    }


    public static void PrintArray(int[] array)
    {
        Console.Write("[ ");
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);
            if (i < array.Length - 1) Console.Write(", ");
        }
        Console.WriteLine(" ]");
    }


    public static void PrintArray(char[] array)
    {
        Console.Write("[ ");
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write($"'{array[i]}'");
            if (i < array.Length - 1) Console.Write(", ");
        }
        Console.WriteLine(" ]");
    }

     static void Main()
    {
         Console.WriteLine("Введите два значения через пробел:");
    string[] parts = Console.ReadLine()?.Split(' ');
    
    if ( parts.Length < 2)
    {
        Console.WriteLine("необходимо ввести два значения через пробел");
        return;
    }
    
    // Проверяем тип данных и выполняем соответствующий метод
    if (int.TryParse(parts[0], out int a) && int.TryParse(parts[1], out int b))
    {
int[] result = GetSequence(a, b);
        Console.Write($"CreateSequence({a}, {b}) = ");
        PrintArray(result);
    }
    else if (parts[0].Length == 1 && parts[1].Length == 1)
    {
        char[] result = GetSequence(parts[0][0], parts[1][0]);
        Console.Write($"CreateSequence('{parts[0][0]}', '{parts[1][0]}') = ");
        PrintArray(result);
    }
    else
    {
        Console.WriteLine("некорректный ввод");
    }
    }
}
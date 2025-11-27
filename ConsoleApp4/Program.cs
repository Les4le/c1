using System;
using System.Text.RegularExpressions;

namespace ConsoleApp4



{
    internal class Program
    {
        static void Main(string[] args)
        {
            // # 1

            //int[,] arr = new int[5, 5];
            //Random rnd = new Random();


            //for (int i = 0; i < 5; i++)
            //    for (int j = 0; j < 5; j++)
            //        arr[i, j] = rnd.Next(-100, 101);

            //Console.WriteLine("Масив:");
            //foreach (var v in arr)
            //    Console.Write(v + " ");
            //Console.WriteLine();

            //int min = arr[0, 0], max = arr[0, 0];
            //int minIndex = 0, maxIndex = 0;

            //int index = 0;
            //foreach (var v in arr)
            //{
            //    if (v < min) { min = v; minIndex = index; }
            //    if (v > max) { max = v; maxIndex = index; }
            //    index++;
            //}

            //int start = Math.Min(minIndex, maxIndex);
            //int end = Math.Max(minIndex, maxIndex);

            //int sum = 0;
            //for (int i = start + 1; i < end; i++)
            //{
            //    int row = i / 5;
            //    int col = i % 5;
            //    sum += arr[row, col];
            //}

            //Console.WriteLine($"Мінімум: {min}, максимум: {max}");
            //Console.WriteLine($"Сума між ними: {sum}");

            // # 2

            //Console.Write("Введіть вираз: ");
            //string input = Console.ReadLine().Replace(" ", "");

            //int result = 0;
            //int currentNumber = 0;
            //char lastOp = '+';

            //foreach (char c in input + "+")
            //{
            //    if (char.IsDigit(c))
            //    {
            //        currentNumber = currentNumber * 10 + (c - '0');
            //    }
            //    else if (c == '+' || c == '-')
            //    {
            //        if (lastOp == '+') result += currentNumber;
            //        else result -= currentNumber;

            //        currentNumber = 0;
            //        lastOp = c;
            //    }
            //}

            //Console.WriteLine("Результат: " + result);

            // # 3

//            string text = @"To be, or not to be, that is the question,
//Whether 'tis nobler in the mind to suffer
//The slings and arrows of outrageous fortune,
//Or to take arms against a sea of troubles,
//And by opposing end them? To die: to sleep;
//No more; and by a sleep to say we end
//The heart-ache and the thousand natural shocks
//That flesh is heir to, 'tis a consummation
//Devoutly to be wish'd. To die, to sleep";

//            string badWord = "die";

//            string pattern = $@"\b{badWord}\b";
//            int count = Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;

//            string replaced = Regex.Replace(text, pattern, m => new string('*', badWord.Length), RegexOptions.IgnoreCase);

//            Console.WriteLine(replaced);
//            Console.WriteLine($"\nСтатистика:\n{count} заміни слова {badWord}.");
        }
    }
}

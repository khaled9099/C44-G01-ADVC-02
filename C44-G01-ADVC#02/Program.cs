using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment13Tasks
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Assignment Tasks Menu ===");
                Console.WriteLine("1. Check Even or Odd");
                Console.WriteLine("2. Factorial");
                Console.WriteLine("3. Palindrome Check");
                Console.WriteLine("4. Reverse String");
                Console.WriteLine("5. Largest in Array");
                Console.WriteLine("6. Sort Array");
                Console.WriteLine("7. Count Vowels");
                Console.WriteLine("8. Fibonacci Series");
                Console.WriteLine("9. Balanced Brackets");
                Console.WriteLine("10. Remove Duplicates");
                Console.WriteLine("11. Sum of Digits");
                Console.WriteLine("12. Celsius to Fahrenheit");
                Console.WriteLine("13. Prime Numbers in Range");
                Console.WriteLine("0. Exit");
                Console.Write("Choose task: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1": EvenOrOdd(); break;
                    case "2": Factorial(); break;
                    case "3": Palindrome(); break;
                    case "4": ReverseString(); break;
                    case "5": LargestInArray(); break;
                    case "6": SortArray(); break;
                    case "7": CountVowels(); break;
                    case "8": Fibonacci(); break;
                    case "9": BalancedBrackets(); break;
                    case "10": RemoveDuplicates(); break;
                    case "11": SumOfDigits(); break;
                    case "12": CelsiusToFahrenheit(); break;
                    case "13": PrimeInRange(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }

                Console.WriteLine("\nPress Enter to return to menu...");
                Console.ReadLine();
            }
        }

        #region Task 1: 
        static void EvenOrOdd()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine(num % 2 == 0 ? "Even" : "Odd");
        }
        #endregion

        #region Task 2:
        static void Factorial()
        {
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            long result = 1;
            for (int i = 2; i <= n; i++) result *= i;
            Console.WriteLine($"Factorial: {result}");
        }
        #endregion

        #region Task 3: 
        static void Palindrome()
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();
            string reversed = new string(input.Reverse().ToArray());
            Console.WriteLine(input == reversed ? "Palindrome" : "Not a palindrome");
        }
        #endregion

        #region Task 4: Reverse String
        static void ReverseString()
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();
            Console.WriteLine($"Reversed: {new string(input.Reverse().ToArray())}");
        }
        #endregion

        #region Task 5:
        static void LargestInArray()
        {
            Console.Write("Enter numbers separated by commas: ");
            int[] arr = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
            Console.WriteLine($"Largest: {arr.Max()}");
        }
        #endregion

       
#region Task 6: 
        static void SortArray()
        {
            Console.Write("Enter numbers separated by commas: ");
            int[] arr = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
            Array.Sort(arr);
            Console.WriteLine($"Sorted: {string.Join(", ", arr)}");
        }
        #endregion

        #region Task 7: Count Vowels
        static void CountVowels()
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine().ToLower();
            int count = input.Count(c => "aeiou".Contains(c));
            Console.WriteLine($"Vowel count: {count}");
        }
        #endregion

        #region Task 8:
        static void Fibonacci()
        {
            Console.Write("Enter number of terms: ");
            int n = int.Parse(Console.ReadLine());
            int a = 0, b = 1;
            Console.Write("Series: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
        }
        #endregion

        #region Task 9: 
        static void BalancedBrackets()
        {
            Console.Write("Enter brackets string: ");
            string input = Console.ReadLine();
            Stack<char> stack = new Stack<char>();
            Dictionary<char, char> pairs = new Dictionary<char, char> { { ')', '(' }, { ']', '[' }, { '}', '{' } };

            foreach (char ch in input)
            {
                if (pairs.ContainsValue(ch)) stack.Push(ch);
                else if (pairs.ContainsKey(ch))
                {
                    if (stack.Count == 0 || stack.Pop() != pairs[ch])
                    {
                        Console.WriteLine("Not Balanced");
                        return;
                    }
                }
            }

            Console.WriteLine(stack.Count == 0 ? "Balanced" : "Not Balanced");
        }
        #endregion

        #region Task 10:
        static void RemoveDuplicates()
        {
            Console.Write("Enter numbers separated by commas: ");
            int[] arr = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
            int[] unique = arr.Distinct().ToArray();
            Console.WriteLine($"Unique: {string.Join(", ", unique)}");
        }
        #endregion

        #region Task 11: 
        static void SumOfDigits()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            int sum = 0;
            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            Console.WriteLine($"Sum of digits: {sum}");
        }
        #endregion

        #region Task 12:
        static void CelsiusToFahrenheit()
        {
            Console.Write("Enter Celsius: ");
            double c = double.Parse(Console.ReadLine());
            double f = (c * 9 / 5) + 32;
            Console.WriteLine($"Fahrenheit: {f}");
        }
        #endregion

        #region Task 13: 
        static void PrimeInRange()
        {
            Console.Write("Enter start: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Enter end: ");
            int end = int.Parse(Console.ReadLine());

            Console.Write("Primes: ");
            for (int i = start; i <= end; i++)
            {
                if (IsPrime(i)) Console.Write(i + " ");
            }
        }

        static bool IsPrime(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
                if (num % i == 0) return false;
            return true;
        }
        #endregion
    }
}
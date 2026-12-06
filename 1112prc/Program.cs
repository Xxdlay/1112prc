using System;
using System.Linq;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.WriteLine("=== Task 1 ===");
            int[] numbers = { 14, 7, 21, 8, 16, 3, 28, 11, 24, 5, 49, 32 };

            var allNumbers = from n in numbers select n;
            PrintCollection("All numbers:", allNumbers);

            var evenNumbers = numbers.Where(n => n % 2 == 0);
            PrintCollection("Even numbers:", evenNumbers);

            var oddNumbers = numbers.Where(n => n % 2 != 0);
            PrintCollection("Odd numbers:", oddNumbers);

            int threshold = 15;
            var greaterThan = numbers.Where(n => n > threshold);
            PrintCollection($"Greater than {threshold}:", greaterThan);

            int minRange = 7;
            int maxRange = 24;
            var inRange = numbers.Where(n => n >= minRange && n <= maxRange);
            PrintCollection($"In range [{minRange}..{maxRange}]:", inRange);

            var multiplesOf7Asc = numbers
                .Where(n => n % 7 == 0)
                .OrderBy(n => n);
            PrintCollection("Multiples of 7 (asc):", multiplesOf7Asc);

            var multiplesOf8Desc = numbers
                .Where(n => n % 8 == 0)
                .OrderByDescending(n => n);
            PrintCollection("Multiples of 8 (desc):", multiplesOf8Desc);

            Console.WriteLine("==========");

            // Task 2
            Console.WriteLine("=== Task 2 ===");
            string[] cities = { "Amsterdam", "New York", "Berlin", "Newark", "Rome", "Madrid", "Athens", "New Delhi" };

            var allCities = from c in cities select c;
            PrintCollection("All cities:", allCities);

            int targetLength = 6;
            var byLength = cities.Where(c => c.Length == targetLength);
            PrintCollection($"Cities with length {targetLength}:", byLength);

            var startsWithA = cities.Where(c => c.StartsWith("A"));
            PrintCollection("Starts with 'A':", startsWithA);

            var endsWithM = cities.Where(c => c.EndsWith("m"));
            PrintCollection("Ends with 'm':", endsWithM);

            var startsNEndsK = cities.Where(c => c.StartsWith("N") && c.EndsWith("k"));
            PrintCollection("Starts with 'N' and ends with 'k':", startsNEndsK);

            var startsNeDesc = cities
                .Where(c => c.StartsWith("Ne"))
                .OrderByDescending(c => c);
            PrintCollection("Starts with 'Ne' (desc):", startsNeDesc);

            Console.WriteLine("==========");

            // Task 3
            Console.WriteLine("=== Task 3 ===");
            Student[] students =
            {
                new Student("Boris", "Brown", 20, "MIT"),
                new Student("Anna", "Brody", 22, "Oxford"),
                new Student("Boris", "Smith", 18, "Harvard"),
                new Student("Tom", "Brooks", 25, "Oxford"),
                new Student("Kate", "Taylor", 21, "MIT"),
                new Student("Max", "Miller", 19, "Oxford")
            };

            var allStudents = from s in students select s;
            PrintCollection("All students:", allStudents);

            var borisStudents = students.Where(s => s.FirstName == "Boris");
            PrintCollection("First name 'Boris':", borisStudents);

            var broLastName = students.Where(s => s.LastName.StartsWith("Bro"));
            PrintCollection("Last name starts with 'Bro':", broLastName);

            var olderThan19 = students.Where(s => s.Age > 19);
            PrintCollection("Age > 19:", olderThan19);

            var ageBetween20And23 = students.Where(s => s.Age > 20 && s.Age < 23);
            PrintCollection("Age > 20 and < 23:", ageBetween20And23);

            var mitStudents = students.Where(s => s.University == "MIT");
            PrintCollection("University == 'MIT':", mitStudents);

            var oxfordOver18Desc = students
                .Where(s => s.University == "Oxford" && s.Age > 18)
                .OrderByDescending(s => s.Age);
            PrintCollection("Oxford & Age > 18 (desc by age):", oxfordOver18Desc);

            Console.WriteLine("==========");

            // Task 4
            Console.WriteLine("=== Task 4 ===");
            string[] words = { "hi", "programming", "code", "csharp", "a", "developer" };

            var sortedByLengthAsc = words.OrderBy(w => w.Length);
            PrintCollection("Sorted by length (asc):", sortedByLengthAsc);

            var sortedByLengthDesc = words.OrderByDescending(w => w.Length);
            PrintCollection("Sorted by length (desc):", sortedByLengthDesc);
        }

        static void PrintCollection<T>(string title, System.Collections.Generic.IEnumerable<T> items)
        {
            Console.WriteLine(title);
            foreach (T item in items)
            {
                Console.WriteLine("  " + item);
            }
        }
    }
}
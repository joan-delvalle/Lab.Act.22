using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._22
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.Write("Enter a word: ");
                string word = Console.ReadLine();

                Console.Write("Enter an index (starting from 0): ");
                string input = Console.ReadLine();
                int index;

                if (int.TryParse(input, out index))
                {
                    if (index >= 0 && index < word.Length)
                    {
                        Console.WriteLine($"The character at index {index} is: '{word[index]}'");
                    }
                    else
                    {
                        Console.WriteLine("Error: Index is out of range.");
                    }
                }
                else
                {
                    Console.WriteLine("Error: Invalid number entered.");
                }
            
        }
    }

}

